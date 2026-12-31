using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SeeBadActions : MonoBehaviour
{
    private List<Vector2> upVectors = new List<Vector2>();
    private List<Vector2> rightVectors = new List<Vector2>();
    private List<Vector2> downVectors = new List<Vector2>();
    private List<Vector2> leftVectors = new List<Vector2>();
    private List<Vector2> currentVectors;
    public float rangeOfSight = 10f;
    private Transform player;
    private Map map;
    private bool canSee = true;
    public List<string> availableBadObjects = new List<string>();
    private MissionAsk missionAskScript;
    private Schedule scheduleScript;
    private SpecialMessages specialMessagesScript;
    private StatEffects statEffectsScript;
    private Solitary solitaryScript;
    private List<Transform> guardsNotSpecial = new List<Transform>();//for calls
    private PauseController pc;
    private Lockdown lockdownScript;
    private UnlockDoors unlockDoorsScript;
    private ToiletMenu toiletMenuScript;
    private Particles particlesScript;
    private Transform badObjects;
    private Escaping escapingScript;
    private Map currentMap;
    private Dictionary<string, string> solitaryDict = new Dictionary<string, string>
    {
        { "noDummy", "CaughtEmptyCell" }, { "outLate", "CaughtOutLate" }, { "openHole", "CaughtHole"},
        { "openWall", "CaughtWall" }, { "openFence", "CaughtFence" }, { "openBars", "CaughtBars" },
        { "openVent", "CaughtVent" }
    };
    private void Start()
    {
        player = RootObjectCache.GetRoot("Player").transform;
        map = RootObjectCache.GetRoot("ScriptObject").GetComponent<LoadPrison>().currentMap;
        missionAskScript = RootObjectCache.GetRoot("MenuCanvas").transform.Find("MissionPanel").GetComponent<MissionAsk>();
        scheduleScript = RootObjectCache.GetRoot("InventoryCanvas").transform.Find("Period").GetComponent<Schedule>();
        specialMessagesScript = RootObjectCache.GetRoot("InventoryCanvas").transform.Find("SpecialMessagePanel").GetComponent<SpecialMessages>();
        statEffectsScript = RootObjectCache.GetRoot("ScriptObject").GetComponent<StatEffects>();
        solitaryScript = RootObjectCache.GetRoot("ScriptObject").GetComponent<Solitary>();
        pc = RootObjectCache.GetRoot("ScriptObject").GetComponent<PauseController>();
        lockdownScript = RootObjectCache.GetRoot("ScriptObject").GetComponent<Lockdown>();
        unlockDoorsScript = RootObjectCache.GetRoot("ScriptObject").GetComponent<UnlockDoors>();
        toiletMenuScript = RootObjectCache.GetRoot("MenuCanvas").transform.Find("ToiletMenuPanel").GetComponent<ToiletMenu>();
        particlesScript = RootObjectCache.GetRoot("ScriptObject").GetComponent<Particles>();
        badObjects = RootObjectCache.GetRoot("BadObjects").transform;
        escapingScript = RootObjectCache.GetRoot("ScriptObject").GetComponent<Escaping>();
        MakeVectorLists();
        MakeBadObjectList();

        StartCoroutine(StartWait());
    }
    private IEnumerator StartWait()
    {
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        currentMap = RootObjectCache.GetRoot("ScriptObject").GetComponent<LoadPrison>().currentMap;
        foreach(Transform npc in transform.parent)
        {
            if(npc.name.Contains("Guard") && npc.name != "Guard1" && npc.name != "Guard2" && npc.name != "Guard3")
            {
                guardsNotSpecial.Add(npc);
            }
        }
        StartCoroutine(LookWait());
    }
    private void MakeVectorLists()
    {
        //upVectors
        upVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 162f), Mathf.Sin(Mathf.Deg2Rad * 162f)));
        upVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 144f), Mathf.Sin(Mathf.Deg2Rad * 144f)));
        upVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 126f), Mathf.Sin(Mathf.Deg2Rad * 126f)));
        upVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 108f), Mathf.Sin(Mathf.Deg2Rad * 108f)));
        upVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 90f), Mathf.Sin(Mathf.Deg2Rad * 90f)));
        upVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 72f), Mathf.Sin(Mathf.Deg2Rad * 72f)));
        upVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 54f), Mathf.Sin(Mathf.Deg2Rad * 54f)));
        upVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 36f), Mathf.Sin(Mathf.Deg2Rad * 36f)));
        upVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 18f), Mathf.Sin(Mathf.Deg2Rad * 18f)));
        //rightVectors
        rightVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 72f), Mathf.Sin(Mathf.Deg2Rad * 72f)));
        rightVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 54f), Mathf.Sin(Mathf.Deg2Rad * 54f)));
        rightVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 36f), Mathf.Sin(Mathf.Deg2Rad * 36f)));
        rightVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 18f), Mathf.Sin(Mathf.Deg2Rad * 18f)));
        rightVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 0f), Mathf.Sin(Mathf.Deg2Rad * 0f)));
        rightVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 342f), Mathf.Sin(Mathf.Deg2Rad * 342f)));
        rightVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 324f), Mathf.Sin(Mathf.Deg2Rad * 324f)));
        rightVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 306f), Mathf.Sin(Mathf.Deg2Rad * 306f)));
        rightVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 288f), Mathf.Sin(Mathf.Deg2Rad * 288f)));
        //leftVectors
        leftVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 108f), Mathf.Sin(Mathf.Deg2Rad * 108f)));
        leftVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 126f), Mathf.Sin(Mathf.Deg2Rad * 126f)));
        leftVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 144f), Mathf.Sin(Mathf.Deg2Rad * 144f)));
        leftVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 162f), Mathf.Sin(Mathf.Deg2Rad * 162f)));
        leftVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 180f), Mathf.Sin(Mathf.Deg2Rad * 180f)));
        leftVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 198f), Mathf.Sin(Mathf.Deg2Rad * 198f)));
        leftVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 216f), Mathf.Sin(Mathf.Deg2Rad * 216f)));
        leftVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 234f), Mathf.Sin(Mathf.Deg2Rad * 234f)));
        leftVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 252f), Mathf.Sin(Mathf.Deg2Rad * 252f)));
        //downVectors
        downVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 198f), Mathf.Sin(Mathf.Deg2Rad * 198f)));
        downVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 216f), Mathf.Sin(Mathf.Deg2Rad * 216f)));
        downVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 234f), Mathf.Sin(Mathf.Deg2Rad * 234f)));
        downVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 252f), Mathf.Sin(Mathf.Deg2Rad * 252f)));
        downVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 270f), Mathf.Sin(Mathf.Deg2Rad * 270f)));
        downVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 288f), Mathf.Sin(Mathf.Deg2Rad * 288f)));
        downVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 306f), Mathf.Sin(Mathf.Deg2Rad * 306f)));
        downVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 324f), Mathf.Sin(Mathf.Deg2Rad * 324f)));
        downVectors.Add(new Vector2(Mathf.Cos(Mathf.Deg2Rad * 342f), Mathf.Sin(Mathf.Deg2Rad * 342f)));
    }
    private void MakeBadObjectList()
    {
        availableBadObjects.Add("onDesk");
        availableBadObjects.Add("guardSearchingDesk");
        availableBadObjects.Add("inmateSearchingDesk");
        availableBadObjects.Add("pickedUp");
        availableBadObjects.Add("inWrongCell");
        availableBadObjects.Add("playerPunching");
        availableBadObjects.Add("wrongRoutine");
        availableBadObjects.Add("notAtWork");
        availableBadObjects.Add("noOutfit");
        availableBadObjects.Add("guardNonInmateOutfit");
        availableBadObjects.Add("inmateNonInmateOutfit");
        availableBadObjects.Add("highHeat");
        availableBadObjects.Add("inmateBreakingTile");
        availableBadObjects.Add("guardBreakingTile");
        availableBadObjects.Add("item");
        availableBadObjects.Add("outsideOnInsideMap");
        availableBadObjects.Add("npcLoot");
        availableBadObjects.Add("noDummy");//
        availableBadObjects.Add("missedRollcall");
        availableBadObjects.Add("outLate");//
        availableBadObjects.Add("inmatePunch");
        availableBadObjects.Add("toilet");
        availableBadObjects.Add("untie");
        availableBadObjects.Add("sheets");
        availableBadObjects.Add("stepladder");
        availableBadObjects.Add("inUnsafeZone");
        availableBadObjects.Add("openHole");//
        availableBadObjects.Add("openWall");//
        availableBadObjects.Add("openFence");//
        availableBadObjects.Add("openBars");//
        availableBadObjects.Add("openVent");//
    }
    private IEnumerator LookWait()
    {
        float rand = UnityEngine.Random.Range(0f, .25f);
        yield return new WaitForSeconds(rand);
        StartCoroutine(Look());
    }
    private void OnDisable()
    {
        StopAllCoroutines(); //this is for debugging
    }
    private IEnumerator Look()
    {
        while (true)
        {
            if (pc.isPaused || GetComponent<NPCCollectionData>().npcData.isSleeping || GetComponent<NPCCollectionData>().npcData.isDead || currentMap.tutorial)
            {
                yield return null;
                continue;
            }
            
            switch (GetComponent<NPCAnimation>().lookDir)
            {
                case "up":
                    currentVectors = upVectors;
                    break;
                case "right":
                    currentVectors = rightVectors;
                    break;
                case "left":
                    currentVectors = leftVectors;
                    break;
                case "down":
                    currentVectors = downVectors;
                    break;
                case "any":
                    currentVectors = upVectors;
                    break;
                default:
                    currentVectors = upVectors;
                    break;
            }

            foreach (Vector2 vector in currentVectors)
            {
                RaycastHit2D[] wallHits = Physics2D.RaycastAll(transform.position, vector, rangeOfSight, LayerMask.GetMask("Ground"));

                RaycastHit2D? wallHit = null;
                foreach (RaycastHit2D aHit in wallHits)
                {
                    Tile tile = TileTools.GetTileObj(aHit.collider.gameObject, currentMap);
                    if(tile != null && !tile.seeThrough)
                    {
                        wallHit = aHit;
                        break;
                    }
                }

                if (wallHit.HasValue)
                {
                    Debug.DrawLine(transform.position, wallHit.Value.point, Color.red);
                }
                else
                {
                    Debug.DrawLine(transform.position, new Vector2(transform.position.x, transform.position.y) + vector * rangeOfSight, Color.green);
                }

                Vector2 direction = vector;
                float distance = rangeOfSight;

                if (wallHit.HasValue)
                {
                    distance = wallHit.Value.distance;
                }

                RaycastHit2D[] badHits = Physics2D.RaycastAll(
                    transform.position,
                    direction,
                    distance,
                    LayerMask.GetMask("Ground")
                );

                RaycastHit2D? badHit = null;
                foreach (RaycastHit2D aHit in badHits)
                {
                    if (aHit.collider.CompareTag("BadObject"))
                    {
                        if (aHit.collider.name == "missedRollcall")//take priority
                        {
                            badHit = aHit;
                            SeeBadAction(aHit.transform.gameObject);
                        }

                        if (availableBadObjects.Contains(aHit.collider.name) && !GetComponent<NPCCombat>().isAggro && aHit.collider.name != "playerPunching")
                        {
                            badHit = aHit;
                            SeeBadAction(aHit.transform.gameObject);
                        }
                        else if (availableBadObjects.Contains(aHit.collider.name) && aHit.collider.name == "playerPunching")
                        {
                            badHit = aHit;
                            SeeBadAction(aHit.transform.gameObject);
                        }
                    }
                }

                if (badHit.HasValue)
                {
                    Debug.DrawLine(transform.position, badHit.Value.point, Color.red);
                }
                else
                {
                    Debug.DrawLine(transform.position, new Vector2(transform.position.x, transform.position.y) + vector * rangeOfSight, Color.green);
                }
            }
            yield return new WaitForSeconds(.25f);
        }
    }
    public void SeeBadAction(GameObject badObject)
    {        
        if(badObject.name != "highHeat") //add things here that shouldnt have a cooldown
        {
            availableBadObjects.Remove(badObject.name);
        }
        
        BadObjectData data = badObject.GetComponent<BadObjectData>();
        bool isGuard = GetComponent<NPCCollectionData>().npcData.isGuard;
        bool playSound = false;

        if(data.attachedObject == player.gameObject && player.GetComponent<PlayerCollectionData>().playerData.isDead)
        {
            return;
        }
        if (!badObject.name.Contains("open"))
        {
            if (data.forInmate && isGuard)
            {
                return;
            }
            if (!data.forInmate && !isGuard)
            {
                return;
            }
        }
        else //decided to just write in the code for openHole, etc... for inmates because i didnt wanna have to make more badobjects
        {
            if (!isGuard)
            {
                if(GetComponent<NPCCollectionData>().npcData.opinion < 50)
                {
                    NPCSpeech speechScript = GetComponent<NPCSpeech>();
                    StartCoroutine(speechScript.MakeTextBox(speechScript.GetMessage("SeeEscape_Call"), transform, true));
                    if (guardsNotSpecial.Count > 0)
                    {
                        List<Transform> availableGuards = new List<Transform>();
                        foreach (Transform guard in guardsNotSpecial)
                        {
                            if (!guard.GetComponent<NPCCollectionData>().npcData.isDead &&
                                !guard.GetComponent<NPCCombat>().isAggro &&
                                !guard.GetComponent<NPCCollectionData>().npcData.isSleeping)
                            {
                                availableGuards.Add(guard);
                            }
                        }

                        if (availableGuards.Count > 0)
                        {
                            int rand = UnityEngine.Random.Range(0, availableGuards.Count);
                            availableGuards[rand].GetComponent<NPCAI>().SendToPos(transform.position);
                        }
                    }
                    player.GetComponent<PlayerCollectionData>().playerData.heat += 30;
                }
                return;
            }
        }

        if (badObject.name == "missedRollcall")
        {
            lockdownScript.StopLockdown();
            return;
        }
        
        if(badObject.name == "sheets")
        {
            if(GetComponent<NPCCollectionData>().npcData.opinion > 30)
            {
                return;
            }
        }

        //add heat
        int heatToAdd = 0;
        if (data.isMultiplied)
        {
            heatToAdd = data.heatGain * map.npcLevel;
        }
        else if(!data.isMultiplied)
        {
            heatToAdd = data.heatGain;
        }
        if(heatToAdd > 0)
        {
            player.GetComponent<PlayerCollectionData>().playerData.heat += heatToAdd;
            if(badObject.name != "guardNonInmateOutfit" && badObject.name != "inmateNonInmateOutfit")
            {
                StartCoroutine(statEffectsScript.MakeEffect(transform, "heat", GetComponent<SpriteRenderer>().sortingLayerName));
                if (isGuard)
                {
                    playSound = true;
                }
            }
        }

        //set heat
        if (data.heatSet != -1)
        {
            player.GetComponent<PlayerCollectionData>().playerData.heat = data.heatSet;
            StartCoroutine(statEffectsScript.MakeEffect(transform, "heat", GetComponent<SpriteRenderer>().sortingLayerName));
            if (isGuard)
            {
                playSound = true;
            }
        }

        //should aggro
        if (data.shouldAggro) //make this also work for searching inmate desks when the same inmate sees it
        {
            if(data.forInmate && GetComponent<NPCCollectionData>().npcData.displayName == data.specificInmate && !GetComponent<NPCCollectionData>().npcData.isRecruited)
            {
                GetComponent<NPCCombat>().isAggro = true;
                GetComponent<NPCCombat>().target = data.attachedObject;
            }
            else if (!data.forInmate)
            {
                GetComponent<NPCCombat>().isAggro = true;
                GetComponent<NPCCombat>().target = data.attachedObject;
                playSound = true;
                DistractionFavor();
            }
        }

        //solitary
        if (data.solitary)
        {
            if (solitaryDict.ContainsKey(badObject.name))
            {
                StartCoroutine(solitaryScript.GoToSolitary(solitaryDict[badObject.name]));
            }
            else
            {
                StartCoroutine(solitaryScript.GoToSolitary("CaughtTakeover"));//not sure what you were tthinking... (its a decent one for general solitary)
            }
            playSound = true;
        }

        //item
        if (data.item)
        {
            StartCoroutine(GoToItem(badObject));
        }

        //toilet
        if (data.toilet)
        {
            playSound = true;
            StartCoroutine(ToiletUnclog(data.attachedObject.transform));
        }

        //untie
        if (data.untie)
        {
            StartCoroutine(Untie(data.attachedObject));
        }

        //sheets
        if (data.sheets)
        {
            StartCoroutine(TakeSheetsDown(data.attachedObject.transform));
        }

        //stepladders
        if (badObject.name == "stepladder") //for some reason the stepladder bool isnt being set properly
        {
            StartCoroutine(TakeStepladder(data.attachedObject.transform));
        }

        //message type
        if(data.messageType != null)
        {
            NPCSpeech speechScript = GetComponent<NPCSpeech>();
            if (data.messageType != "I saw that" && data.messageType != "The heck?")
            {
                if (data.attachedObject.name == "Player" || data.attachedObject.name == "Sheet")
                {
                    StartCoroutine(speechScript.MakeTextBox(speechScript.GetMessage(data.messageType), transform, true));
                }
                else if(data.attachedObject.name.Contains("Inmate"))
                {
                    StartCoroutine(speechScript.MakeTextBox(speechScript.GetMessage(data.messageType), transform, true, data.attachedObject.GetComponent<NPCCollectionData>().npcData.displayName.Replace("\n", "").Replace("\r", "")));
                }
            }
            else if (data.messageType == "I saw that")
            {
                string msg = "I saw that, $name!";
                StartCoroutine(speechScript.MakeTextBox(msg, transform, true));
            }
            else if(data.messageType == "The heck?")
            {
                string msg = "The heck?";
                StartCoroutine(speechScript.MakeTextBox(msg, transform, true));
            }
        }

        //should call
        if (data.shouldCall)
        {
            if(guardsNotSpecial.Count > 0)
            {
                List<Transform> availableGuards = new List<Transform>();
                foreach(Transform guard in guardsNotSpecial)
                {
                    if(!guard.GetComponent<NPCCollectionData>().npcData.isDead &&
                        !guard.GetComponent<NPCCombat>().isAggro &&
                        !guard.GetComponent<NPCCollectionData>().npcData.isSleeping)
                    {
                        availableGuards.Add(guard);
                    }
                }

                if(availableGuards.Count > 0)
                {
                    int rand = UnityEngine.Random.Range(0, availableGuards.Count);
                    availableGuards[rand].GetComponent<NPCAI>().SendToPos(transform.position);
                }
            }
        }

        //do timers
        if (badObject.name != "guardNonInmateOutfit" && badObject.name != "inmateNonInmateOutfit")
        {
            StartCoroutine(SeeBadCooldown(5, badObject.name));
        }
        else if (badObject.name == "guardNonInmateOutfit" || badObject.name == "inmateNonInmateOutfit")
        {
            StartCoroutine(SeeBadCooldown(2, badObject.name));
        }

        if (playSound && data.attachedObject.name == "Player")
        {
            PSoundController.PlaySound("lose");
        }
    }
    private IEnumerator TakeStepladder(Transform stepladder)
    {
        GetComponent<NPCAI>().SendToPos(stepladder.position);
        while (true)
        {
            if (stepladder == null)
            {
                yield break;
            }
            if (Vector2.Distance(transform.position, stepladder.position) < .4f)
            {
                break;
            }
            if (!GetComponent<NPCAI>().enabled || GetComponent<NPCCollectionData>().npcData.isDead)
            {
                yield break;
            }
            yield return null;
        }
        foreach(Transform bo in badObjects)
        {
            if(bo.GetComponent<BadObjectData>().attachedObject == stepladder.gameObject && bo.name == "stepladder")
            {
                Destroy(bo.gameObject);
                break;
            }
        }
        particlesScript.CreateDust(stepladder.transform.position, 1, GetComponent<SpriteRenderer>().sortingLayerName);
        Destroy(stepladder.gameObject);
    }
    private IEnumerator TakeSheetsDown(Transform sheets)
    {
        List<Vector3> vectors = new List<Vector3>
        {
            new Vector3(0, -1.6f), new Vector3(0, 1.6f), new Vector3(-1.6f, 0), new Vector3(1.6f, 0)
        };
        Vector2 goToVector = Vector2.zero;
        for(int i = 0; i < 4; i++)
        {
            GameObject checkerObj = new GameObject("CheckerObj");
            checkerObj.AddComponent<BoxCollider2D>().size = new Vector2(.8f, .8f);
            checkerObj.AddComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeAll;
            checkerObj.GetComponent<BoxCollider2D>().isTrigger = true;
            checkerObj.layer = LayerMask.NameToLayer("Ground");
            checkerObj.transform.position = sheets.position + vectors[i];
            yield return new WaitForFixedUpdate();

            Collider2D checkerCollider = checkerObj.GetComponent<BoxCollider2D>();
            List<Collider2D> hitColliders = new List<Collider2D>();
            ContactFilter2D filter = ContactFilter2D.noFilter;
            checkerCollider.Overlap(filter, hitColliders);
            bool hitDigable = false;
            foreach (Collider2D col in hitColliders)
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

        GetComponent<NPCAI>().SendToPos(goToVector);

        while (true)
        {
            if(Vector2.Distance(transform.position, goToVector) <= .1f)
            {
                break;
            }
            yield return null;
        }

        particlesScript.CreateDust(sheets.position, 1, GetComponent<SpriteRenderer>().sortingLayerName);
        Destroy(sheets.gameObject);

        GameObject sheetFall = new GameObject("SheetFall");
        sheetFall.AddComponent<SpriteRenderer>().drawMode = SpriteDrawMode.Sliced;
        DataSender ds = DataSender.instance;
        sheetFall.GetComponent<SpriteRenderer>().sprite = ds.PrisonObjectImages[242];
        sheetFall.GetComponent<SpriteRenderer>().sortingOrder = 2;
        sheetFall.GetComponent<SpriteRenderer>().sortingLayerName = "Ground";
        sheetFall.GetComponent<SpriteRenderer>().size = new Vector2(1.6f, 1.6f);
        sheetFall.transform.position = goToVector;

        for(int i = 0; i < 5; i++)
        {
            float time = 0f;
            while(time < .133f)
            {
                if (pc.isPaused)
                {
                    yield return null;
                    continue;
                }
                time += Time.deltaTime;
                yield return null;
            }

            sheetFall.GetComponent<SpriteRenderer>().enabled = false;

            time = 0f;
            while (time < .133f)
            {
                if (pc.isPaused)
                {
                    yield return null;
                    continue;
                }
                time += Time.deltaTime;
                yield return null;
            }

            if(i != 4)
            {
                sheetFall.GetComponent<SpriteRenderer>().enabled = true;
            }
        }
        Destroy(sheetFall);
    }
    private IEnumerator ToiletUnclog(Transform toilet)
    {
        //check for surrounding free tiles to walk to
        List<Vector3> vectors = new List<Vector3>
        {
            new Vector3(1.6f, 0), new Vector3(-1.6f, 0), new Vector3(0, 1.6f), new Vector3(0, -1.6f)
        };
        Vector2 goToVector = Vector2.zero;
        for(int i = 0; i < 4; i++)
        {
            GameObject checkerObj = new GameObject("CheckerObj");
            checkerObj.AddComponent<BoxCollider2D>().size = new Vector2(.8f, .8f);
            checkerObj.AddComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeAll;
            checkerObj.GetComponent<BoxCollider2D>().isTrigger = true;
            checkerObj.layer = LayerMask.NameToLayer("Ground");
            checkerObj.transform.position = toilet.position + vectors[i];
            yield return new WaitForFixedUpdate();

            Collider2D checkerCollider = checkerObj.GetComponent<BoxCollider2D>();
            List<Collider2D> hitColliders = new List<Collider2D>();
            ContactFilter2D filter = ContactFilter2D.noFilter;
            checkerCollider.Overlap(filter, hitColliders);
            bool hitDigable = false;
            foreach (Collider2D col in hitColliders)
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

        GetComponent<NPCAI>().SendToPos(goToVector);

        NPCCollectionData npcColData = GetComponent<NPCCollectionData>();
        while (true)
        {
            if(Vector2.Distance(goToVector, transform.position) <= .1f)
            {
                break;
            }
            if(npcColData.npcData.isAggro || npcColData.npcData.isDead)
            {
                yield break;
            }
            yield return null;
        }

        bool shouldSolitary = false;
        ToiletInv inv = toilet.GetComponent<ToiletInv>();
        foreach(ItemData data in inv.toiletInv)
        {
            if (data.isContraband)
            {
                shouldSolitary = true;
                break;
            }
        }

        if (shouldSolitary)
        {
            StartCoroutine(solitaryScript.GoToSolitary("CaughtToilet"));
        }
        toiletMenuScript.UnclogToilet(toilet.gameObject);
    }
    private IEnumerator Untie(GameObject target)
    {
        //get floor npc is on
        Collider2D[] hitColliders = Physics2D.OverlapPointAll(target.transform.position);
        Vector2 floorPos = Vector2.zero;
        foreach(Collider2D collider in hitColliders)
        {
            if(collider.gameObject.CompareTag("Digable") && collider.gameObject.layer == LayerMask.NameToLayer("Ground"))
            {
                floorPos = collider.transform.position;
                break;
            }
        }
        if(floorPos == Vector2.zero)
        {
            yield break;
        }

        GetComponent<NPCAI>().SendToPos(floorPos);
        NPCCollectionData npcColData = GetComponent<NPCCollectionData>();
        while (true)
        {
            if(Vector2.Distance(floorPos, transform.position) <= .1f)
            {
                break;
            }
            if(npcColData.npcData.isAggro || npcColData.npcData.isDead)
            {
                yield break;
            }
            yield return null;
        }

        npcColData.npcData.isTied = false;

        if(npcColData.npcData.opinion < 50)
        {
            StartCoroutine(target.GetComponent<NPCSpeech>().MakeTextBox("It was $name!", target.transform, false));
            player.GetComponent<PlayerCollectionData>().playerData.heat = 99;
        }
    }
    private void DistractionFavor()
    {
        List<Mission> distractionMissions = new List<Mission>();
        foreach(Mission mission in missionAskScript.savedMissions)
        {
            if(mission.type == "distract")
            {
                distractionMissions.Add(mission);
            }
        }


        if(distractionMissions.Count == 0)
        {
            return;
        }

        string currentPeriod = scheduleScript.period;
        foreach(Mission mission in distractionMissions)
        {
            if(mission.period == currentPeriod)
            {
                specialMessagesScript.MakeMessage("You completed a Favor!\n+$" + mission.pay, "favor");
                player.GetComponent<PlayerCollectionData>().playerData.money += mission.pay;
                missionAskScript.savedMissions.Remove(mission);
                escapingScript.good += 10;
            }
        }
    }
    private IEnumerator GoToItem(GameObject badObject)
    {
        GetComponent<NPCAI>().SendToPos(badObject.transform.position);
        while (true)
        {
            if(badObject == null)
            {
                yield break;
            }
            if(Vector2.Distance(transform.position, badObject.transform.position) < .4f)
            {
                break;
            }
            if (!GetComponent<NPCAI>().enabled || GetComponent<NPCCollectionData>().npcData.isDead)
            {
                yield break;
            }
            yield return null;
        }
        ItemData itemData = badObject.GetComponent<BadObjectData>().attachedObject.GetComponent<ItemCollectionData>().itemData;
        if (itemData.causeSolitary)
        {
            switch (itemData.id)
            {
                case 123:
                    StartCoroutine(solitaryScript.GoToSolitary("CaughtDirt"));
                    break;
                case 154:
                    StartCoroutine(solitaryScript.GoToSolitary("CaughtWallBlock"));
                    break;
                case 151:
                    StartCoroutine(solitaryScript.GoToSolitary("CaughtVentCover"));
                    break;
                default:
                    StartCoroutine(solitaryScript.GoToSolitary("CaughtItem"));// a good general one ig
                    break;
            }
            yield break;
        }
        Destroy(badObject.GetComponent<BadObjectData>().attachedObject);
        Destroy(badObject);
    }

    private IEnumerator SeeBadCooldown(float time, string name)
    {
        yield return new WaitForSeconds(time);
        availableBadObjects.Add(name);
    }
}
