using NUnit.Framework.Constraints;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Zones : MonoBehaviour
{
    public bool isTouchingCells;
    public bool isTouchingUnsafe;
    public bool isTouchingSafe;
    public bool isTouchingEscape;
    public bool isTouchingSolitary;
    public bool isTouchingYourCell;
    public bool isTouchingCurrentZone;
    public bool isTouchingCurrentJobZone;

    public bool wentToCurrentZone = false;
    private string lastPeriodCode;
    public float timeInPeriod;

    private PauseController pc;

    public bool isOverriding;

    private float baseDistanceFromPlayer = 250f;
    private float speed = 5f;
    private float amplitude = 25f;
    private float angle;

    private float distanceFromPlayer;

    private Schedule scheduleScript;
    private string periodCode;
    private Transform player;
    private Transform tiles;
    private List<GameObject> specialZones = new List<GameObject>();
    private GameObject arrow;
    private Transform ic;
    private Solitary solitaryScript;
    private Map currentMap;
    private Lockdown lockdownScript;
    public bool hasLostJob;
    private Transform mc;
    private CreateNote noteScript;
    private Escaping escapingScript;
    public bool shouldGoToTutorialPoint;
    public Vector2 tutorialPointPos;

    private Dictionary<string, string> zoneDict = new Dictionary<string, string>() //go from period code to zone name
    {
        { "LO", "YourCell" }, { "R", "Rollcall" }, { "B", "Canteen" }, { "L", "Canteen" },
        { "D", "Canteen" }, { "E", "Gym" }, { "S", "Showers" }, { "LD", "YourCell" }
    };
    private List<string> jobZones = new List<string>()
    {
        "Woodshop", "Metalshop", "Deliveries", "Kitchen", "Laundry", "Tailorshop", "Letter Organization", "Toymaker"
    };

    private void Start()
    {
        isTouchingCurrentZone = true;
        
        scheduleScript = RootObjectCache.GetRoot("InventoryCanvas").transform.Find("Period").GetComponent<Schedule>();
        player = RootObjectCache.GetRoot("Player").transform;
        tiles = RootObjectCache.GetRoot("Tiles").transform;
        arrow = RootObjectCache.GetRoot("MenuCanvas").transform.Find("ZoneArrow").gameObject;
        ic = RootObjectCache.GetRoot("InventoryCanvas").transform;
        solitaryScript = GetComponent<Solitary>();
        lockdownScript = GetComponent<Lockdown>();
        pc = GetComponent<PauseController>();
        mc = RootObjectCache.GetRoot("MenuCanvas").transform;
        noteScript = GetComponent<CreateNote>();
        escapingScript = GetComponent<Escaping>();

        StartCoroutine(StartWait());
    }
    private void Update()
    {
        if (hasLostJob && !isTouchingCurrentJobZone)
        {
            hasLostJob = false;
            player.GetComponent<PlayerCollectionData>().playerData.job = "";
            mc.Find("JobMenuPanel").GetComponent<JobMenu>().ResetJobButtons();
            noteScript.CreateWardenNote("loseJob", noteScript.GetNoteText("JobLose", -1), currentMap.warden);
            escapingScript.bad += 15;
        }
    }
    private IEnumerator StartWait()
    {
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();

        currentMap = GetComponent<LoadPrison>().currentMap;
        GetSpecialZones();

        lastPeriodCode = scheduleScript.periodCode;

        StartCoroutine(CheckLoop());
        StartCoroutine(ArrowLoop());
        StartCoroutine(ArrowAnim());
        StartCoroutine(WentToZoneLoop());
    }
    private void GetSpecialZones()
    {
        foreach (Transform zone in tiles.Find("Zones"))
        {
            if (zone.name == "Unsafe" || zone.name == "Safe" || zone.name == "Escape" ||
                zone.name == "Cells" || zone.name == "Solitary" || zone.name == "YourCell" ||
                zone.name == "Woodshop" || zone.name == "Metalshop" || zone.name == "Deliveries" ||
                zone.name == "Kitchen" || zone.name == "Laundry" || zone.name == "Tailorshop" || 
                zone.name == "Toymaker" || zone.name == "Letter Organization")
            {
                specialZones.Add(zone.gameObject);
            }
        }
    }
    private IEnumerator ArrowAnim() //this just changes the base distance from the player
    {
        while (true)
        {
            distanceFromPlayer = baseDistanceFromPlayer + Mathf.Sin(Time.time * speed) * amplitude;
            
            yield return null;
        }
    }
    private IEnumerator WentToZoneLoop()
    {
        while (true)
        {
            string currentPeriodCode = scheduleScript.periodCode;

            if (currentPeriodCode != lastPeriodCode)
            {
                timeInPeriod = 0;
                // evaluate the period that just ended
                if (!wentToCurrentZone && lastPeriodCode != "LO")
                {
                    player.GetComponent<PlayerCollectionData>().playerData.heat += 35 * currentMap.npcLevel;
                    escapingScript.bad += 10;

                    if (lastPeriodCode == "R" && !lockdownScript.lockdownIsActive)
                    {
                        lockdownScript.StartLockdown();
                    }
                }

                // reset for the new period
                wentToCurrentZone = false;
                lastPeriodCode = currentPeriodCode;
            }
            else
            {
                if (!pc.isPaused)
                {
                    timeInPeriod += Time.deltaTime;
                }
            }

            yield return null;
        }
    }
    private IEnumerator ArrowLoop()
    {
        while (true)
        {
            if (isTouchingCurrentZone && !shouldGoToTutorialPoint)
            {
                arrow.SetActive(false);
                yield return null;
                continue;
            }
            if(currentMap.tutorial && !shouldGoToTutorialPoint)
            {
                arrow.SetActive(false);
                yield return null;
                continue;
            }

            if (shouldGoToTutorialPoint)
            {
                //hole - 80,121.6
                //vent - 73.6f, 104
                Vector2 adirection = tutorialPointPos - (Vector2)ic.position;

                angle = Mathf.Atan2(adirection.y, adirection.x) * Mathf.Rad2Deg;

                arrow.transform.rotation = Quaternion.Euler(0, 0, angle);

                float axDist = Mathf.Cos(angle * Mathf.Deg2Rad) * distanceFromPlayer;
                float ayDist = Mathf.Sin(angle * Mathf.Deg2Rad) * distanceFromPlayer;

                arrow.transform.localPosition = new Vector3(axDist, ayDist, 0);

                if (Vector2.Distance(player.position, tutorialPointPos) < 4.8f)
                {
                    arrow.SetActive(false);
                }
                else
                {
                    arrow.SetActive(true);
                }

                yield return null;
                continue;
            }

            //get current zone
            GameObject currentZone = null;
            foreach(Transform zone in tiles.Find("Zones"))
            {
                if (solitaryScript.inSolitary)
                {
                    if (zone.name == "Solitary")
                    {
                        currentZone = zone.gameObject;
                        break;
                    }
                }
                else if (scheduleScript.periodCode == "B" || scheduleScript.periodCode == "L" || scheduleScript.periodCode == "D" || scheduleScript.periodCode == "R" || scheduleScript.periodCode == "S" || scheduleScript.periodCode == "E" || scheduleScript.periodCode == "LD" || scheduleScript.periodCode == "LO")
                {
                    if (zone.name == zoneDict[scheduleScript.periodCode])
                    {
                        currentZone = zone.gameObject;
                        break;
                    }
                }
                else if(scheduleScript.periodCode == "W" && !string.IsNullOrEmpty(player.GetComponent<PlayerCollectionData>().playerData.job))
                {
                    if(zone.name == player.GetComponent<PlayerCollectionData>().playerData.job)
                    {
                        currentZone = zone.gameObject;
                        break;
                    }
                }
            }
            if(currentZone == null)
            {
                arrow.SetActive(false);
                yield return null;
                continue;
            }

            Vector2 direction = (Vector2)currentZone.transform.position - (Vector2)ic.position;
            
            angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            arrow.transform.rotation = Quaternion.Euler(0, 0, angle);

            float xDist = Mathf.Cos(angle * Mathf.Deg2Rad) * distanceFromPlayer;
            float yDist = Mathf.Sin(angle * Mathf.Deg2Rad) * distanceFromPlayer;

            arrow.transform.localPosition = new Vector3(xDist, yDist, 0);

            if (!isTouchingCurrentZone)
            {
                arrow.SetActive(true);
            }

            yield return null;
        }
    }
    private IEnumerator CheckLoop()
    {
        while (true)
        {
            if (isOverriding)
            {
                yield return null;
                continue;
            }
            
            if(Physics2D.GetIgnoreLayerCollision(LayerMask.NameToLayer("Player"), LayerMask.NameToLayer("Ground"))) //if not on ground layer
            {
                isTouchingCurrentZone = true;
                yield return new WaitForSeconds(.1f);
                continue;
            }

             //moved the special zone stuff to herevvv
            isTouchingCells = false;
            isTouchingEscape = false;
            isTouchingSafe = false;
            isTouchingUnsafe = false;
            isTouchingSolitary = false;
            isTouchingYourCell = false;
            isTouchingCurrentJobZone = false;
            foreach (GameObject zone in specialZones)
            {
                if (player.GetComponent<CapsuleCollider2D>().IsTouching(zone.GetComponent<BoxCollider2D>()))
                {
                    switch (zone.name)
                    {
                        case "Cells":
                            isTouchingCells = true;
                            break;
                        case "Escape":
                            isTouchingEscape = true;
                            break;
                        case "Safe":
                            isTouchingSafe = true;
                            break;
                        case "Unsafe":
                            isTouchingUnsafe = true;
                            break;
                        case "Solitary":
                            isTouchingSolitary = true;
                            break;
                        case "YourCell":
                            isTouchingYourCell = true;
                            break;
                    }
                    if (zone.name == player.GetComponent<PlayerCollectionData>().playerData.job)
                    {
                        isTouchingCurrentJobZone = true;
                    }
                }
            }
            //end of special zone stuff

            periodCode = scheduleScript.periodCode;
            if(periodCode != "FT" && periodCode != "W")
            {
                bool zoneExists = false;
                List<GameObject> currentZones = new List<GameObject>();
                foreach (Transform zone in tiles.Find("Zones"))
                {
                    if(solitaryScript.inSolitary)
                    {
                        if(zone.name == "Solitary")
                        {
                            currentZones.Add(zone.gameObject);
                            zoneExists = true;
                        }
                    }
                    else if(zone.name == zoneDict[periodCode])
                    {
                        currentZones.Add(zone.gameObject);
                        zoneExists = true;
                    }
                }

                if (!zoneExists)
                {
                    isTouchingCurrentZone = true;
                    wentToCurrentZone = true;
                    yield return new WaitForSeconds(.1f);
                    continue;
                }

                foreach(GameObject zone in currentZones)
                {
                    if (player.GetComponent<CapsuleCollider2D>().IsTouching(zone.GetComponent<BoxCollider2D>()))
                    {
                        isTouchingCurrentZone = true;
                        if (!wentToCurrentZone)
                        {
                            wentToCurrentZone = true;
                            escapingScript.good += 5;
                        }
                        break;
                    }
                    else
                    {
                        isTouchingCurrentZone = false;
                    }
                }
            }
            else if(periodCode == "FT")
            {
                isTouchingCurrentZone = true;
                wentToCurrentZone = true;
            }
            else if(periodCode == "W")
            {
                if (jobZones.Contains(player.GetComponent<PlayerCollectionData>().playerData.job))
                {
                    List<GameObject> currentZones = new List<GameObject>();
                    bool zoneExists = false;
                    string job = player.GetComponent<PlayerCollectionData>().playerData.job;
                    foreach(Transform zone in tiles.Find("Zones"))
                    {
                        if(zone.name == job)
                        {
                            currentZones.Add(zone.gameObject);
                            zoneExists = true;
                        }
                    }

                    if (!zoneExists)
                    {
                        isTouchingCurrentZone = true;
                        wentToCurrentZone = true;
                        yield return new WaitForSeconds(.1f);
                        continue;
                    }

                    foreach (GameObject zone in currentZones)
                    {
                        if (player.GetComponent<CapsuleCollider2D>().IsTouching(zone.GetComponent<BoxCollider2D>()))
                        {
                            isTouchingCurrentZone = true;
                            wentToCurrentZone = true;
                            break;
                        }
                        else
                        {
                            isTouchingCurrentZone = false;
                        }
                    }
                }
            }

            yield return new WaitForSeconds(.1f);
        }
    }
}
