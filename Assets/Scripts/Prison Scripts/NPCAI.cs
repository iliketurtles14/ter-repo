using NUnit.Framework;
using NUnit.Framework.Constraints;
using Pathfinding;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class NPCAI : MonoBehaviour
{
    public string npcType;
    public int npcNum;
    public bool isImportantGuard;
    private Seeker seeker;
    public string period;
    private Schedule scheduleScript;
    private Transform tiles;
    public List<Transform> currentPossibleWaypoints;
    private NPCSleep sleepScript;
    public bool isMoving;
    public Transform currentWaypoint;
    public bool isFreeWalking;
    public bool isFinishing;
    public bool isInCanteen;
    public bool isInGym;
    public bool shouldReset;
    public bool isAtJob;
    public bool isAtLockdown;
    public bool isAtBed;
    private ApplyPrisonData applyPrisonDataScript;
    private List<Transform> positions = new List<Transform>(); //job positions (didnt change the name)
    private List<Transform> guardBeds = new List<Transform>();
    private Transform randGuardBed;
    private int timeBetweenPositions;
    private bool hasNormalJob;
    private string job;
    private List<Transform> deskPositions = new List<Transform>();
    private WeedController weedScript;
    private SetFacingDirections directionScript;
    public string dirToLook = "any";
    private bool canChangeDir;
    private NPCCollectionData npcColData;
    public bool ready = false;
    public bool followSchedule = true;
    public bool atCanteenSeat; //for speech
    public bool atExerciseEquipment; //for speech and pausing
    public bool atShowerPoint; //for speech
    public bool atGuardRollcall; //for speech (only for guard1)
    public PauseController pc;
    public int jobQuota;
    public bool hasSetPath; //for GuardSet and InmateSet waypoint objects (this is set in SetUpNPCs.cs)
    public int setPathID;
    private Transform nextSetWP;
    private List<Transform> setWPs = new List<Transform>();
    private int currentSetWPIndex;
    private Vector3 oldPos;
    private bool checkingForStall;
    private bool isRerouting;
    private void Start()
    {   
        //get npctype and num
        if (name.StartsWith("Inmate"))
        {
            npcType = "Inmate";

            string[] parts = name.Split('e');
            npcNum = Convert.ToInt32(parts[1]);
        }
        else if (name.StartsWith("Guard"))
        {
            npcType = "Guard";

            string[] parts = name.Split('d');
            npcNum = Convert.ToInt32(parts[1]);
        }

        if(npcType == "Guard" && npcNum < 4)
        {
            isImportantGuard = true;
        }

        seeker = GetComponent<Seeker>();
        scheduleScript = RootObjectCache.GetRoot("InventoryCanvas").transform.Find("Period").GetComponent<Schedule>();
        tiles = RootObjectCache.GetRoot("Tiles").transform;
        applyPrisonDataScript = RootObjectCache.GetRoot("ScriptObject").GetComponent<ApplyPrisonData>();
        weedScript = RootObjectCache.GetRoot("ScriptObject").GetComponent<WeedController>();
        directionScript = RootObjectCache.GetRoot("ScriptObject").GetComponent<SetFacingDirections>();
        sleepScript = RootObjectCache.GetRoot("ScriptObject").GetComponent<NPCSleep>();
        pc = RootObjectCache.GetRoot("ScriptObject").GetComponent<PauseController>();
        npcColData = GetComponent<NPCCollectionData>();

        StartCoroutine(StartWait());
    }
    private IEnumerator StartWait()
    {
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();

        oldPos = transform.position;
        ready = true;
        LoadNormalJobPositions();
        LoadDeskPositions();
        LoadGuardBedPositions();
        if (hasSetPath)
        {
            LoadSetWaypoints();
        }
    }
    private void LoadGuardBedPositions()
    {
        guardBeds.Clear();
        foreach(Transform obj in tiles.Find("GroundObjects"))
        {
            if(obj.name == "GuardBed")
            {
                guardBeds.Add(obj);
            }
        }
        if(guardBeds.Count != 0)
        {
            int rand = UnityEngine.Random.Range(0, guardBeds.Count);
            randGuardBed = guardBeds[rand];
        }
    }
    private void LoadNormalJobPositions()
    {
        job = npcColData.npcData.job;

        hasNormalJob = false;
        timeBetweenPositions = 0;
        positions = new List<Transform>();

        //get cycle for the certain job (only for jobs other than gardening, janitor, library, and mailman as they are more involved)
        switch (job)
        {
            case "Tailor":
                foreach (Transform obj in tiles.Find("GroundObjects"))
                {
                    if (obj.name == "TailorBox")
                    {
                        positions.Add(obj);
                        break;
                    }
                }
                foreach (Transform obj in tiles.Find("GroundObjects"))
                {
                    if (obj.name == "ClothesBox")
                    {
                        positions.Add(obj);
                        break;
                    }
                }
                timeBetweenPositions = 1;
                hasNormalJob = true;
                break;
            case "Laundry":
                foreach (Transform obj in tiles.Find("GroundObjects"))
                {
                    if (obj.name == "DirtyLaundry")
                    {
                        positions.Add(obj);
                        break;
                    }
                }
                foreach (Transform obj in tiles.Find("GroundObjects"))
                {
                    if (obj.name == "Washer")
                    {
                        positions.Add(obj);
                        break;
                    }
                }
                foreach (Transform obj in tiles.Find("GroundObjects"))
                {
                    if (obj.name == "CleanLaundry")
                    {
                        positions.Add(obj);
                        break;
                    }
                }
                timeBetweenPositions = 1;
                hasNormalJob = true;
                break;
            case "Woodshop":
                foreach (Transform obj in tiles.Find("GroundObjects"))
                {
                    if (obj.name == "TimberBox")
                    {
                        positions.Add(obj);
                        break;
                    }
                }
                foreach (Transform obj in tiles.Find("GroundObjects"))
                {
                    if (obj.name == "FurnitureBox")
                    {
                        positions.Add(obj);
                        break;
                    }
                }
                timeBetweenPositions = 1;
                hasNormalJob = true;
                break;
            case "Toymaker":
                foreach(Transform obj in tiles.Find("GroundObjects"))
                {
                    if(obj.name == "SSToyWoodBox")
                    {
                        positions.Add(obj);
                        break;
                    }
                }
                foreach(Transform obj in tiles.Find("GroundObjects"))
                {
                    if(obj.name == "SSToyBox")
                    {
                        positions.Add(obj);
                        break;
                    }
                }
                timeBetweenPositions = 1;
                hasNormalJob = true;
                break;
            case "Letter Organization":
                foreach(Transform obj in tiles.Find("GroundObjects"))
                {
                    if (obj.name.StartsWith("SSLetterBags"))
                    {
                        positions.Add(obj);
                        break;
                    }
                }
                foreach(Transform obj in tiles.Find("GroundObjects"))
                {
                    if (obj.name.StartsWith("SSLetterBasket"))
                    {
                        positions.Add(obj);
                        break;
                    }
                }
                foreach(Transform obj in tiles.Find("GroundObjects"))
                {
                    if (obj.name.StartsWith("SSLetterShredder"))
                    {
                        positions.Add(obj);
                        break;
                    }
                }
                timeBetweenPositions = 1;
                hasNormalJob = true;
                break;
            case "Deliveries":
                foreach (Transform obj in tiles.Find("GroundObjects"))
                {
                    if (obj.name.StartsWith("DeliveryTruck"))
                    {
                        positions.Add(obj);
                        break;
                    }
                }
                foreach (Transform obj in tiles.Find("GroundObjects"))
                {
                    if (obj.name == "RedBox")
                    {
                        positions.Add(obj);
                        break;
                    }
                }
                foreach (Transform obj in tiles.Find("GroundObjects"))
                {
                    if (obj.name == "BlueBox")
                    {
                        positions.Add(obj);
                        break;
                    }
                }
                timeBetweenPositions = 1;
                hasNormalJob = true;
                break;
            case "Kitchen":
                foreach (Transform obj in tiles.Find("GroundObjects"))
                {
                    if (obj.name == "Freezer")
                    {
                        positions.Add(obj);
                        break;
                    }
                }
                foreach (Transform obj in tiles.Find("GroundObjects"))
                {
                    if (obj.name == "Oven")
                    {
                        positions.Add(obj);
                        break;
                    }
                }
                foreach (Transform obj in tiles.Find("GroundObjects"))
                {
                    if (obj.name == "FoodTable")
                    {
                        positions.Add(obj);
                        break;
                    }
                }
                timeBetweenPositions = 1;
                hasNormalJob = true;
                break;
            case "Metalshop":
                foreach(Transform obj in tiles.Find("GroundObjects"))
                {
                    if(obj.name == "MetalBox")
                    {
                        positions.Add(obj);
                        break;
                    }
                }
                foreach(Transform obj in tiles.Find("GroundObjects"))
                {
                    if(obj.name == "LicensePress")
                    {
                        positions.Add(obj);
                        break;
                    }
                }
                foreach(Transform obj in tiles.Find("GroundObjects"))
                {
                    if(obj.name == "PlatesBox")
                    {
                        positions.Add(obj);
                        break;
                    }
                }
                timeBetweenPositions = 1;
                hasNormalJob = true;
                break;
        }
    }
    private void LoadDeskPositions()
    {
        deskPositions.Clear();
        foreach(Transform obj in tiles.Find("GroundObjects"))
        {
            if(obj.name == "NPCDesk" || obj.name == "PlayerDesk")
            {
                deskPositions.Add(obj);
            }
        }
    }
    private void LoadSetWaypoints()
    {
        setWPs.Clear();
        string wpName = "";
        if (name.StartsWith("Inmate"))
        {
            wpName = "InmateSet";
        }
        else if (name.StartsWith("Guard"))
        {
            wpName = "GuardSet";
        }

        List<Transform> wps = new List<Transform>(); //unsorted
        foreach(Transform obj in tiles.Find("GroundObjects"))
        {
            if(obj.name == wpName && setPathID == obj.GetComponent<SetWaypointHandler>().id)
            {
                wps.Add(obj);
            }
        }

        wps.Sort((a, b) => a.GetComponent<SetWaypointHandler>().order.CompareTo(b.GetComponent<SetWaypointHandler>().order));

        setWPs.AddRange(wps);
    }
    private void OnDisable()
    {
        isMoving = false;
        isFinishing = false;
        isInCanteen = false;
        isInGym = false;
        isAtJob = false;
        isAtLockdown = false;
        isAtBed = false;
        followSchedule = true;
        isRerouting = false;
        dirToLook = "any";
        StopAllCoroutines();
        seeker.CancelCurrentPathRequest(true);
    }
    private void Update()
    {
        //if (Input.GetKeyDown(KeyCode.G) && name == "Guard1")
        //{
        //    MouseCollisionOnItems mcs = RootObjectCache.GetRoot("InventoryCanvas").transform.Find("MouseOverlay").GetComponent<MouseCollisionOnItems>();
            
        //    SendToPos(mcs.touchedFloor.transform.position);
        //}
        
        if (!ready)
        {
            return;
        }

        if(oldPos == transform.position && !checkingForStall && isMoving)
        {
            checkingForStall = true;
            StartCoroutine(StallWait());
        }
        oldPos = transform.position;

        //get period
        period = scheduleScript.periodCode;


        //THE NPCTakeJob.cs SCRIPT NOW SETS jobQuota TO 0
        //if(period != "W")
        //{
        //    jobQuota = 0;
        //}

        if(job != npcColData.npcData.job)
        {
            job = npcColData.npcData.job;
            LoadNormalJobPositions();
        }

        if(hasSetPath)
        {
            StartCoroutine(GoToSetWaypoint());
        }

        if(period != "B" && period != "L" && period != "D" && period != "E")
        {
            isRerouting = false;
        }

        if (!followSchedule || hasSetPath)
        {
            return;
        }
        
        if(!atExerciseEquipment && !npcColData.npcData.isSleeping && !npcColData.npcData.isDead && !pc.isPaused)
        {
            GetComponent<AILerp>().canMove = true;
        }

        if (!isMoving && !isInCanteen && !isInGym && !isAtJob && !isAtLockdown && !isAtBed)
        {
            DoSearch();
        }
        else if (isMoving && !isInCanteen && !isInGym && !isAtJob && !isAtLockdown && !isAtBed)
        {
            try
            {
                float distance = Vector2.Distance(transform.position, currentWaypoint.position);
                if (distance < .01f && !isFinishing)
                {
                    isFinishing = true;
                    StartCoroutine(FinishMovement(true));
                }
            }
            catch //force finish
            {
                isFinishing = true;
                StartCoroutine(FinishMovement(true));
            }
        }

        if (period != "L" && period != "B" && period != "D")
        {
            isInCanteen = false;
            atCanteenSeat = false;
            npcColData.npcData.hasFood = false;
            npcColData.npcData.isSitting = false;
        }
        if (period != "E")
        {
            isInGym = false;
            atExerciseEquipment = false;
            npcColData.npcData.isExercising = false;
        }
        if(period != "W")
        {
            isAtJob = false;
        }
        if(period != "LD")
        {
            isAtLockdown = false;
        }
        if(period != "LO")
        {
            isAtBed = false;
            if (npcColData.npcData.isSleeping)
            {
                sleepScript.Wake(gameObject);
            }
        }

        if ((((period == "L" || period == "D" || period == "B" || period == "E" || period == "S" || period == "R") && npcType == "Guard") ||
            ((period == "R" || period == "D" || period == "L" || period == "B") && npcType == "Inmate")) &&
            currentWaypoint != null && currentWaypoint.GetComponent<WaypointData>() != null && canChangeDir)
        {
            dirToLook = currentWaypoint.GetComponent<WaypointData>().dir;
        }
        else
        {
            dirToLook = "any";
        }
    }
    private IEnumerator StallWait()
    {
        float time = 0f;
        while(time < 5f)
        {
            if (pc.isPaused)
            {
                yield return null;
                continue;
            }
            if(oldPos != transform.position)
            {
                yield break;
            }
            time += Time.deltaTime;
            yield return null;
        }
        DoSearch();
        checkingForStall = false;
    }
    public void DoSearch()
    {
        //this is for times when the npc is stalling and needs to be reset
        currentWaypoint = null;
        SetCurrentPossibleWaypoints();
        if (!isInCanteen && !isInGym && !isAtJob && !isAtLockdown && !isAtBed) //isInCanteen and isInGym can get set to true at SetCurrentPossibleWaypoints()
        {
            SetCurrentWaypoint();
            if (currentWaypoint != null)
            {
                seeker.StartPath(transform.position, currentWaypoint.position);
                isMoving = true;
            }
        }
    }
    private void SetCurrentPossibleWaypoints()
    {
        currentPossibleWaypoints = new List<Transform>();

        //put cases here that dont need to be in the foreach down below (this makes it so that if there are no waypoints at all, the npcs can still do these things :3)
        //make sure to put `return;` in the `if` statement for the certain period
        switch (period)
        {
            case "W":
                if (npcType == "Inmate" && !string.IsNullOrEmpty(npcColData.npcData.job) && !isAtJob)
                {
                    isFreeWalking = false;
                    isAtJob = true;
                    StartCoroutine(InmateJobs());
                    return;
                }
                break;
            case "LO":
                if (npcType == "Inmate")
                {
                    isFreeWalking = false;
                    isAtBed = true;
                    StartCoroutine(InmateBed());
                    return;
                }
                break;
            case "LD":
                if (npcType == "Inmate")
                {
                    isFreeWalking = false;
                    isAtLockdown = true;
                    StartCoroutine(InmateLockdown());
                    return;
                }
                break;
            case "B":
            case "L":
            case "D":
                if (npcType == "Inmate" && !isInCanteen)
                {
                    isFreeWalking = false;
                    isInCanteen = true;
                    StartCoroutine(InmateCanteen());
                    return;
                }
                break;
            case "E":
                if (npcType == "Inmate" && !isInGym)
                {
                    isFreeWalking = false;
                    isInGym = true;
                    StartCoroutine(InmateExercise());
                    return;
                }
                break;
        }

        foreach (Transform waypoint in tiles.Find("GroundObjects"))
        {
            if (waypoint.CompareTag("Waypoint"))
            {
                switch (period)
                {
                    case "FT":
                        if (npcType == "Inmate" && waypoint.name == "InmateWaypoint")
                        {
                            isFreeWalking = true;
                            currentPossibleWaypoints.Add(waypoint);
                        }
                        else if (npcType == "Guard" && waypoint.name == "GuardWaypoint")
                        {
                            isFreeWalking = true;
                            currentPossibleWaypoints.Add(waypoint);
                        }
                        break;
                    case "LO":
                        if(npcType == "Guard" && waypoint.name == "GuardWaypoint")
                        {
                            if(npcNum >= 6 && npcNum <= 10 && guardBeds.Count != 0)
                            {
                                isFreeWalking = false;
                                isAtBed = true;
                                StartCoroutine(GuardBed());
                            }
                            else
                            {
                                isFreeWalking = true;
                                currentPossibleWaypoints.Add(waypoint);
                            }
                        }
                        break;
                    case "W":
                        if(npcType == "Inmate" && string.IsNullOrEmpty(npcColData.npcData.job) && waypoint.name == "InmateWaypoint")
                        {
                            isFreeWalking = true;
                            currentPossibleWaypoints.Add(waypoint);
                        }
                        else if(npcType == "Guard" && waypoint.name == "GuardWaypoint")
                        {
                            isFreeWalking = true;
                            currentPossibleWaypoints.Add(waypoint);
                        }
                        break;
                    case "LD":
                        if(npcType == "Guard" && waypoint.name == "GuardWaypoint")
                        {
                            isFreeWalking = true;
                            currentPossibleWaypoints.Add(waypoint);
                        }
                        break;
                    case "R":
                        if (npcType == "Inmate" && waypoint.name == "InmateRollcall")
                        {
                            isFreeWalking = false;
                            currentPossibleWaypoints.Add(waypoint);
                        }
                        else if (npcType == "Guard" && waypoint.name == "GuardRollcall" && isImportantGuard)
                        {

                            isFreeWalking = false;
                            currentPossibleWaypoints.Add(waypoint);
                        }
                        else if (npcType == "Guard" && waypoint.name == "GuardWaypoint" && !isImportantGuard)
                        {
                            isFreeWalking = true;
                            currentPossibleWaypoints.Add(waypoint);
                        }
                        break;
                    case "B":
                    case "L":
                    case "D":
                        if (npcType == "Guard" && waypoint.name == "GuardCanteen" && isImportantGuard)
                        {
                            isFreeWalking = false;
                            currentPossibleWaypoints.Add(waypoint);
                        }
                        else if (npcType == "Guard" && waypoint.name == "GuardWaypoint" && !isImportantGuard)
                        {
                            isFreeWalking = true;
                            currentPossibleWaypoints.Add(waypoint);
                        }
                        break;
                    case "E":
                        if (npcType == "Guard" && waypoint.name == "GuardGym" && isImportantGuard)
                        {
                            isFreeWalking = false;
                            currentPossibleWaypoints.Add(waypoint);
                        }
                        else if (npcType == "Guard" && waypoint.name == "GuardWaypoint" && !isImportantGuard)
                        {
                            isFreeWalking = true;
                            currentPossibleWaypoints.Add(waypoint);
                        }
                        break;
                    case "S":
                        if (npcType == "Inmate" && waypoint.name == "InmateShower")
                        {
                            isFreeWalking = false;
                            currentPossibleWaypoints.Add(waypoint);
                        }
                        else if (npcType == "Guard" && waypoint.name == "GuardShower" && isImportantGuard)
                        {
                            isFreeWalking = false;
                            currentPossibleWaypoints.Add(waypoint);
                        }
                        else if (npcType == "Guard" && waypoint.name == "GuardWaypoint" && !isImportantGuard)
                        {
                            isFreeWalking = true;
                            currentPossibleWaypoints.Add(waypoint);
                        }
                        break;
                }
            }
        }
    }
    private void SetCurrentWaypoint()
    {
        seeker.CancelCurrentPathRequest(true);
        if (isFreeWalking)
        {
            int rand = UnityEngine.Random.Range(0, currentPossibleWaypoints.Count);
            currentWaypoint = currentPossibleWaypoints[rand];
        }
        else if(npcNum - 1 < currentPossibleWaypoints.Count)
        {
            currentWaypoint = currentPossibleWaypoints[npcNum - 1];
        }
        if (!pc.isPaused)
        {
            GetComponent<AILerp>().canMove = true;
        }
    }
    private IEnumerator FinishMovement(bool doDirStuff)
    {
        if(currentWaypoint != null)
        {
            if (currentWaypoint.name.Contains("Shower"))
            {
                atShowerPoint = true;//for speech aasd;lfkajs;dlfkjasdf (and also for shower anim)
            }
            if (currentWaypoint.name.Contains("Rollcall") && name == "Guard1")
            {
                atGuardRollcall = true;//for speech hahahahahahaha
            }
        }
        seeker.CancelCurrentPathRequest(true);
        if (doDirStuff)
        {
            canChangeDir = true;
        }
        int rand = UnityEngine.Random.Range(0, 4);
        yield return new WaitForSeconds(rand);
        if (doDirStuff)
        {
            canChangeDir = false;
        }
        isMoving = false;
        isFinishing = false;
        atShowerPoint = false;//for speech hah
        atGuardRollcall = false; //hey its me turtles hi turtles how are you im good thx ok thats good!
    }
    private IEnumerator InmateBed()
    {
        GameObject bed = npcColData.npcData.bed;
        seeker.StartPath(transform.position, bed.transform.position);
        while (true)
        {
            float distance = Vector2.Distance(transform.position, bed.transform.position);
            if(distance < .8f)
            {
                break;
            }
            yield return null;
        }
        npcColData.npcData.isSleeping = true;
        GetComponent<AILerp>().canMove = false;
        seeker.CancelCurrentPathRequest(true);
        sleepScript.Sleep(gameObject, bed);
    }
    private IEnumerator GuardBed()
    {
        seeker.StartPath(transform.position, randGuardBed.position);
        while (true)
        {
            float distance = Vector2.Distance(transform.position, randGuardBed.position);
            if(distance < .8f)
            {
                break;
            }
            yield return null;
        }
        npcColData.npcData.isSleeping = true;
        GetComponent<AILerp>().canMove = false;
        seeker.CancelCurrentPathRequest(true);
        sleepScript.Sleep(gameObject, randGuardBed.gameObject);
    }
    private IEnumerator InmateCanteen()
    {
        if (isRerouting)
        {
            yield break;
        }
        atCanteenSeat = false;
        
        //get canteen postiions
        List<Vector3> canteenPositions = new List<Vector3>();
        Vector3 currentCanteenWaypointPos = Vector3.zero;
        foreach(Transform waypoint in tiles.Find("GroundObjects"))
        {
            if(waypoint.name == "InmateCanteen")
            {
                canteenPositions.Add(waypoint.position);
                canteenPositions.Add(waypoint.position + new Vector3(-1.6f, 0, 0));
                canteenPositions.Add(waypoint.position + new Vector3(1.6f, 0, 0));
            }
        }

        if(canteenPositions.Count == 0)
        {
            yield break;
        }

        //randomly choose one to go to
        int rand = UnityEngine.Random.Range(0, canteenPositions.Count);
        currentCanteenWaypointPos = canteenPositions[rand];

        //go to that pos
        seeker.StartPath(transform.position, currentCanteenWaypointPos);

        //wait until it gets there
        while (true)
        {
            float distance = Vector2.Distance(transform.position, currentCanteenWaypointPos);
            if(distance < .01f)
            {
                break;
            }
            yield return null;
        }
        seeker.CancelCurrentPathRequest(true);

        float timer = 0f;
        while(timer < 1f)
        {
            if (!isInCanteen)
            {
                yield break;
            }
            timer += Time.deltaTime;
            yield return null;
        }

        //grab food
        npcColData.npcData.hasFood = true;
        
        List<float> distances = new List<float>();
        foreach(Transform foodTable in tiles.Find("GroundObjects"))
        {
            if(foodTable.name == "FoodTable")
            {
                distances.Add(Vector2.Distance(transform.position, foodTable.position));
            }
        }
        float min = distances.Min();
        foreach(Transform foodTable in tiles.Find("GroundObjects"))
        {
            if(foodTable.name == "FoodTable")
            {
                float aDistance = Vector2.Distance(transform.position, foodTable.position);
                if(aDistance == min)
                {
                    foodTable.GetComponent<FoodTableCounter>().foodCount--;
                    break;
                }
            }
        }

        //go to the corresponding seat
        Vector3 currentCanteenSeatPos = Vector3.zero;
        foreach(Transform seat in tiles.Find("GroundObjects"))
        {
            if(seat.name == "Seat" || seat.name == "ETChair")
            {
                if(seat.GetComponent<SeatNumber>().seatNumber == npcNum)
                {
                    currentCanteenSeatPos = seat.position;
                    currentWaypoint = seat;
                }
            }
        }
        seeker.StartPath(transform.position, currentCanteenSeatPos);

        //wait until it gets there
        while (true)
        {
            float distance = Vector2.Distance(transform.position, currentCanteenSeatPos);
            if(distance < .01f)
            {
                break;
            }
            yield return null;
        }
        seeker.CancelCurrentPathRequest(true);
        currentWaypoint.GetComponent<SeatNumber>().isBeingUsed = true;
        npcColData.npcData.isSitting = true;
        atCanteenSeat = true;
        transform.position = currentCanteenSeatPos;
        canChangeDir = true;

        isMoving = false;
        isFinishing = false;

        yield return new WaitForSeconds(.5f);
        canChangeDir = false;
    }
    public IEnumerator RerouteCanteen()
    {
        if (isRerouting)
        {
            yield break;
        }

        canChangeDir = false;
        dirToLook = "any";
        isRerouting = true;

        //get a new chair
        Transform newSeat = null;
        foreach (Transform seat in tiles.Find("GroundObjects"))
        {
            if (seat.name == "Seat" || seat.name == "ETChair")
            {
                SeatNumber data = seat.GetComponent<SeatNumber>();
                if (data.isValidSeat && !data.isBeingUsed)
                {
                    newSeat = seat;
                }
            }
        }
        if (newSeat == null)
        {
            Debug.Log("newSeat was null sadge");
            yield break;
        }

        GetComponent<AILerp>().canMove = true;

        seeker.StartPath(transform.position, newSeat.position);
        while (true)
        {
            float distance = Vector2.Distance(transform.position, newSeat.position);
            if (distance < .01f)
            {
                break;
            }
            yield return null;
        }
        newSeat.GetComponent<SeatNumber>().isBeingUsed = true;
        seeker.CancelCurrentPathRequest(true);
        transform.position = newSeat.position;

        isRerouting = false;
        canChangeDir = true;
    }
    public IEnumerator RerouteEquipment()
    {
        if (isRerouting)
        {
            yield break;
        }

        isRerouting = true;
        canChangeDir = true;
        //get a new equipment
        Transform newEquipment = null;
        foreach (Transform equipment in tiles.Find("GroundObjects"))
        {
            if (equipment.CompareTag("Equipment"))
            {
                EquipmentNumber data = equipment.GetComponent<EquipmentNumber>();
                if (data.isValidEquipment && !data.isBeingUsed)
                {
                    newEquipment = equipment;
                    break;
                }
            }
        }
        if (newEquipment == null)
        {
            Debug.Log("newEqupiment was null sadge");
            yield break;
        }

        GetComponent<NPCAnimation>().enabled = true;
        GetComponent<AILerp>().canMove = true;

        Debug.Log("pos is: " + newEquipment.position);

        seeker.StartPath(transform.position, newEquipment.position);
        while (true)
        {
            float distance = Vector2.Distance(transform.position, newEquipment.position);
            if (distance < .01f)
            {
                break;
            }
            yield return null;
        }
        newEquipment.GetComponent<EquipmentNumber>().isBeingUsed = true;
        seeker.CancelCurrentPathRequest(true);
        transform.position = newEquipment.position;
        isRerouting = false;
        yield return new WaitForEndOfFrame();
        StartCoroutine(SetExercisingAnim(newEquipment.gameObject));
        canChangeDir = false;
    }
    private IEnumerator InmateLockdown()
    {
        Transform bed = npcColData.npcData.bed.transform;
        List<Vector3> surroundingTileVectors = new List<Vector3>();
        if(bed.name == "BedVertical")
        {
            surroundingTileVectors.Add(new Vector3(1.6f, .8f));
            surroundingTileVectors.Add(new Vector3(1.6f, -.8f));
            surroundingTileVectors.Add(new Vector3(-1.6f, .8f));
            surroundingTileVectors.Add(new Vector3(-1.6f, -.8f));
        }
        else if(bed.name == "BedHorizontal")
        {
            surroundingTileVectors.Add(new Vector3(.8f, 1.6f));
            surroundingTileVectors.Add(new Vector3(-.8f, 1.6f));
            surroundingTileVectors.Add(new Vector3(.8f, -1.6f));
            surroundingTileVectors.Add(new Vector3(-.8f, -1.6f));
        }

        Vector2 goToVector = Vector2.zero;
        for(int i = 0; i < 4; i++)
        {
            GameObject checkerObj = new GameObject("CheckerObj");
            checkerObj.AddComponent<BoxCollider2D>().size = new Vector2(.8f, .8f);
            checkerObj.AddComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeAll;
            checkerObj.GetComponent<BoxCollider2D>().isTrigger = true;
            checkerObj.layer = LayerMask.NameToLayer("Ground");
            checkerObj.transform.position = bed.position + surroundingTileVectors[i];
            yield return new WaitForFixedUpdate();

            Collider2D checkerCollider = checkerObj.GetComponent<BoxCollider2D>();
            List<Collider2D> hitColliders = new List<Collider2D>();
            ContactFilter2D filter = ContactFilter2D.noFilter;
            checkerCollider.Overlap(filter, hitColliders);
            bool hitDigable = false;
            foreach(Collider2D col in hitColliders)
            {
                if (col.CompareTag("Digable"))
                {
                    goToVector = col.transform.position;
                    hitDigable = true;
                    break;
                }
            }
            Destroy(checkerObj);
            if (hitDigable)
            {
                break;
            }
        }
        if(goToVector == Vector2.zero)
        {
            yield break;
        }
        seeker.StartPath(transform.position, goToVector);
        while (true)
        {
            float distance = Vector2.Distance(transform.position, goToVector);
            if(distance < .01f)
            {
                break;
            }
            yield return null;
        }
        seeker.CancelCurrentPathRequest(true);
        transform.position = goToVector;
        canChangeDir = false;
        isMoving = false;
        isFinishing = false;
    }
    private IEnumerator InmateExercise()
    {
        if (isRerouting)
        {
            yield break;
        }
        
        atExerciseEquipment = false;
        GameObject currentEquipment = null;
        
        //get equipment positions
        Vector3 currentEquipmentPos = Vector3.zero;
        foreach(Transform equipment in tiles.Find("GroundObjects"))
        {
            if (equipment.gameObject.CompareTag("Equipment"))
            {
                if(equipment.GetComponent<EquipmentNumber>().equipmentNumber == npcNum)
                {
                    currentEquipment = equipment.gameObject;
                    currentEquipmentPos = equipment.position;
                }
            }
        }
        if(currentEquipment == null)
        {
            yield break;
        }
        seeker.StartPath(transform.position, currentEquipmentPos);

        //wait until it gets there
        while (true)
        {
            float distance = Vector2.Distance(transform.position, currentEquipmentPos);
            if(distance < .01f)
            {
                break;
            }
            yield return null;
        }
        seeker.CancelCurrentPathRequest(true);
        atExerciseEquipment = true;
        npcColData.npcData.isExercising = true;
        currentEquipment.GetComponent<EquipmentNumber>().isBeingUsed = true;

        //set animation
        StartCoroutine(SetExercisingAnim(currentEquipment));
    }
    private IEnumerator SetExercisingAnim(GameObject currentEquipment)
    {
        //set animation
        Vector3 currentEquipmentPos = currentEquipment.transform.position;
        Vector3 offset;
        BodyController bc = GetComponent<BodyController>();
        OutfitController oc = GetComponent<OutfitController>();
        GetComponent<NPCAnimation>().enabled = false;
        GetComponent<AILerp>().canMove = false;
        try
        {
            switch (currentEquipment.name)
            {
                case "Benchpress":
                    offset = new Vector3(0, 0, 0);
                    transform.position = offset + currentEquipmentPos;

                    while (true)
                    {
                        GetComponent<SpriteRenderer>().sprite = bc.characterDict[bc.character][8][0];
                        if (transform.Find("Outfit").GetComponent<SpriteRenderer>().enabled)
                        {
                            transform.Find("Outfit").GetComponent<SpriteRenderer>().sprite = oc.outfitDict[oc.outfit][8][0];
                        }
                        float timer = 0f;
                        while (timer < .266f)
                        {
                            if (!isInGym || isRerouting)
                            {
                                yield break;
                            }
                            if (pc.isPaused)
                            {
                                yield return null;
                                continue;
                            }
                            timer += Time.deltaTime;
                            yield return null;
                        }
                        GetComponent<SpriteRenderer>().sprite = bc.characterDict[bc.character][8][1];
                        if (transform.Find("Outfit").GetComponent<SpriteRenderer>().enabled)
                        {
                            transform.Find("Outfit").GetComponent<SpriteRenderer>().sprite = oc.outfitDict[oc.outfit][8][1];
                        }
                        timer = 0f;
                        while (timer < .266f)
                        {
                            if (!isInGym || isRerouting)
                            {
                                yield break;
                            }
                            if (pc.isPaused)
                            {
                                yield return null;
                                continue;
                            }
                            timer += Time.deltaTime;
                            yield return null;
                        }
                        GetComponent<SpriteRenderer>().sprite = bc.characterDict[bc.character][8][2];
                        if (transform.Find("Outfit").GetComponent<SpriteRenderer>().enabled)
                        {
                            transform.Find("Outfit").GetComponent<SpriteRenderer>().sprite = oc.outfitDict[oc.outfit][8][2];
                        }
                        timer = 0f;
                        while (timer < .266f)
                        {
                            if (!isInGym || isRerouting)
                            {
                                yield break;
                            }
                            if (pc.isPaused)
                            {
                                yield return null;
                                continue;
                            }
                            timer += Time.deltaTime;
                            yield return null;
                        }
                        GetComponent<SpriteRenderer>().sprite = bc.characterDict[bc.character][8][1];
                        if (transform.Find("Outfit").GetComponent<SpriteRenderer>().enabled)
                        {
                            transform.Find("Outfit").GetComponent<SpriteRenderer>().sprite = oc.outfitDict[oc.outfit][8][1];
                        }

                        timer = 0f;
                        while (timer < .266f)
                        {
                            if (!isInGym || isRerouting)
                            {
                                yield break;
                            }
                            if (pc.isPaused)
                            {
                                yield return null;
                                continue;
                            }
                            timer += Time.deltaTime;
                            yield return null;
                        }

                        if (!isInGym || isRerouting)
                        {
                            break;
                        }

                        yield return null;
                    }
                    break;
                case "Treadmill":
                case "RunningMat":
                    offset = new Vector3(0, .4f);
                    transform.position = offset + currentEquipmentPos;

                    while (true)
                    {
                        GetComponent<SpriteRenderer>().sprite = bc.characterDict[bc.character][2][0];
                        if (transform.Find("Outfit").GetComponent<SpriteRenderer>().enabled)
                        {
                            transform.Find("Outfit").GetComponent<SpriteRenderer>().sprite = oc.outfitDict[oc.outfit][2][0];
                        }
                        float timer = 0f;
                        while (timer < .266f)
                        {
                            if (!isInGym || isRerouting)
                            {
                                yield break;
                            }
                            if (pc.isPaused)
                            {
                                yield return null;
                                continue;
                            }
                            timer += Time.deltaTime;
                            yield return null;
                        }
                        GetComponent<SpriteRenderer>().sprite = bc.characterDict[bc.character][2][1];
                        if (transform.Find("Outfit").GetComponent<SpriteRenderer>().enabled)
                        {
                            transform.Find("Outfit").GetComponent<SpriteRenderer>().sprite = oc.outfitDict[oc.outfit][2][1];
                        }
                        timer = 0f;
                        while (timer < .266f)
                        {
                            if (!isInGym || isRerouting)
                            {
                                yield break;
                            }
                            if (pc.isPaused)
                            {
                                yield return null;
                                continue;
                            }
                            timer += Time.deltaTime;
                            yield return null;
                        }

                        if (!isInGym || isRerouting)
                        {
                            break;
                        }

                        yield return null;
                    }
                    break;
                case "PushupMat":
                    offset = new Vector3(0, 0, 0);
                    transform.position = offset + currentEquipmentPos;

                    while (true)
                    {
                        GetComponent<SpriteRenderer>().sprite = bc.characterDict[bc.character][7][0];
                        if (transform.Find("Outfit").GetComponent<SpriteRenderer>().enabled)
                        {
                            transform.Find("Outfit").GetComponent<SpriteRenderer>().sprite = oc.outfitDict[oc.outfit][7][0];
                        }
                        float timer = 0f;
                        while (timer < .266f)
                        {
                            if (!isInGym || isRerouting)
                            {
                                yield break;
                            }
                            if (pc.isPaused)
                            {
                                yield return null;
                                continue;
                            }
                            timer += Time.deltaTime;
                            yield return null;
                        }
                        GetComponent<SpriteRenderer>().sprite = bc.characterDict[bc.character][7][1];
                        if (transform.Find("Outfit").GetComponent<SpriteRenderer>().enabled)
                        {
                            transform.Find("Outfit").GetComponent<SpriteRenderer>().sprite = oc.outfitDict[oc.outfit][7][1];
                        }
                        timer = 0f;
                        while (timer < .266f)
                        {
                            if (!isInGym || isRerouting)
                            {
                                yield break;
                            }
                            if (pc.isPaused)
                            {
                                yield return null;
                                continue;
                            }
                            timer += Time.deltaTime;
                            yield return null;
                        }

                        if (!isInGym || isRerouting)
                        {
                            break;
                        }

                        yield return null;
                    }
                    break;
                case "SpeedBag":
                    offset = new Vector3(-.4f, .4f);
                    transform.position = offset + currentEquipmentPos;

                    while (true)
                    {
                        GetComponent<SpriteRenderer>().sprite = bc.characterDict[bc.character][2][0];
                        if (transform.Find("Outfit").GetComponent<SpriteRenderer>().enabled)
                        {
                            transform.Find("Outfit").GetComponent<SpriteRenderer>().sprite = oc.outfitDict[oc.outfit][2][0];
                        }
                        float timer = 0f;
                        while (timer < .266f)
                        {
                            if (!isInGym || isRerouting)
                            {
                                yield break;
                            }
                            if (pc.isPaused)
                            {
                                yield return null;
                                continue;
                            }

                            timer += Time.deltaTime;
                            yield return null;
                        }
                        GetComponent<SpriteRenderer>().sprite = bc.characterDict[bc.character][2][1];
                        if (transform.Find("Outfit").GetComponent<SpriteRenderer>().enabled)
                        {
                            transform.Find("Outfit").GetComponent<SpriteRenderer>().sprite = oc.outfitDict[oc.outfit][2][1];
                        }
                        timer = 0f;
                        while (timer < .266f)
                        {
                            if (!isInGym || isRerouting)
                            {
                                yield break;
                            }
                            if (pc.isPaused)
                            {
                                yield return null;
                                continue;
                            }

                            timer += Time.deltaTime;
                            yield return null;
                        }
                        GetComponent<SpriteRenderer>().sprite = bc.characterDict[bc.character][3][0];
                        if (transform.Find("Outfit").GetComponent<SpriteRenderer>().enabled)
                        {
                            transform.Find("Outfit").GetComponent<SpriteRenderer>().sprite = oc.outfitDict[oc.outfit][3][0];
                        }
                        currentEquipment.transform.Find("Bag").GetComponent<SpriteRenderer>().sprite = applyPrisonDataScript.PrisonObjectSprites[240];
                        timer = 0f;
                        while (timer < .117f)
                        {
                            if (!isInGym || isRerouting)
                            {
                                yield break;
                            }
                            if (pc.isPaused)
                            {
                                yield return null;
                                continue;
                            }

                            timer += Time.deltaTime;
                            yield return null;
                        }
                        currentEquipment.transform.Find("Bag").GetComponent<SpriteRenderer>().sprite = applyPrisonDataScript.PrisonObjectSprites[241];
                        timer = 0f;
                        while (timer < .117f)
                        {
                            if (!isInGym || isRerouting)
                            {
                                yield break;
                            }
                            if (pc.isPaused)
                            {
                                yield return null;
                                continue;
                            }

                            timer += Time.deltaTime;
                            yield return null;
                        }
                        currentEquipment.transform.Find("Bag").GetComponent<SpriteRenderer>().sprite = applyPrisonDataScript.PrisonObjectSprites[239];
                        timer = 0f;
                        while (timer < .117f)
                        {
                            if (!isInGym || isRerouting)
                            {
                                yield break;
                            }
                            if (pc.isPaused)
                            {
                                yield return null;
                                continue;
                            }

                            timer += Time.deltaTime;
                            yield return null;
                        }
                        currentEquipment.transform.Find("Bag").GetComponent<SpriteRenderer>().sprite = applyPrisonDataScript.PrisonObjectSprites[258];
                        timer = 0f;
                        while (timer < .116f)
                        {
                            if (!isInGym || isRerouting)
                            {
                                yield break;
                            }
                            if (pc.isPaused)
                            {
                                yield return null;
                                continue;
                            }

                            timer += Time.deltaTime;
                            yield return null;
                        }

                        if (!isInGym || isRerouting)
                        {
                            break;
                        }

                        yield return null;
                    }
                    break;
                case "PunchingMat":
                    offset = new Vector3(-.6f, .6f);
                    transform.position = offset + currentEquipmentPos;

                    while (true)
                    {
                        GetComponent<SpriteRenderer>().sprite = bc.characterDict[bc.character][2][0];
                        if (transform.Find("Outfit").GetComponent<SpriteRenderer>().enabled)
                        {
                            transform.Find("Outfit").GetComponent<SpriteRenderer>().sprite = oc.outfitDict[oc.outfit][2][0];
                        }
                        float timer = 0f;
                        while (timer < .266f)
                        {
                            if (!isInGym || isRerouting)
                            {
                                yield break;
                            }
                            if (pc.isPaused)
                            {
                                yield return null;
                                continue;
                            }

                            timer += Time.deltaTime;
                            yield return null;
                        }
                        GetComponent<SpriteRenderer>().sprite = bc.characterDict[bc.character][2][1];
                        if (transform.Find("Outfit").GetComponent<SpriteRenderer>().enabled)
                        {
                            transform.Find("Outfit").GetComponent<SpriteRenderer>().sprite = oc.outfitDict[oc.outfit][2][1];
                        }
                        timer = 0f;
                        while (timer < .266f)
                        {
                            if (!isInGym || isRerouting)
                            {
                                yield break;
                            }
                            if (pc.isPaused)
                            {
                                yield return null;
                                continue;
                            }

                            timer += Time.deltaTime;
                            yield return null;
                        }
                        GetComponent<SpriteRenderer>().sprite = bc.characterDict[bc.character][3][0];
                        if (transform.Find("Outfit").GetComponent<SpriteRenderer>().enabled)
                        {
                            transform.Find("Outfit").GetComponent<SpriteRenderer>().sprite = oc.outfitDict[oc.outfit][3][0];
                        }
                        currentEquipment.transform.Find("Bag").GetComponent<SpriteRenderer>().sprite = applyPrisonDataScript.PrisonObjectSprites[235];
                        timer = 0f;
                        while (timer < .15f)
                        {
                            if (!isInGym || isRerouting)
                            {
                                yield break;
                            }
                            if (pc.isPaused)
                            {
                                yield return null;
                                continue;
                            }

                            timer += Time.deltaTime;
                            yield return null;
                        }
                        currentEquipment.transform.Find("Bag").GetComponent<SpriteRenderer>().sprite = applyPrisonDataScript.PrisonObjectSprites[237];
                        timer = 0f;
                        while (timer < .15f)
                        {
                            if (!isInGym || isRerouting)
                            {
                                yield break;
                            }
                            if (pc.isPaused)
                            {
                                yield return null;
                                continue;
                            }

                            timer += Time.deltaTime;
                            yield return null;
                        }
                        currentEquipment.transform.Find("Bag").GetComponent<SpriteRenderer>().sprite = applyPrisonDataScript.PrisonObjectSprites[234];
                        timer = 0f;
                        while (timer < .15f)
                        {
                            if (!isInGym || isRerouting)
                            {
                                yield break;
                            }
                            if (pc.isPaused)
                            {
                                yield return null;
                                continue;
                            }

                            timer += Time.deltaTime;
                            yield return null;
                        }

                        if (!isInGym || isRerouting)
                        {
                            break;
                        }

                        yield return null;
                    }
                    break;
                case "JumpropeMat":
                    offset = new Vector3(0, .2f);
                    transform.position = offset + currentEquipmentPos;

                    int i = 0;
                    while (true)
                    {
                        if (i == 8)
                        {
                            i = 0;
                        }

                        GetComponent<SpriteRenderer>().sprite = bc.characterDict[bc.character][9][i];
                        if (transform.Find("Outfit").GetComponent<SpriteRenderer>().enabled)
                        {
                            transform.Find("Outfit").GetComponent<SpriteRenderer>().sprite = oc.outfitDict[oc.outfit][9][i];
                        }
                        float timer = 0f;
                        while (timer < .266f)
                        {
                            if (!isInGym || isRerouting)
                            {
                                yield break;
                            }
                            if (pc.isPaused)
                            {
                                yield return null;
                                continue;
                            }

                            timer += Time.deltaTime;
                            yield return null;
                        }
                        i++;

                        if (!isInGym || isRerouting)
                        {
                            break;
                        }

                        yield return null;
                    }
                    break;
                case "PullupBar":
                    offset = new Vector3(0, .1f);
                    transform.position = offset + currentEquipmentPos;

                    while (true)
                    {
                        GetComponent<SpriteRenderer>().sprite = bc.characterDict[bc.character][10][0];
                        if (transform.Find("Outfit").GetComponent<SpriteRenderer>().enabled)
                        {
                            transform.Find("Outfit").GetComponent<SpriteRenderer>().sprite = oc.outfitDict[oc.outfit][10][0];
                        }
                        float timer = 0f;
                        while (timer < .266f)
                        {
                            if (!isInGym || isRerouting)
                            {
                                yield break;
                            }
                            if (pc.isPaused)
                            {
                                yield return null;
                                continue;
                            }

                            timer += Time.deltaTime;
                            yield return null;
                        }
                        GetComponent<SpriteRenderer>().sprite = bc.characterDict[bc.character][10][1];
                        if (transform.Find("Outfit").GetComponent<SpriteRenderer>().enabled)
                        {
                            transform.Find("Outfit").GetComponent<SpriteRenderer>().sprite = oc.outfitDict[oc.outfit][10][1];
                        }
                        timer = 0f;
                        while (timer < .266f)
                        {
                            if (!isInGym || isRerouting)
                            {
                                yield break;
                            }
                            if (pc.isPaused)
                            {
                                yield return null;
                                continue;
                            }

                            timer += Time.deltaTime;
                            yield return null;
                        }
                        GetComponent<SpriteRenderer>().sprite = bc.characterDict[bc.character][10][2];
                        if (transform.Find("Outfit").GetComponent<SpriteRenderer>().enabled)
                        {
                            transform.Find("Outfit").GetComponent<SpriteRenderer>().sprite = oc.outfitDict[oc.outfit][10][2];
                        }
                        timer = 0f;
                        while (timer < .266f)
                        {
                            if (!isInGym || isRerouting)
                            {
                                yield break;
                            }
                            if (pc.isPaused)
                            {
                                yield return null;
                                continue;
                            }

                            timer += Time.deltaTime;
                            yield return null;
                        }
                        GetComponent<SpriteRenderer>().sprite = bc.characterDict[bc.character][10][1];
                        if (transform.Find("Outfit").GetComponent<SpriteRenderer>().enabled)
                        {
                            transform.Find("Outfit").GetComponent<SpriteRenderer>().sprite = oc.outfitDict[oc.outfit][10][1];
                        }
                        timer = 0f;
                        while (timer < .266f)
                        {
                            if (!isInGym || isRerouting)
                            {
                                yield break;
                            }
                            if (pc.isPaused)
                            {
                                yield return null;
                                continue;
                            }

                            timer += Time.deltaTime;
                            yield return null;
                        }

                        if (!isInGym || isRerouting)
                        {
                            break;
                        }

                        yield return null;
                    }
                    break;
            }
        }
        finally
        {
            isInGym = false;
            //npcColData.npcData.isExercising = false;
            //currentEquipment.GetComponent<EquipmentNumber>().isBeingUsed = false;
            isMoving = true;
            isFinishing = false;
            GetComponent<NPCAnimation>().enabled = true;
            GetComponent<AILerp>().canMove = true;
            foreach (Transform equipment in tiles.Find("GroundObjects")) //reset bags
            {
                if (equipment.name == "PunchingMat")
                {
                    equipment.Find("Bag").GetComponent<SpriteRenderer>().sprite = applyPrisonDataScript.PrisonObjectSprites[234];
                }
                else if (equipment.name == "SpeedBag")
                {
                    equipment.Find("Bag").GetComponent<SpriteRenderer>().sprite = applyPrisonDataScript.PrisonObjectSprites[258];
                }
            }
        }
    }
    private IEnumerator InmateJobs()
    {
        BoxCollider2D outBoxCollider = transform.Find("OutBox").GetComponent<BoxCollider2D>();
        if (hasNormalJob)
        {
            int i = 0;
            while (true)
            {
                if(i == positions.Count)
                {
                    i = 0;
                    if(job != "Deliveries" && job != "Letter Organization")
                    {
                        jobQuota++;
                    }
                }

                Debug.Log(name + ": " + positions.Count.ToString() + "," + i.ToString());
                Transform currentObj = positions[i];
                if(currentObj != null)
                {
                    Vector3 offset = Vector3.zero;
                    if(currentObj.name == "LicensePress" || currentObj.name == "MailBox" || currentObj.name == "SSMailBox" || currentObj.name == "Washer" || currentObj.name == "Oven")
                    {
                        offset = new Vector3(0, -.8f, 0);
                    }
                    BoxCollider2D currentObjCollider = currentObj.GetComponent<BoxCollider2D>();
                    seeker.StartPath(transform.position, currentObj.position + offset);
                    while (true)
                    {
                        if (outBoxCollider.IsTouching(currentObjCollider))
                        {
                            seeker.CancelCurrentPathRequest(true);
                            break;
                        }
                        yield return null;
                    }

                    if ((i == 1 || i == 2) && (job == "Deliveries" || job == "Letter Organization"))
                    {
                        jobQuota++;
                    }

                    float time = 0f;
                    while(time < timeBetweenPositions)
                    {
                        if (!isAtJob)
                        {
                            yield break;
                        }
                        time += Time.deltaTime;
                        yield return null;
                    }
                }

                if (!isAtJob)
                {
                    break;
                }
                i++;
                yield return null;
            }
        }
        else
        {
            switch (job)
            {
                case "Manure Control": //come back to tsf
                    while (true)
                    {
                        Transform currentPoop = null;
                        foreach (Transform obj in tiles.Find("GroundObjects"))
                        {
                            if (obj.name == "Poop")
                            {
                                currentPoop = obj;
                                break;
                            }
                        }

                        if (currentPoop != null)
                        {
                            seeker.StartPath(transform.position, currentPoop.position);
                            while (true)
                            {
                                float distance = Vector2.Distance(transform.position, currentPoop.position);
                                if (distance < .8f)
                                {
                                    seeker.CancelCurrentPathRequest(true);
                                    break;
                                }
                                yield return null;
                            }
                            float time = 0f;
                            while (time < 2f)
                            {
                                if (!isAtJob)
                                {
                                    yield break;
                                }
                                time += Time.deltaTime;
                                yield return null;
                            }
                            Destroy(currentPoop.gameObject);
                            weedScript.poopAmount--;
                            jobQuota++;
                        }

                        if (!isAtJob)
                        {
                            break;
                        }
                        yield return null;
                    }
                    break;
                case "Janitor":
                    while (true)
                    {
                        Transform currentSpill = null;
                        foreach (Transform obj in tiles.Find("GroundObjects"))
                        {
                            if (obj.name == "Spill")
                            {
                                currentSpill = obj;
                                break;
                            }
                        }

                        if(currentSpill != null)
                        {
                            seeker.StartPath(transform.position, currentSpill.position);
                            while (true)
                            {
                                float distance = Vector2.Distance(transform.position, currentSpill.position);
                                if (distance < .8f)
                                {
                                    seeker.CancelCurrentPathRequest(true);
                                    break;
                                }
                                yield return null;
                            }
                            float time = 0f;
                            while (time < 2f)
                            {
                                if (!isAtJob)
                                {
                                    yield break;
                                }
                                time += Time.deltaTime;
                                yield return null;
                            }
                            Destroy(currentSpill.gameObject);
                            weedScript.spillAmount--;
                            jobQuota++;
                        }

                        if (!isAtJob)
                        {
                            break;
                        }
                        yield return null;
                    }
                    break;
                case "Gardening":
                    while (true)
                    {
                        Transform currentWeed = null;
                        foreach (Transform obj in tiles.Find("GroundObjects"))
                        {
                            if (obj.name == "Weed")
                            {
                                currentWeed = obj;
                                break;
                            }
                        }

                        if(currentWeed != null)
                        {
                            seeker.StartPath(transform.position, currentWeed.position);
                            while (true)
                            {
                                float distance = Vector2.Distance(transform.position, currentWeed.position);
                                if (distance < .8f)
                                {
                                    seeker.CancelCurrentPathRequest(true);
                                    break;
                                }
                                yield return null;
                            }
                            float time = 0f;
                            while (time < 2f)
                            {
                                if (!isAtJob)
                                {
                                    yield break;
                                }
                                time += Time.deltaTime;
                                yield return null;
                            }
                            Destroy(currentWeed.gameObject);
                            weedScript.weedAmount--;
                            jobQuota++;
                        }

                        if (!isAtJob)
                        {
                            break;
                        }
                        yield return null;
                    }
                    break;
                case "Library":
                    Transform bookBoxPos = null;
                    foreach(Transform obj in tiles.Find("GroundObjects"))
                    {
                        if(obj.name == "BookBox")
                        {
                            bookBoxPos = obj;
                            break;
                        }
                    }

                    BoxCollider2D bookBoxCollider = bookBoxPos.GetComponent<BoxCollider2D>();
                    while (true)
                    {
                        Transform currentDesk = null;

                        //get random desk pos
                        int rand = UnityEngine.Random.Range(0, deskPositions.Count);
                        currentDesk = deskPositions[rand];

                        BoxCollider2D currentDeskCollider = currentDesk.GetComponent<BoxCollider2D>();

                        //go to the bookBox first (use outBox for seeing when the npc gets to it)
                        seeker.StartPath(transform.position, bookBoxPos.position);
                        while (true)
                        {
                            if (outBoxCollider.IsTouching(bookBoxCollider))
                            {
                                seeker.CancelCurrentPathRequest(true);
                                break;
                            }
                            yield return null;
                        }

                        float time = 0f;
                        while (time < 1f)
                        {
                            if (!isAtJob)
                            {
                                yield break;
                            }
                            time += Time.deltaTime;
                            yield return null;
                        }

                        //go to the desk
                        seeker.StartPath(transform.position, currentDesk.position);
                        while (true)
                        {
                            if (outBoxCollider.IsTouching(currentDeskCollider))
                            {
                                seeker.CancelCurrentPathRequest(true);
                                break;
                            }
                            yield return null;
                        }

                        jobQuota++;

                        time = 0f;
                        while (time < 2f)
                        {
                            if (!isAtJob)
                            {
                                yield break;
                            }
                            time += Time.deltaTime;
                            yield return null;
                        }

                        if (!isAtJob)
                        {
                            break;
                        }
                    }
                    break;
                case "Mailman":
                case "Taskmaster":
                    Transform mailBoxPos = null;
                    foreach(Transform obj in tiles.Find("GroundObjects"))
                    {
                        if((job == "Mailman" && obj.name == "MailBox") || 
                            (job == "Taskmaster" && obj.name == "SSMailBox"))
                        {
                            mailBoxPos = obj;
                            break;
                        }
                    }

                    BoxCollider2D mailBoxCollider = mailBoxPos.GetComponent<BoxCollider2D>();
                    while (true)
                    {
                        Transform currentDesk = null;

                        //get random desk pos
                        int rand = UnityEngine.Random.Range(0, deskPositions.Count);
                        currentDesk = deskPositions[rand];

                        BoxCollider2D currentDeskCollider = currentDesk.GetComponent<BoxCollider2D>();

                        //go to the mailbox
                        seeker.StartPath(transform.position, mailBoxPos.position + new Vector3(0, -.8f, 0));
                        while (true)
                        {
                            if (outBoxCollider.IsTouching(mailBoxCollider))
                            {
                                seeker.CancelCurrentPathRequest(true);
                                break;
                            }
                            yield return null;
                        }

                        float time = 0f;
                        while (time < 1f)
                        {
                            if (!isAtJob)
                            {
                                yield break;
                            }
                            time += Time.deltaTime;
                            yield return null;
                        }

                        //go to the desk
                        seeker.StartPath(transform.position, currentDesk.position);
                        while (true)
                        {
                            if (outBoxCollider.IsTouching(currentDeskCollider))
                            {
                                seeker.CancelCurrentPathRequest(true);
                                break;
                            }
                            yield return null;
                        }

                        jobQuota++;

                        time = 0f;
                        while (time < 2f)
                        {
                            if (!isAtJob)
                            {
                                yield break;
                            }
                            time += Time.deltaTime;
                            yield return null;
                        }

                        if (!isAtJob)
                        {
                            break;
                        }
                    }
                    break;
            }
        }
    }
    private IEnumerator GoToSetWaypoint()
    {
        if (isMoving)
        {
            yield break;
        }

        if(nextSetWP == null)
        {
            nextSetWP = setWPs[0];
            currentSetWPIndex = 0;
        }

        isMoving = true;
        canChangeDir = false;
        dirToLook = "any";
        followSchedule = false;
        seeker.StartPath(transform.position, nextSetWP.position);
        while (true)
        {
            if(Vector2.Distance(transform.position, nextSetWP.position) <= .1f)
            {
                break;
            }
            yield return null;
        }
        seeker.CancelCurrentPathRequest(true);

        currentSetWPIndex++;
        if(currentSetWPIndex == setWPs.Count)
        {
            currentSetWPIndex = 0;
        }
        nextSetWP = setWPs[currentSetWPIndex];

        isMoving = false;
    }
    public void SendToPos(Vector2 pos) //p much js for guards ts and set stuff
    {
        OnDisable();
        StartCoroutine(SendToPosWait(pos));
    }
    private IEnumerator SendToPosWait(Vector2 pos)
    {
        yield return new WaitForEndOfFrame();
        canChangeDir = false;
        dirToLook = "any";
        followSchedule = false;
        seeker.StartPath(transform.position, pos);
        while (true)
        {
            if (Vector2.Distance(transform.position, pos) <= .1f)
            {
                break;
            }
            yield return new WaitForEndOfFrame();
        }
        StartCoroutine(FinishMovement(false));
        followSchedule = true;
        GetComponent<NPCAI>().enabled = false; //this resets it
    }
}
