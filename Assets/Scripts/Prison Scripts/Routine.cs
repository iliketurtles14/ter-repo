using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using System.IO;
using System;

public class Routine : MonoBehaviour
{
    public int min = 7;
    public int sec = 50;
    private float interval = 0.75f;
    public string time;
    private bool withMinZero;
    private bool withSecZero;
    private TMP_Text timeText;
    public int day;
    private string period = "";
    public string periodCode = "";
    private Schedule scheduleScript;
    public bool isSpeedingUp;
    public bool isFrozen = true;
    public int startingMin;
    public int doorsOpenMin;
    public int doorsCloseMin;
    private Map currentMap;
    private CreateNote noteScript;
    private PauseController pc;
    private Transform tiles;
    private Transform badObjects;
    private MakeBadObject mbo;
    private Transform aStar;
    private Transform player;
    private Transform mc;
    private List<string> layers = new List<string>
    {
        "UndergroundObjects", "GroundObjects", "VentObjects", "RoofObjects"
    };
    public bool canResetDesks = true;
    private NPCInvRNG npcInvRNGScript;
    private List<string> validJobs = new List<string>()
    {
        "Janitor", "Gardening", "Kitchen", "Woodshop", "Metalshop", "Mailman", "Deliveries",
        "Tailor", "Laundry", "Library", "Letter Organization", "Taskmaster", "Toymaker", "Manure Control"
    };
    public void Start()
    {
        scheduleScript = RootObjectCache.GetRoot("InventoryCanvas").transform.Find("Period").GetComponent<Schedule>();
        noteScript = RootObjectCache.GetRoot("ScriptObject").GetComponent<CreateNote>();
        pc = RootObjectCache.GetRoot("ScriptObject").GetComponent<PauseController>();
        tiles = RootObjectCache.GetRoot("Tiles").transform;
        badObjects = RootObjectCache.GetRoot("BadObjects").transform;
        mbo = RootObjectCache.GetRoot("ScriptObject").GetComponent<MakeBadObject>();
        aStar = RootObjectCache.GetRoot("A*").transform;
        player = RootObjectCache.GetRoot("Player").transform;
        mc = RootObjectCache.GetRoot("MenuCanvas").transform;
        npcInvRNGScript = RootObjectCache.GetRoot("ScriptObject").GetComponent<NPCInvRNG>();

        timeText = GetComponent<TMP_Text>();

        bool isLoading = false;
        if (DataSender.instance.currentSave != -1 && File.Exists(System.IO.Path.Combine(Application.streamingAssetsPath, "Saves", "Save" + DataSender.instance.currentSave.ToString() + ".ini")))
        {
            isLoading = true;
        }

        if (isLoading)
        {
            canResetDesks = false;
        }

        StartCoroutine(StartWait());
    }
    private IEnumerator StartWait()
    {
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        currentMap = RootObjectCache.GetRoot("ScriptObject").GetComponent<LoadPrison>().currentMap;
        bool gotStartingMin = false;
        for(int i = 0; i < 24; i++)
        {
            if (currentMap.routineDict[i] != "LO" && !gotStartingMin)
            {
                startingMin = i - 1;
                if(startingMin < 0)
                {
                    startingMin = 0;
                }
                gotStartingMin = true;
            }
            if (currentMap.routineDict[i] == "LO" && gotStartingMin)
            {
                doorsCloseMin = i - 1;
                doorsOpenMin = startingMin + 3;
            }
        }

        bool isLoading = false;
        if (DataSender.instance.currentSave != -1 && File.Exists(System.IO.Path.Combine(Application.streamingAssetsPath, "Saves", "Save" + DataSender.instance.currentSave.ToString() + ".ini")))
        {
            isLoading = true;
        }

        if (!isLoading)
        {
            day = 1;
            sec = 50;
            min = startingMin;
        }
        if (!currentMap.tutorial && !isLoading)
        {
            StartCoroutine(TimerCoroutine()); //this coroutine is called in Saving.cs when loading so that the frames line up properly
        }
        else if(currentMap.tutorial)
        {
            timeText.text = "The Escapists - Tutorial Mode";
            min = 12; //setting the time to this so that the lighting is daytime
            sec = 0;
            day = 1;
        }
    }
    private void Update()
    {
        period = scheduleScript.period;
        periodCode = scheduleScript.periodCode;

        if (isSpeedingUp)
        {
            interval = .01f;
        }
        else
        {
            interval = .75f;
        }
    }
    public IEnumerator TimerCoroutine()
    {
        while (true)
        {
            float aTime = 0f;
            while(aTime < interval)
            {
                if (pc.isPaused || isFrozen)
                {
                    yield return null;
                    continue;
                }
                aTime += Time.deltaTime;
                yield return null;
            }

            sec++;

            if(sec == 55 && min == startingMin && day == 1)
            {
                if(string.IsNullOrEmpty(currentMap.note) && string.IsNullOrEmpty(currentMap.warden))
                {
                    //do nothing
                }
                else
                {
                    Dictionary<int, string> noteTypeDict = new Dictionary<int, string>
                    {
                        { 0, "normal" }, { 1, "noSig" }, { 2, "dtaf" }, { 3, "et" }
                    };
                    noteScript.CreateWardenNote(noteTypeDict[currentMap.noteType], currentMap.note, currentMap.warden);
                }
            }

            if(sec == 58 && min == startingMin && day == 1 && currentMap.useAlcaNote)
            {
                noteScript.CreateWardenNote("alca", currentMap.alcaNote, "");
            }

            if(sec == 60)
            {
                sec = 0;
                min++;
            }

            if(min == 24)
            {
                min = 0;
            }

            if(sec == 0 && min == 0)
            {
                AdvanceDay();
            }

            if(min == startingMin && canResetDesks) //save ts bool ||| done and doner
            {
                RNGContainers();
                canResetDesks = false;
            }

            if(min != startingMin)
            {
                canResetDesks = true;
            }

            if(min < 10)
            {
                withMinZero = true;
            }
            else
            {
                withMinZero = false;
            }

            if(sec < 10)
            {
                withSecZero = true;
            }
            else
            {
                withSecZero = false;
            }

            if(withMinZero == true && withSecZero == true)
            {
                time = "0" + min + ":" + "0" + sec;
            }else if(withMinZero == true && withSecZero == false)
            {
                time = "0" + min + ":" + sec;
            }else if(withMinZero == false && withSecZero == true)
            {
                time = min + ":" + "0" + sec;
            }else if(withMinZero == false && withSecZero == false)
            {
                time = min + ":" + sec;
            }

            yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();

            timeText.text = time + " - " + period + " (" + "Day " + day + ")";
        }
    }
    public void RNGContainers()
    {
        try
        {
            foreach (Transform npc in aStar)
            {
                if (npc.name.Contains("Inmate"))
                {
                    npcInvRNGScript.RandomizeNPCInv(npc.gameObject);
                }
                else if (npc.name.Contains("Guard"))
                {
                    npcInvRNGScript.SetGuardInv(npc.gameObject);
                }
            }
        }
        catch { }
        try
        {
            for (int i = 0; i < 4; i++)
            {
                foreach (Transform obj in tiles.Find(layers[i]))
                {
                    if (obj.GetComponent<DeskRNG>() != null && obj.name != "PlayerDesk" && obj.name != "ETPlayerDesk")
                    {
                        obj.GetComponent<DeskRNG>().RandomizeDesk();
                    }
                }
            }
        }
        catch
        {
        }
    }
    public void AdvanceDay()
    {
        day++;

        //make everything that happens here also happen at sleeping and solitary day advances
        foreach (Transform obj in tiles.Find("GroundObjects"))
        {
            if (obj.CompareTag("Item"))
            {
                bool shouldPutBO = true;
                foreach (Transform bo in badObjects)
                {
                    if (bo.GetComponent<BadObjectData>().attachedObject == obj.gameObject)
                    {
                        shouldPutBO = false;
                        break;
                    }
                }
                if (shouldPutBO)
                {
                    BadObjectData data = new BadObjectData
                    {
                        item = true,
                        attachedObject = obj.gameObject
                    };
                    mbo.CreateBadObject(data, "item");
                }
            }
        }

        List<string> availableJobs = new List<string>();
        if (currentMap.janitor)
        {
            availableJobs.Add("Janitor");
        }
        if (currentMap.gardening)
        {
            availableJobs.Add("Gardening");
        }
        if (currentMap.tailor)
        {
            availableJobs.Add("Tailor");
        }
        if (currentMap.laundry)
        {
            availableJobs.Add("Laundry");
        }
        if (currentMap.woodshop)
        {
            availableJobs.Add("Woodshop");
        }
        if (currentMap.library)
        {
            availableJobs.Add("Library");
        }
        if (currentMap.deliveries)
        {
            availableJobs.Add("Deliveries");
        }
        if (currentMap.mailman)
        {
            availableJobs.Add("Mailman");
        }
        if (currentMap.kitchen)
        {
            availableJobs.Add("Kitchen");
        }
        if (currentMap.metalshop)
        {
            availableJobs.Add("Metalshop");
        }
        if (currentMap.letter)
        {
            availableJobs.Add("Letter Organization");
        }
        if (currentMap.taskmaster)
        {
            availableJobs.Add("Taskmaster");
        }
        if (currentMap.toymaker)
        {
            availableJobs.Add("Toymaker");
        }
        if (currentMap.manure)
        {
            availableJobs.Add("Manure Control");
        }

        foreach (Transform inmate in aStar)
        {
            if (inmate.name.Contains("Inmate"))
            {
                if (availableJobs.Contains(inmate.GetComponent<NPCCollectionData>().npcData.job))
                {
                    availableJobs.Remove(inmate.GetComponent<NPCCollectionData>().npcData.job);
                }
            }
        }
        if (availableJobs.Contains(player.GetComponent<PlayerCollectionData>().playerData.job))
        {
            availableJobs.Remove(player.GetComponent<PlayerCollectionData>().playerData.job);
        }

        foreach (Transform inmate in aStar)
        {
            if (availableJobs.Count == 0)
            {
                break;
            }
            if (inmate.name.Contains("Inmate"))
            {
                if (string.IsNullOrEmpty(inmate.GetComponent<NPCCollectionData>().npcData.job))
                {
                    inmate.GetComponent<NPCCollectionData>().npcData.job = availableJobs[0];
                    availableJobs.RemoveAt(0);
                }
            }
        }
        mc.Find("JobMenuPanel").GetComponent<JobMenu>().ResetJobButtons();
    }
}
