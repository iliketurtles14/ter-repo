using NavMeshPlus.Components;
using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Resources;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using UnityEngine.UIElements;
using UnityEngine.XR;
using Image = UnityEngine.UI.Image;

public class ItemBehaviours : MonoBehaviour
{
    private InventorySelection selectionScript;
    private WeedController weedScript;
    private Jobs jobsScript;
    private PauseController pc;
    private Transform badObjects;
    private MakeBadObject mbo;
    private WarningMessage warningScript;
    private Solitary solitaryScript;
    private Transform player;
    private Particles particlesScript;
    private HoleClimb holeClimbScript; //for sprites
    private Transform tiles;
    private ItemData selectedItemData;
    private ItemData usedItemData;
    private GameObject InventoryCanvas;
    private HPAChecker HPAScript;
    private ItemDataCreator creator;
    private List<GameObject> invSlots = new List<GameObject>();
    private int playerLayer;
    private int groundLayer;
    private int undergroundLayer;
    private int ventLayer;
    private int roofLayer;
    public int slotNumber;
    private int usedSlotNumber;
    private List<InventoryItem> inventoryList;
    private Inventory inventoryScript;
    private MouseCollisionOnItems mcs;
    private GeneratorController genScript;
    private Electrocution electrocutionScript;
    private GameObject barLine;
    private GameObject actionBarPanel;
    public bool barIsMoving;
    private Transform PlayerTransform;
    private Transform oldPlayerTransform;
    public bool cancelBar;
    private TextMeshProUGUI ActionTextBox;
    private int whatSlot;
    private Sprite clearSprite;
    public Sprite hole24;
    public Sprite hole49;
    public Sprite hole74;
    public Sprite hole99;
    public Sprite holeUp24;
    public Sprite holeUp49;
    public Sprite holeUp74;
    public Sprite holeUp99;
    public Sprite emptyDirtSprite;
    public Sprite holeUp100;
    public Sprite hole100;
    public Sprite rockSprite;
    public Sprite emptyVentSprite;
    private string whatAction;
    private bool isBusy;
    private bool fatigued;
    //general
    public bool isDigging;
    public bool isChipping;
    public bool isCutting;
    public bool isScrewing;
    public bool isWeeding;
    public bool isCleaning;
    //breaking
    public bool selectedChippingItem;
    public bool selectedCuttingItem;
    public bool selectedDiggingItem;
    public bool selectedVentBreakingItem;
    public bool selectedCleaningItem;
    public bool selectedGardeningItem;
    public bool goodForDig;
    public bool goodForDig1;
    public bool goodForDig2;
    public bool halfDug;
    public GameObject halfDugHole;
    public GameObject halfDugHoleUp;
    public GameObject lastDugTile;
    private bool shouldMakeDirt;
    private GameObject floorObject;
    private GameObject dirtObject;
    private bool holeIsStable;
    //roping/grapling
    public GameObject ropeTile;
    public GameObject touchedTileObject;
    public GameObject emptyVentCover;
    public int currentHeight;
    public int ropeTileHeight;
    public bool isRoping;
    private Map currentMap;
    private VitalController vitalScript;
    private PlayerCollectionData playerColData;
    public void Start()
    {
        electrocutionScript = GetComponent<Electrocution>();
        genScript = GetComponent<GeneratorController>();
        selectionScript = GetComponent<InventorySelection>();
        holeClimbScript = GetComponent<HoleClimb>();
        tiles = RootObjectCache.GetRoot("Tiles").transform;
        InventoryCanvas = RootObjectCache.GetRoot("InventoryCanvas");
        inventoryScript = GetComponent<Inventory>();
        mcs = RootObjectCache.GetRoot("InventoryCanvas").transform.Find("MouseOverlay").GetComponent<MouseCollisionOnItems>();
        barLine = Resources.Load<GameObject>("BarLine");
        actionBarPanel = InventoryCanvas.transform.Find("ActionBarPanel").gameObject;
        PlayerTransform = RootObjectCache.GetRoot("Player").transform;
        oldPlayerTransform = RootObjectCache.GetRoot("OldPlayerTransformObject").transform;
        ActionTextBox = InventoryCanvas.transform.Find("ActionText").GetComponent<TextMeshProUGUI>();
        clearSprite = Resources.Load<Sprite>("PrisonResources/UI Stuff/clear");
        HPAScript = PlayerTransform.GetComponent<HPAChecker>();
        emptyVentCover = Resources.Load<GameObject>("PrisonPrefabs/Objects/EmptyVentCover");
        player = RootObjectCache.GetRoot("Player").transform;
        particlesScript = GetComponent<Particles>();
        creator = GetComponent<ItemDataCreator>();
        solitaryScript = GetComponent<Solitary>();
        warningScript = GetComponent<WarningMessage>();
        mbo = GetComponent<MakeBadObject>();
        badObjects = RootObjectCache.GetRoot("BadObjects").transform;
        pc = GetComponent<PauseController>();
        vitalScript = player.GetComponent<VitalController>();
        playerColData = player.GetComponent<PlayerCollectionData>();
        weedScript = GetComponent<WeedController>();
        jobsScript = GetComponent<Jobs>();
        
        playerLayer = LayerMask.NameToLayer("Player");
        groundLayer = LayerMask.NameToLayer("Ground");
        undergroundLayer = LayerMask.NameToLayer("Underground");
        ventLayer = LayerMask.NameToLayer("Vents");
        roofLayer = LayerMask.NameToLayer("Player");

        foreach (Transform slot in InventoryCanvas.transform.Find("GUIPanel"))
        {
            invSlots.Add(slot.gameObject);
        }

        InventoryCanvas.transform.Find("ActionBar").GetComponent<Image>().enabled = false;
        ActionTextBox.text = "";
        StartCoroutine(StartWait());
    }
    private IEnumerator StartWait()
    {
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        currentMap = GetComponent<LoadPrison>().currentMap;
    }
    public void Update()
    {
        //define vars
        inventoryList = inventoryScript.inventory;

        if (selectionScript.aSlotSelected)
        {
            if (selectionScript.slot1Selected) { slotNumber = 0; }
            else if (selectionScript.slot2Selected) { slotNumber = 1; }
            else if (selectionScript.slot3Selected) { slotNumber = 2; }
            else if (selectionScript.slot4Selected) { slotNumber = 3; }
            else if (selectionScript.slot5Selected) { slotNumber = 4; }
            else if (selectionScript.slot6Selected) { slotNumber = 5; }

            selectedItemData = inventoryList[slotNumber].itemData;
        }
        else { selectedItemData = null; }

        fatigued = playerColData.playerData.energy >= 100;

        //HPA stuff
        HPAScript.isChipping = isChipping;
        HPAScript.isCutting = isCutting;
        HPAScript.isDigging = isDigging;
        HPAScript.isScrewing = isScrewing;
        HPAScript.isRoping = isRoping;

        isBusy = HPAScript.isBusy;

        ///BREAKING TILES
        //vars

        if (selectionScript.aSlotSelected)
        {
            if (selectedItemData.chippingPower != -1) { selectedChippingItem = true; }
            else { selectedChippingItem = false; }
            if (selectedItemData.cuttingPower != -1) { selectedCuttingItem = true; }
            else { selectedCuttingItem = false; }
            if (selectedItemData.diggingPower != -1) { selectedDiggingItem = true; }
            else { selectedDiggingItem = false; }
            if (selectedItemData.ventBreakingPower != -1) { selectedVentBreakingItem = true; }
            else { selectedVentBreakingItem = false; }
            if(selectedItemData.id == 57 || selectedItemData.id == 63) { selectedCleaningItem = true; }
            else { selectedCleaningItem = false; }
            if (selectedItemData.id == 61) { selectedGardeningItem = true; }
            else { selectedGardeningItem = false; }
        }
        else if (!selectionScript.aSlotSelected) 
        {
            Deselect();
        }

        //gardening
        if(!isBusy && mcs.isTouchingWeed && Input.GetMouseButtonDown(0) && selectedGardeningItem && !barIsMoving)
        {
            float distance = Vector2.Distance(PlayerTransform.position, mcs.touchedWeed.transform.position);
            if(distance <= 2.4f)
            {
                if (fatigued)
                {
                    StartCoroutine(warningScript.CreateWarningMessage("You are too fatigued."));
                    PSoundController.PlaySound("lose");
                    return;
                }

                whatAction = "weeding";
                touchedTileObject = mcs.touchedWeed.gameObject;
                isWeeding = true;
                StartCoroutine(DrawActionBar(true, true));
                CreateActionText("Weeding");
                Deselect();
            }
        }
        else if(Input.GetMouseButtonDown(0) && barIsMoving && selectionScript.aSlotSelected)
        {
            Deselect();
        }
        //clearning (also for poops)
        if(!isBusy && mcs.isTouchingSpill && Input.GetMouseButtonDown(0) && selectedCleaningItem && !barIsMoving)
        {
            float distance = Vector2.Distance(PlayerTransform.position, mcs.touchedSpill.transform.position);
            if(distance <= 2.4f)
            {
                if (fatigued)
                {
                    StartCoroutine(warningScript.CreateWarningMessage("You are too fatigued."));
                    PSoundController.PlaySound("lose");
                    return;
                }

                whatAction = "cleaning";
                touchedTileObject = mcs.touchedSpill.gameObject;
                isCleaning = true;
                StartCoroutine(DrawActionBar(true, true));
                CreateActionText("Cleaning");
                Deselect();
            }
        }
        else if(Input.GetMouseButtonDown(0) && barIsMoving && selectionScript.aSlotSelected)
        {
            Deselect();
        }
        //chipping
        if (!isBusy && mcs.isTouchingWall && Input.GetMouseButtonDown(0) && selectedChippingItem && !barIsMoving)
        {
            float distance = Vector2.Distance(PlayerTransform.position, mcs.touchedWall.transform.position);
            if (distance <= 2.4f)
            {
                if (fatigued)
                {
                    StartCoroutine(warningScript.CreateWarningMessage("You are too fatigued."));
                    PSoundController.PlaySound("lose");
                    return;
                }

                whatAction = "chipping";
                touchedTileObject = mcs.touchedWall.gameObject;
                isChipping = true;
                StartCoroutine(DrawActionBar(true, true));
                CreateActionText("Chipping");
                Deselect();
            }
        }
        else if(Input.GetMouseButtonDown(0) && barIsMoving && selectionScript.aSlotSelected)
        {
            Deselect();
        }
        //cutting fences
        if(!isBusy && mcs.isTouchingFence && Input.GetMouseButtonDown(0) && selectedCuttingItem && !barIsMoving)
        {
            float distance = Vector2.Distance(PlayerTransform.position, mcs.touchedFence.transform.position);
            if(distance <= 2.4f)
            {
                if (fatigued)
                {
                    StartCoroutine(warningScript.CreateWarningMessage("You are too fatigued."));
                    PSoundController.PlaySound("lose");
                    return;
                }

                whatAction = "cutting fence";
                touchedTileObject = mcs.touchedFence.gameObject;
                isCutting = true;
                StartCoroutine(DrawActionBar(true, true));
                CreateActionText("Cutting");
                Deselect();
            }
        }else if(Input.GetMouseButtonDown(0) && barIsMoving && selectionScript.aSlotSelected)
        {
            Deselect();
        }
        //cutting electric fences
        if(!isBusy && mcs.isTouchingElectricFence && Input.GetMouseButtonDown(0) && selectedCuttingItem && !barIsMoving)
        {
            float distance = Vector2.Distance(PlayerTransform.position, mcs.touchedElectricFence.transform.position);
            if(distance <= 2.4f)
            {
                if (fatigued)
                {
                    StartCoroutine(warningScript.CreateWarningMessage("You are too fatigued."));
                    PSoundController.PlaySound("lose");
                    return;
                }

                if (!genScript.genIsOff)
                {
                    electrocutionScript.Electrocute();
                    return;
                }
                whatAction = "cutting electric fence";
                touchedTileObject = mcs.touchedElectricFence.gameObject;
                isCutting = true;
                StartCoroutine(DrawActionBar(true, true));
                CreateActionText("Cutting");
                Deselect();
            }
        }
        else if(Input.GetMouseButtonDown(0) && barIsMoving && selectionScript.aSlotSelected)
        {
            Deselect();
        }
        //cutting bars
        if(!isBusy && mcs.isTouchingBars && Input.GetMouseButtonDown(0) && selectedCuttingItem && !barIsMoving)
        {
            float distance = Vector2.Distance(PlayerTransform.position, mcs.touchedBars.transform.position);
            if(distance <= 2.4f)
            {
                if (fatigued)
                {
                    StartCoroutine(warningScript.CreateWarningMessage("You are too fatigued."));
                    PSoundController.PlaySound("lose");
                    return;
                }

                whatAction = "cutting bars";
                touchedTileObject = mcs.touchedBars.gameObject;
                isCutting = true;
                StartCoroutine(DrawActionBar(true, true));
                CreateActionText("Cutting");
                Deselect();
            }
        }else if(Input.GetMouseButtonDown(0) && barIsMoving && selectionScript.aSlotSelected)
        {
            Deselect();
        }
        //unscrewing vents
        if(!isBusy && mcs.isTouchingVentCover && Input.GetMouseButtonDown(0) && selectedVentBreakingItem && !barIsMoving)
        {
            float distance = Vector2.Distance(PlayerTransform.position, mcs.touchedVentCover.transform.position);
            if(distance <= 2.4f)
            {
                if (fatigued)
                {
                    StartCoroutine(warningScript.CreateWarningMessage("You are too fatigued."));
                    PSoundController.PlaySound("lose");
                    return;
                }

                whatAction = "unscrewing vent";
                touchedTileObject = mcs.touchedVentCover.gameObject;
                isScrewing = true;
                StartCoroutine(DrawActionBar(true, true));
                CreateActionText("Unscrewing");
                Deselect();
            }
        }
        else if (Input.GetMouseButtonDown(0) && barIsMoving && selectionScript.aSlotSelected)
        {
            Deselect();
        }

        //cutting vents
        if (!isBusy && mcs.isTouchingVentCover && Input.GetMouseButtonDown(0) && selectedCuttingItem && !barIsMoving)
        {
            float distance = Vector2.Distance(PlayerTransform.position, mcs.touchedVentCover.transform.position);
            if (distance <= 2.4f)
            {
                if (fatigued)
                {
                    StartCoroutine(warningScript.CreateWarningMessage("You are too fatigued."));
                    PSoundController.PlaySound("lose");
                    return;
                }

                whatAction = "cutting vent";
                touchedTileObject = mcs.touchedVentCover.gameObject;
                isCutting = true;
                StartCoroutine(DrawActionBar(true, true));
                CreateActionText("Cutting");
                Deselect();
            }
        }
        else if (Input.GetMouseButtonDown(0) && barIsMoving && selectionScript.aSlotSelected)
        {
            Deselect();
        }

        //unscrewing slats
        if (!isBusy && mcs.isTouchingSlats && Input.GetMouseButtonDown(0) && selectedVentBreakingItem && !barIsMoving)
        {
            float distance = Vector2.Distance(PlayerTransform.position, mcs.touchedSlats.transform.position);
            if (distance <= 2.4f)
            {
                if (fatigued)
                {
                    StartCoroutine(warningScript.CreateWarningMessage("You are too fatigued."));
                    PSoundController.PlaySound("lose");
                    return;
                }

                whatAction = "unscrewing slats";
                touchedTileObject = mcs.touchedSlats.gameObject;
                isScrewing = true;
                StartCoroutine(DrawActionBar(true, true));
                CreateActionText("Unscrewing");
                Deselect();
            }
        }
        else if (Input.GetMouseButtonDown(0) && barIsMoving && selectionScript.aSlotSelected)
        {
            Deselect();
        }

        // cutting slats
        if (!isBusy && mcs.isTouchingSlats && Input.GetMouseButtonDown(0) && selectedCuttingItem && !barIsMoving)
        {
            float distance = Vector2.Distance(PlayerTransform.position, mcs.touchedSlats.transform.position);
            if (distance <= 2.4f)
            {
                if (fatigued)
                {
                    StartCoroutine(warningScript.CreateWarningMessage("You are too fatigued."));
                    PSoundController.PlaySound("lose");
                    return;
                }

                whatAction = "cutting slats";
                touchedTileObject = mcs.touchedSlats.gameObject;
                isCutting = true;
                StartCoroutine(DrawActionBar(true, true));
                CreateActionText("Cutting");
                Deselect();
            }
        }
        else if (Input.GetMouseButtonDown(0) && barIsMoving && selectionScript.aSlotSelected)
        {
            Deselect();
        }
        
        //digging down holes
        if(!isBusy && !Physics2D.GetIgnoreLayerCollision(playerLayer, groundLayer) && mcs.isTouchingFloor && Input.GetMouseButtonDown(0) && selectedDiggingItem && !barIsMoving)
        {
            float distance = Vector2.Distance(PlayerTransform.position, mcs.touchedFloor.transform.position);
            if(distance <= 2.4f)
            {
                if (fatigued)
                {
                    StartCoroutine(warningScript.CreateWarningMessage("You are too fatigued."));
                    PSoundController.PlaySound("lose");
                    return;
                }

                touchedTileObject = mcs.touchedFloor.gameObject;
                goodForDig = true;
                foreach(Transform tile in tiles.Find("Underground"))
                {
                    if(tile.position == mcs.touchedFloor.transform.position && !tile.CompareTag("Digable"))
                    {
                        goodForDig = false;
                        PSoundController.PlaySound("lose");
                        break;
                    }
                }
                whatAction = "digging down";
                if(touchedTileObject.GetComponent<TileCollectionData>().tileData.currentDurability != 100)
                {
                    shouldMakeDirt = false;
                }
                else
                {
                    shouldMakeDirt = true;
                }
                isDigging = true;
                StartCoroutine(DrawActionBar(true, true));
                CreateActionText("Digging");
                Deselect();
            }
        }

        //digging up holes
        if (!isBusy && !Physics2D.GetIgnoreLayerCollision(playerLayer, undergroundLayer) && mcs.isTouchingEmptyDirt && Input.GetMouseButtonDown(0) && selectedDiggingItem && !barIsMoving)
        {
            float distance = Vector2.Distance(PlayerTransform.position, mcs.touchedEmptyDirt.transform.position);
            if (distance <= 2.4f)
            {
                if (fatigued)
                {
                    StartCoroutine(warningScript.CreateWarningMessage("You are too fatigued."));
                    PSoundController.PlaySound("lose");
                    return;
                }

                touchedTileObject = mcs.touchedEmptyDirt.gameObject;
                foreach (Transform obj in tiles.Find("GroundObjects")) //checks if able to dig
                {
                    if (!obj.name.StartsWith("HalfHoleDown"))
                    {
                        if (obj.position != touchedTileObject.transform.position)
                        {
                            goodForDig1 = true;
                        }
                        else if (obj.position == touchedTileObject.transform.position)
                        {
                            goodForDig1 = false;
                            break;
                        }
                    }
                }
                foreach(Transform tile in tiles.Find("Ground"))
                {
                    if(tile.CompareTag("Digable") && tile.position == touchedTileObject.transform.position)
                    {
                        goodForDig2 = true;
                        break;
                    }
                    else
                    {
                        goodForDig2 = false;
                    }
                }
                if(goodForDig1 && goodForDig2)
                {
                    whatAction = "digging up";
                    isDigging = true;
                    StartCoroutine(DrawActionBar(true, true));
                    CreateActionText("Digging");
                    Deselect();
                }
            }
        }

        //digging normally
        if (!isBusy && !Physics2D.GetIgnoreLayerCollision(playerLayer, undergroundLayer) && mcs.isTouchingDirt && Input.GetMouseButtonDown(0) && selectedDiggingItem && !barIsMoving)
        {
            float distance = Vector2.Distance(PlayerTransform.position, mcs.touchedDirt.transform.position);
            if (distance <= 2.4f)
            {
                if (fatigued)
                {
                    StartCoroutine(warningScript.CreateWarningMessage("You are too fatigued."));
                    PSoundController.PlaySound("lose");
                    return;
                }

                touchedTileObject = mcs.touchedDirt;
                CheckStability(mcs.touchedDirt);
                if (!holeIsStable)
                {
                    return;
                }
                whatAction = "digging";
                isDigging = true;
                StartCoroutine(DrawActionBar(true, true));
                CreateActionText("Digging");
                Deselect();
            }
        }

        //chipping rocks
        if (!isBusy && mcs.isTouchingRock && Input.GetMouseButtonDown(0) && selectedChippingItem && !barIsMoving)
        {
            float distance = Vector2.Distance(PlayerTransform.position, mcs.touchedRock.transform.position);
            if (distance <= 2.4f)
            {
                if (fatigued)
                {
                    StartCoroutine(warningScript.CreateWarningMessage("You are too fatigued."));
                    PSoundController.PlaySound("lose");
                    return;
                }

                whatAction = "chipping rock";
                touchedTileObject = mcs.touchedRock;
                isChipping = true;
                StartCoroutine(DrawActionBar(true, true));
                CreateActionText("Chipping");
                Deselect();
            }
        }
        else if (Input.GetMouseButtonDown(0) && barIsMoving && selectionScript.aSlotSelected)
        {
            Deselect();
        }
        ///ROPES AND GRAPPLES
        //rope
        if (!isBusy && selectionScript.aSlotSelected && selectedItemData.id == 105 && Input.GetMouseButtonDown(0) && mcs.isTouchingRoofLedge && !isRoping)
        {
            float distance = Vector2.Distance(PlayerTransform.position, mcs.touchedRoofLedge.transform.position);
            if(distance <= 2.4f)
            {
                if (fatigued)
                {
                    StartCoroutine(warningScript.CreateWarningMessage("You are too fatigued."));
                    PSoundController.PlaySound("lose");
                    return;
                }

                touchedTileObject = mcs.touchedRoofLedge;
                StartCoroutine(Rope("rope"));
            }
        }

        //sheetrope
        if (!isBusy && selectionScript.aSlotSelected && selectedItemData.id == 131 && Input.GetMouseButtonDown(0) && mcs.isTouchingRoofLedge && !isRoping)
        {
            float distance = Vector2.Distance(PlayerTransform.position, mcs.touchedRoofLedge.transform.position);
            if (distance <= 2.4f)
            {
                if (fatigued)
                {
                    StartCoroutine(warningScript.CreateWarningMessage("You are too fatigued."));
                    PSoundController.PlaySound("lose");
                    return;
                }

                touchedTileObject = mcs.touchedRoofLedge;
                StartCoroutine(Rope("sheet"));
            }
        }

        //grapple
        if (!isBusy && selectionScript.aSlotSelected && selectedItemData.id == 102 && Input.GetMouseButtonDown(0) && mcs.isTouchingRoofLedge && !isRoping)
        {
            float distance = Vector2.Distance(PlayerTransform.position, mcs.touchedRoofLedge.transform.position);
            if (distance <= 2.4f)
            {
                if (fatigued)
                {
                    StartCoroutine(warningScript.CreateWarningMessage("You are too fatigued."));
                    PSoundController.PlaySound("lose");
                    return;
                }

                touchedTileObject = mcs.touchedRoofLedge;
                StartCoroutine(Rope("grapple"));
            }
        }

        //vvv keep at bottom vvv
        if (barIsMoving)
        {
            float distance = Vector2.Distance(oldPlayerTransform.position, PlayerTransform.position);
            if(distance > .01f)
            {
                StopCoroutine(DrawActionBar(false, false));
                DestroyActionBar();
            }
        }
    }
    public IEnumerator Rope(string identifier)
    {
        usedItemData = selectedItemData;
        usedSlotNumber = slotNumber;
        TileData touchedTileData = touchedTileObject.GetComponent<TileCollectionData>().tileData;
        ropeTile = null;
        Tile tile = TileTools.GetTileObj(touchedTileObject, currentMap);
        string roofLedgeType = tile.GetRoofLedgeType();

        if((roofLedgeType == "vertHigh" || roofLedgeType == "horiHigh") && 
            selectedItemData.id != 102)
        {
            yield break;
        }

        //get tile to rope to
        Vector3 ropeTilePos = new Vector3();
        if(roofLedgeType == "vertLedge" || roofLedgeType == "vertHigh")
        {
            if (PlayerTransform.position.x < touchedTileObject.transform.position.x)//if player is to the left of the ledge
            {
                ropeTilePos.x = touchedTileObject.transform.position.x + 1.6f;
            }
            else if (PlayerTransform.position.x > touchedTileObject.transform.position.x)//if player is to the right of the ledge
            {
                ropeTilePos.x = touchedTileObject.transform.position.x - 1.6f;
            }
            ropeTilePos.y = touchedTileObject.transform.position.y;
            ropeTilePos.z = touchedTileObject.transform.position.z;
        }
        else if(roofLedgeType == "horiLedge" || roofLedgeType == "horiHigh")
        {
            if (PlayerTransform.position.y < touchedTileObject.transform.position.y)//if player is below the ledge
            {
                ropeTilePos.y = touchedTileObject.transform.position.y + 1.6f;
            }
            else if (PlayerTransform.position.y > touchedTileObject.transform.position.y)//if player is above the ledge
            {
                ropeTilePos.y = touchedTileObject.transform.position.y - 1.6f;
            }
            ropeTilePos.x = touchedTileObject.transform.position.x;
            ropeTilePos.z = touchedTileObject.transform.position.z;
        }
        //check if there is an obstacle in the way or if its a rope off the roof
        GameObject aChecker = new GameObject("Checker");
        aChecker.AddComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeAll;
        aChecker.AddComponent<BoxCollider2D>().isTrigger = true;
        aChecker.GetComponent<BoxCollider2D>().size = new Vector2(1.5f, 1.5f);
        aChecker.transform.position = ropeTilePos;
        aChecker.layer = LayerMask.NameToLayer("Roof");
        ContactFilter2D aFilter = new ContactFilter2D
        {
            useLayerMask = false,
            useTriggers = true,
        };
        List<Collider2D> aContacts = new List<Collider2D>();
        yield return new WaitForFixedUpdate();
        int aCount = aChecker.GetComponent<BoxCollider2D>().GetContacts(aFilter, aContacts);
        bool aShouldGo = true;
        for (int i = 0; i < aCount; i++)
        {
            Collider2D col = aContacts[i];
            if (col.gameObject.GetComponent<Collider2D>() != null && !col.gameObject.GetComponent<Collider2D>().isTrigger)
            {
                aShouldGo = false;
                break;
            }
            else if(col.gameObject.GetComponent<TileCollectionData>() != null)
            {
                ropeTile = col.gameObject;
            }
        }
        Destroy(aChecker);
        if (aCount == 0)
        {
            ropeTile = null;
        }
        else if (!aShouldGo)
        {
            yield break;
        }
        //the ropeTile being null means that you are roping/grappling off of the roof instead of onto another part of the roof
        if(ropeTile == null && roofLedgeType != "vertLedge" && roofLedgeType != "horiLedge")//check if roping off the roof normally
        {
            //check if there is an obstacle in the way
            Vector3 obstacleOffset = new Vector3(0, -1.6f, 0);
            GameObject checker = new GameObject("Checker");
            checker.AddComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeAll;
            checker.AddComponent<BoxCollider2D>().isTrigger = true;
            checker.GetComponent<BoxCollider2D>().size = new Vector2(1.5f, 1.5f);
            checker.transform.position = ropeTilePos + obstacleOffset;
            checker.layer = LayerMask.NameToLayer("Ground");
            ContactFilter2D filter = new ContactFilter2D
            {
                useLayerMask = false,
                useTriggers = true,
            };
            List<Collider2D> contacts = new List<Collider2D>();
            yield return new WaitForFixedUpdate();
            int count = checker.GetComponent<BoxCollider2D>().GetContacts(filter, contacts);
            bool shouldGo = true;
            for(int i = 0; i < count; i++)
            {
                Collider2D col = contacts[i];
                if(col.gameObject.GetComponent<Collider2D>() != null && !col.gameObject.GetComponent<Collider2D>().isTrigger)
                {
                    shouldGo = false;
                    break;
                }
            }
            Destroy(checker);
            if (!shouldGo)
            {
                yield break;
            }

            particlesScript.CreateDust(ropeTilePos, 1, "Roof");
            
            //move to tile
            PlayerTransform.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeAll;
            float speed = 10f;
            Vector3 direction = (ropeTilePos - PlayerTransform.position).normalized;
            isRoping = true;
            GameObject ropePrefab;
            Sprite spr;
            DataSender ds = DataSender.instance;
            switch (identifier)
            {
                case "rope":
                    ropePrefab = Resources.Load<GameObject>("PrisonPrefabs/Objects/Rope");
                    spr = ds.UIImages[163];
                    break;
                case "sheet":
                    ropePrefab = Resources.Load<GameObject>("PrisonPrefabs/Objects/SheetRope");
                    spr = ds.UIImages[162];
                    break;
                case "grapple":
                    ropePrefab = Resources.Load<GameObject>("PrisonPrefabs/Objects/Grapple");
                    spr = ds.UIImages[163];
                    break;
                default:
                    ropePrefab = Resources.Load<GameObject>("PrisonPrefabs/Objects/Grapple");
                    spr = ds.UIImages[163];
                    break;
            }
            GameObject ropeObject = Instantiate(ropePrefab, PlayerTransform.position, Quaternion.identity, tiles.Find("RoofObjects"));
            Vector2 ropeSize = new Vector2(.1f, .5f);
            ropeObject.GetComponent<SpriteRenderer>().size = ropeSize;
            ropeObject.GetComponent<SpriteRenderer>().sprite = spr;
            Quaternion ropeRotation = Quaternion.LookRotation(Vector3.forward, direction);
            ropeRotation *= Quaternion.Euler(0, 0, 90);
            ropeObject.transform.rotation = ropeRotation;
            PSoundController.PlaySound("throw");
            while (Vector3.Distance(PlayerTransform.position, ropeTilePos) > 0.1f)
            {
                PlayerTransform.position += speed * Time.deltaTime * direction;

                ropeSize.x = Vector3.Distance(PlayerTransform.position, ropeTilePos);
                ropeObject.GetComponent<SpriteRenderer>().size = ropeSize;
                Vector3 midpoint = (PlayerTransform.position + ropeTilePos) / 2;
                ropeObject.transform.position = midpoint;

                yield return null;
            }
            Destroy(ropeObject);
            PlayerTransform.position = ropeTilePos;
            playerColData.playerData.energy += 5;
            isRoping = false;
            RemoveItemDurability(usedItemData.currentDurability, usedItemData.durability);
            PlayerTransform.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeRotation;
            yield break;
        }
        else if(ropeTile == null && (roofLedgeType == "vertLedge" || roofLedgeType == "horiLedge"))//check if roping off the roof via top wall (grapple only)
        {
            //check if there is an obstacle in the way
            Vector3 obstacleOffset = new Vector3(0, -1.6f, 0);
            GameObject checker = new GameObject("Checker");
            checker.AddComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeAll;
            checker.AddComponent<BoxCollider2D>().isTrigger = true;
            checker.GetComponent<BoxCollider2D>().size = new Vector2(1.5f, 1.5f);
            checker.transform.position = ropeTilePos + obstacleOffset;
            checker.layer = LayerMask.NameToLayer("Ground");
            ContactFilter2D filter = new ContactFilter2D
            {
                useLayerMask = false,
                useTriggers = true,
            };
            List<Collider2D> contacts = new List<Collider2D>();
            yield return new WaitForFixedUpdate();
            int count = checker.GetComponent<BoxCollider2D>().GetContacts(filter, contacts);
            bool shouldGo = true;
            for (int i = 0; i < count; i++)
            {
                Collider2D col = contacts[i];
                if (col.gameObject.GetComponent<Collider2D>() != null && !col.gameObject.GetComponent<Collider2D>().isTrigger)
                {
                    shouldGo = false;
                    break;
                }
            }
            Destroy(checker);
            if (!shouldGo)
            {
                yield break;
            }

            particlesScript.CreateDust(ropeTilePos, 1, "Roof");

            //move to tile
            PlayerTransform.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeAll;
            float speed = 10f;
            Vector3 direction = (ropeTilePos - PlayerTransform.position).normalized;
            isRoping = true;
            GameObject ropePrefab;
            ropePrefab = Resources.Load<GameObject>("PrisonPrefabs/Objects/Grapple");
            GameObject ropeObject = Instantiate(ropePrefab, PlayerTransform.position, Quaternion.identity, tiles.Find("RoofObjects"));
            Vector2 ropeSize = new Vector2(.1f, .5f);
            ropeObject.GetComponent<SpriteRenderer>().size = ropeSize;
            ropeObject.GetComponent<SpriteRenderer>().sprite = DataSender.instance.UIImages[163];
            Quaternion ropeRotation = Quaternion.LookRotation(Vector3.forward, direction);
            ropeRotation *= Quaternion.Euler(0, 0, 90);
            ropeObject.transform.rotation = ropeRotation;
            PSoundController.PlaySound("throw");
            while (Vector3.Distance(PlayerTransform.position, ropeTilePos) > 0.1f)
            {
                PlayerTransform.position += speed * Time.deltaTime * direction;

                ropeSize.x = Vector3.Distance(PlayerTransform.position, ropeTilePos);
                ropeObject.GetComponent<SpriteRenderer>().size = ropeSize;
                Vector3 midpoint = (PlayerTransform.position + ropeTilePos) / 2;
                ropeObject.transform.position = midpoint;

                yield return null;
            }
            Destroy(ropeObject);
            PlayerTransform.position = ropeTilePos;
            playerColData.playerData.energy += 5;
            isRoping = false;
            RemoveItemDurability(usedItemData.currentDurability, usedItemData.durability);
            PlayerTransform.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeRotation;
            yield break;
        }
        //see if possible based on height
        GameObject lastTouchedRoofFloor = PlayerTransform.GetComponent<PlayerFloorCollision>().lastTouchedRoofFloor;
        Tile lastTouchedTile = TileTools.GetTileObj(lastTouchedRoofFloor, currentMap);
        string lastTouchedRoofFloorType = lastTouchedTile.GetRoofFloorHeight();
        Tile ropeTileObj = TileTools.GetTileObj(ropeTile, currentMap);
        string ropeTileType = ropeTileObj.GetRoofFloorHeight();

        currentHeight = 2; //default height (if floor isnt an actual roof floor)        
        if(lastTouchedRoofFloorType == "highFloor")
        {
            currentHeight = 3;
        }
        else if(lastTouchedRoofFloorType == "medFloor")
        {
            currentHeight = 2;
        }
        else if(lastTouchedRoofFloorType == "lowFloor")
        {
            currentHeight = 1;
        }

        if (ropeTileType == "highFloor")
        {
            ropeTileHeight = 3;
        }
        else if (ropeTileType == "medFloor")
        {
            ropeTileHeight = 2;
        }
        else if (ropeTileType == "lowFloor")
        {
            ropeTileHeight = 1;
        }

        if(currentHeight >= ropeTileHeight && (identifier == "rope" || identifier == "sheet"))
        {
            particlesScript.CreateDust(ropeTilePos, 1, "Roof");
            //move to tile
            PlayerTransform.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeAll;
            float speed = 10f;
            Vector3 direction = (ropeTile.transform.position - PlayerTransform.position).normalized;
            isRoping = true;
            GameObject ropePrefab;
            Sprite spr;
            DataSender ds = DataSender.instance;
            switch (identifier)
            {
                case "rope":
                    ropePrefab = Resources.Load<GameObject>("PrisonPrefabs/Objects/Rope");
                    spr = ds.UIImages[163];
                    break;
                case "sheet":
                    ropePrefab = Resources.Load<GameObject>("PrisonPrefabs/Objects/SheetRope");
                    spr = ds.UIImages[162];
                    break;
                default:
                    ropePrefab = Resources.Load<GameObject>("PrisonPrefabs/Objects/Rope");
                    spr = ds.UIImages[163];
                    break;
            }
            GameObject ropeObject = Instantiate(ropePrefab, PlayerTransform.position, Quaternion.identity, tiles.Find("RoofObjects"));
            Vector2 ropeSize = new Vector2(.1f, .5f);
            ropeObject.GetComponent<SpriteRenderer>().size = ropeSize;
            ropeObject.GetComponent<SpriteRenderer>().sprite = spr;
            Quaternion ropeRotation = Quaternion.LookRotation(Vector3.forward, direction);
            ropeRotation *= Quaternion.Euler(0, 0, 90);
            ropeObject.transform.rotation = ropeRotation;
            PSoundController.PlaySound("throw");
            while (Vector3.Distance(PlayerTransform.position, ropeTile.transform.position) > 0.1f)
            {
                PlayerTransform.position += speed * Time.deltaTime * direction;

                ropeSize.x = Vector3.Distance(PlayerTransform.position, ropeTile.transform.position);
                ropeObject.GetComponent<SpriteRenderer>().size = ropeSize;
                Vector3 midpoint = (PlayerTransform.position + ropeTile.transform.position) / 2;
                ropeObject.transform.position = midpoint;

                yield return null;
            }
            Destroy(ropeObject);
            PlayerTransform.position = ropeTile.transform.position;
            playerColData.playerData.energy += 5;
            isRoping = false;
            RemoveItemDurability(usedItemData.currentDurability, usedItemData.durability);
            PlayerTransform.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeRotation;
        }
        else if (currentHeight <= ropeTileHeight && identifier == "grapple")
        {
            particlesScript.CreateDust(ropeTilePos, 1, "Roof");
            //move to tile
            PlayerTransform.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeAll;
            float speed = 10f;
            Vector3 direction = (ropeTile.transform.position - PlayerTransform.position).normalized;
            isRoping = true;
            GameObject ropePrefab;
            ropePrefab = Resources.Load<GameObject>("PrisonPrefabs/Objects/Rope");
            GameObject ropeObject = Instantiate(ropePrefab, PlayerTransform.position, Quaternion.identity, tiles.Find("RoofObjects"));
            Vector2 ropeSize = new Vector2(.1f, .5f);
            ropeObject.GetComponent<SpriteRenderer>().size = ropeSize;
            ropeObject.GetComponent<SpriteRenderer>().sprite = DataSender.instance.UIImages[163];
            Quaternion ropeRotation = Quaternion.LookRotation(Vector3.forward, direction);
            ropeRotation *= Quaternion.Euler(0, 0, 90);
            ropeObject.transform.rotation = ropeRotation;
            PSoundController.PlaySound("throw");
            while (Vector3.Distance(PlayerTransform.position, ropeTile.transform.position) > 0.1f)
            {
                PlayerTransform.position += speed * Time.deltaTime * direction;

                ropeSize.x = Vector3.Distance(PlayerTransform.position, ropeTile.transform.position);
                ropeObject.GetComponent<SpriteRenderer>().size = ropeSize;
                Vector3 midpoint = (PlayerTransform.position + ropeTile.transform.position) / 2;
                ropeObject.transform.position = midpoint;

                yield return null;
            }
            Destroy(ropeObject);
            PlayerTransform.position = ropeTile.transform.position;
            playerColData.playerData.energy += 5;
            isRoping = false;
            RemoveItemDurability(usedItemData.currentDurability, usedItemData.durability);
            PlayerTransform.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeRotation;
        }
        else
        {
            yield break;
        }
    }                                                           // vvv this touchedTile var is only for the bad object stuff
    public IEnumerator DigDown(TileData touchedTileData, GameObject touchedTile)
    {
        dirtObject = null;
        bool shouldMakeBO = true;
        foreach(Transform bo in badObjects)
        {
            if(bo.GetComponent<BadObjectData>().attachedObject == touchedTile && bo.name == "openHole")
            {
                shouldMakeBO = false;
                break;
            }
        }
        if (shouldMakeBO)
        {
            BadObjectData data = new BadObjectData
            {
                solitary = true,
                attachedObject = touchedTile
            };
            mbo.CreateBadObject(data, "openHole");
        }

        foreach (Transform tile in tiles.Find("UndergroundObjects"))
        {
            if (tile.position == touchedTileObject.transform.position && tile.name.StartsWith("HalfHoleUp"))
            {
                Destroy(tile.gameObject); break;
            }
        }
        foreach (Transform tile in tiles.Find("GroundObjects"))
        {
            if (tile.position == touchedTileObject.transform.position && tile.name.StartsWith("HalfHoleDown"))
            {
                Destroy(tile.gameObject); break;
            }
        }

        GameObject dirtPrefab = Resources.Load<GameObject>("PrisonPrefabs/Underground/Dirt");
        GameObject emptyDirtPrefab = Resources.Load<GameObject>("PrisonPrefabs/Underground/DirtEmpty");
        GameObject halfHoleUpPrefab = Resources.Load<GameObject>("PrisonPrefabs/Objects/HalfHoleUp");
        GameObject halfHoleDownPrefab = Resources.Load<GameObject>("PrisonPrefabs/Objects/HalfHoleDown");

        Vector3 northOffset = new Vector3(0, 1.6f);
        Vector3 southOffset = new Vector3(0, -1.6f);
        Vector3 eastOffset = new Vector3(1.6f, 0);
        Vector3 westOffset = new Vector3(-1.6f, 0);

        foreach(Transform tile in tiles.Find("Underground"))
        {
            if(tile.position == touchedTileObject.transform.position && tile.CompareTag("Digable"))
            {
                shouldMakeDirt = false;
                break;
            }
        }
        if (shouldMakeDirt)//shouldMakeDirt is also toggled based on the dug tile's current durability earlier in the script
        {
            GameObject emptyDirtObj = Instantiate(emptyDirtPrefab, touchedTileObject.transform.position, Quaternion.identity, tiles.Find("UndergroundObjects"));
            emptyDirtObj.GetComponent<TileCollectionData>().tileData = new TileData();
            emptyDirtObj.GetComponent<TileCollectionData>().tileData.currentDurability = 100;
            emptyDirtObj.GetComponent<TileCollectionData>().tileData.holeStability = -1;
            emptyDirtObj.GetComponent<SpriteRenderer>().sprite = emptyDirtSprite;
        }
        GameObject halfHoleDownObject = Instantiate(halfHoleDownPrefab, touchedTileObject.transform.position, Quaternion.identity, tiles.Find("GroundObjects"));
        GameObject halfHoleUpObject = Instantiate(halfHoleUpPrefab, touchedTileObject.transform.position, Quaternion.identity, tiles.Find("UndergroundObjects"));

        yield return new WaitForEndOfFrame();

        foreach(Transform tile in tiles.Find("UndergroundObjects"))
        {
            if(tile.position == touchedTileObject.transform.position && tile.name == "DirtEmpty(Clone)")
            {
                tile.GetComponent<TileCollectionData>().tileData.currentDurability = touchedTileData.currentDurability;
                dirtObject = tile.gameObject;
                break;
            }
        }
        if(dirtObject == null)
        {
            foreach(Transform tile in tiles.Find("Underground"))
            {
                if(tile.position == touchedTileObject.transform.position && tile.CompareTag("Digable"))
                {
                    tile.GetComponent<TileCollectionData>().tileData.currentDurability = touchedTileData.currentDurability;
                    dirtObject = tile.gameObject;
                    break;
                }
            }
        }

        if (touchedTileData.currentDurability <= 24 && touchedTileData.currentDurability > 0)
        {
            halfHoleDownObject.GetComponent<SpriteRenderer>().sprite = hole99;
            halfHoleUpObject.GetComponent<Light2D>().lightCookieSprite = holeUp99;
        }
        else if (touchedTileData.currentDurability >= 25 && touchedTileData.currentDurability < 49)
        {
            halfHoleDownObject.GetComponent<SpriteRenderer>().sprite = hole74;
            halfHoleUpObject.GetComponent<Light2D>().lightCookieSprite = holeUp74;
        }
        else if (touchedTileData.currentDurability >= 50 && touchedTileData.currentDurability < 74)
        {
            halfHoleDownObject.GetComponent<SpriteRenderer>().sprite = hole49;
            halfHoleUpObject.GetComponent<Light2D>().lightCookieSprite = holeUp49;
        }
        else if (touchedTileData.currentDurability >= 75 && touchedTileData.currentDurability < 99)
        {
            halfHoleDownObject.GetComponent<SpriteRenderer>().sprite = hole24;
            halfHoleUpObject.GetComponent<Light2D>().lightCookieSprite = holeUp24;
        }
        else if (touchedTileData.currentDurability <= 0)
        {
            Destroy(halfHoleDownObject);
            Destroy(halfHoleUpObject);
        }

        if(halfHoleUpObject != null)
        {
            halfHoleUpObject.GetComponent<Light2D>().intensity = 15;
        }

        bool northEmpty = false;
        bool southEmpty = false;
        bool eastEmpty = false;
        bool westEmpty = false;


        if (dirtObject.GetComponent<TileCollectionData>().tileData.currentDurability <= 0)
        {
            BreakTile();
        }

        foreach (Transform tile in tiles.Find("Underground"))
        {
            if (touchedTileObject.transform.position + northOffset == tile.position)
            {
                northEmpty = true;
            }
            if (touchedTileObject.transform.position + southOffset == tile.position)
            {
                southEmpty = true;
            }
            if (touchedTileObject.transform.position + eastOffset == tile.position)
            {
                eastEmpty = true;
            }
            if (touchedTileObject.transform.position + westOffset == tile.position)
            {
                westEmpty = true;
            }
        }
        foreach (Transform tile in tiles.Find("UndergroundObjects"))
        {
            if(touchedTileObject.transform.position + northOffset == tile.position && (tile.name.StartsWith("DirtEmpty") || tile.name == "Dirt(Clone)"))
            {
                northEmpty = true;
            }
            if (touchedTileObject.transform.position + southOffset == tile.position && (tile.name.StartsWith("DirtEmpty") || tile.name == "Dirt(Clone)"))
            {
                southEmpty = true;
            }
            if (touchedTileObject.transform.position + eastOffset == tile.position && (tile.name.StartsWith("DirtEmpty") || tile.name == "Dirt(Clone)"))
            {
                eastEmpty = true;
            }
            if (touchedTileObject.transform.position + westOffset == tile.position && (tile.name.StartsWith("DirtEmpty") || tile.name == "Dirt(Clone)"))
            {
                westEmpty = true;
            }

            if(tile.position == touchedTileObject.transform.position && tile.name == "Dirt(Clone)")
            {
                Destroy(tile.gameObject);
            }
        }
        if (!northEmpty)
        {
            GameObject dirtObj = Instantiate(dirtPrefab, touchedTileObject.transform.position + northOffset, Quaternion.identity, tiles.Find("UndergroundObjects"));
            dirtObj.GetComponent<TileCollectionData>().tileData = new TileData();
            dirtObj.GetComponent<TileCollectionData>().tileData.currentDurability = 100;
            dirtObj.GetComponent<TileCollectionData>().tileData.holeStability = -1;
        }
        if (!southEmpty)
        {
            GameObject dirtObj = Instantiate(dirtPrefab, touchedTileObject.transform.position + southOffset, Quaternion.identity, tiles.Find("UndergroundObjects"));
            dirtObj.GetComponent<TileCollectionData>().tileData = new TileData();
            dirtObj.GetComponent<TileCollectionData>().tileData.currentDurability = 100;
            dirtObj.GetComponent<TileCollectionData>().tileData.holeStability = -1;
        }
        if (!eastEmpty)
        {
            GameObject dirtObj = Instantiate(dirtPrefab, touchedTileObject.transform.position + eastOffset, Quaternion.identity, tiles.Find("UndergroundObjects"));
            dirtObj.GetComponent<TileCollectionData>().tileData = new TileData();
            dirtObj.GetComponent<TileCollectionData>().tileData.currentDurability = 100;
            dirtObj.GetComponent<TileCollectionData>().tileData.holeStability = -1;
        }
        if (!westEmpty)
        {
            GameObject dirtObj = Instantiate(dirtPrefab, touchedTileObject.transform.position + westOffset, Quaternion.identity, tiles.Find("UndergroundObjects"));
            dirtObj.GetComponent<TileCollectionData>().tileData = new TileData();
            dirtObj.GetComponent<TileCollectionData>().tileData.currentDurability = 100;
            dirtObj.GetComponent<TileCollectionData>().tileData.holeStability = -1;
        }
    }
    public IEnumerator DigUp(TileData touchedTileData)
    {

        foreach (Transform tile in tiles.Find("UndergroundObjects"))
        {
            if (tile.position == touchedTileObject.transform.position && tile.name.StartsWith("HalfHoleUp"))
            {
                Destroy(tile.gameObject); break;
            }
        }
        foreach (Transform tile in tiles.Find("GroundObjects"))
        {
            if (tile.position == touchedTileObject.transform.position && tile.name.StartsWith("HalfHoleDown"))
            {
                Destroy(tile.gameObject); break;
            }
        }

        GameObject halfHoleUpPrefab = Resources.Load<GameObject>("PrisonPrefabs/Objects/HalfHoleUp");
        GameObject halfHoleDownPrefab = Resources.Load<GameObject>("PrisonPrefabs/Objects/HalfHoleDown");

        GameObject halfHoleDownObject = Instantiate(halfHoleDownPrefab, touchedTileObject.transform.position, Quaternion.identity, tiles.Find("GroundObjects"));
        GameObject halfHoleUpObject = Instantiate(halfHoleUpPrefab, touchedTileObject.transform.position, Quaternion.identity, tiles.Find("UndergroundObjects"));

        yield return new WaitForEndOfFrame();

        foreach(GameObject tile in GameObject.FindGameObjectsWithTag("Digable"))
        {
            if(tile.transform.position == touchedTileObject.transform.position && tile.layer == LayerMask.NameToLayer("Ground"))
            {
                tile.GetComponent<TileCollectionData>().tileData.currentDurability = touchedTileData.currentDurability;
                floorObject = tile;
                break;
            }
        }

        bool shouldMakeBO = true;
        foreach (Transform bo in badObjects)
        {
            if (bo.GetComponent<BadObjectData>().attachedObject == floorObject && bo.name == "openHole")
            {
                shouldMakeBO = false;
                break;
            }
        }
        if (shouldMakeBO)
        {
            BadObjectData data = new BadObjectData
            {
                solitary = true,
                attachedObject = floorObject
            };
            mbo.CreateBadObject(data, "openHole");
        }

        if (touchedTileData.currentDurability <= 24 && touchedTileData.currentDurability > 0)
        {
            halfHoleDownObject.GetComponent<SpriteRenderer>().sprite = hole99;
            halfHoleUpObject.GetComponent<Light2D>().lightCookieSprite = holeUp99;
        }
        else if (touchedTileData.currentDurability >= 25 && touchedTileData.currentDurability < 49)
        {
            halfHoleDownObject.GetComponent<SpriteRenderer>().sprite = hole74;
            halfHoleUpObject.GetComponent<Light2D>().lightCookieSprite = holeUp74;
        }
        else if (touchedTileData.currentDurability >= 50 && touchedTileData.currentDurability < 74)
        {
            halfHoleDownObject.GetComponent<SpriteRenderer>().sprite = hole49;
            halfHoleUpObject.GetComponent<Light2D>().lightCookieSprite = holeUp49;
        }
        else if (touchedTileData.currentDurability >= 75 && touchedTileData.currentDurability < 99)
        {
            halfHoleDownObject.GetComponent<SpriteRenderer>().sprite = hole24;
            halfHoleUpObject.GetComponent<Light2D>().lightCookieSprite = holeUp24;
        }
        else if (touchedTileData.currentDurability <= 0)
        {
            Destroy(halfHoleDownObject);
            Destroy(halfHoleUpObject);
        }

        if (floorObject.GetComponent<TileCollectionData>().tileData.currentDurability <= 0)
        {
            BreakTile();
        }
    }
    public IEnumerator Dig(TileData touchedTileData)
    {        
        if (touchedTileData.currentDurability <= 0)
        {
            GameObject dirtPrefab = Resources.Load<GameObject>("PrisonPrefabs/Underground/Dirt");
            GameObject emptyDirtPrefab = Resources.Load<GameObject>("PrisonPrefabs/Underground/DirtEmpty");

            Vector3 northOffset = new Vector3(0, 1.6f);
            Vector3 southOffset = new Vector3(0, -1.6f);
            Vector3 eastOffset = new Vector3(1.6f, 0);
            Vector3 westOffset = new Vector3(-1.6f, 0);

            GameObject emptyDirtObj = Instantiate(emptyDirtPrefab, touchedTileObject.transform.position, Quaternion.identity, tiles.Find("UndergroundObjects"));
            emptyDirtObj.GetComponent<TileCollectionData>().tileData = new TileData();
            emptyDirtObj.GetComponent<TileCollectionData>().tileData.currentDurability = 100;
            emptyDirtObj.GetComponent<TileCollectionData>().tileData.holeStability = -1;
            emptyDirtObj.GetComponent<SpriteRenderer>().sprite = emptyDirtSprite;

            bool northEmpty = false;
            bool southEmpty = false;
            bool eastEmpty = false;
            bool westEmpty = false;

            foreach (Transform tile in tiles.Find("Underground"))
            {
                if (touchedTileObject.transform.position + northOffset == tile.position)
                {
                    northEmpty = true;
                }
                if (touchedTileObject.transform.position + southOffset == tile.position)
                {
                    southEmpty = true;
                }
                if (touchedTileObject.transform.position + eastOffset == tile.position)
                {
                    eastEmpty = true;
                }
                if (touchedTileObject.transform.position + westOffset == tile.position)
                {
                    westEmpty = true;
                }
            }

            foreach (Transform tile in tiles.Find("UndergroundObjects"))
            {
                if (touchedTileObject.transform.position + northOffset == tile.position && tile.name.StartsWith("DirtEmpty"))
                {
                    northEmpty = true;
                }
                if (touchedTileObject.transform.position + southOffset == tile.position && tile.name.StartsWith("DirtEmpty"))
                {
                    southEmpty = true;
                }
                if (touchedTileObject.transform.position + eastOffset == tile.position && tile.name.StartsWith("DirtEmpty"))
                {
                    eastEmpty = true;
                }
                if (touchedTileObject.transform.position + westOffset == tile.position && tile.name.StartsWith("DirtEmpty"))
                {
                    westEmpty = true;
                }

                if (tile.position == touchedTileObject.transform.position && tile.name == "Dirt(Clone)")
                {
                    Destroy(tile.gameObject);
                    AddBrokenTileItem();
                }
            }
            if (!northEmpty)
            {
                GameObject dirtObj = Instantiate(dirtPrefab, touchedTileObject.transform.position + northOffset, Quaternion.identity, tiles.Find("UndergroundObjects"));
                dirtObj.GetComponent<TileCollectionData>().tileData = new TileData();
                dirtObj.GetComponent<TileCollectionData>().tileData.currentDurability = 100;
                dirtObj.GetComponent<TileCollectionData>().tileData.holeStability = -1;
            }
            if (!southEmpty)
            {
                GameObject dirtObj = Instantiate(dirtPrefab, touchedTileObject.transform.position + southOffset, Quaternion.identity, tiles.Find("UndergroundObjects"));
                dirtObj.GetComponent<TileCollectionData>().tileData = new TileData();
                dirtObj.GetComponent<TileCollectionData>().tileData.currentDurability = 100;
                dirtObj.GetComponent<TileCollectionData>().tileData.holeStability = -1;
            }
            if (!eastEmpty)
            {
                GameObject dirtObj = Instantiate(dirtPrefab, touchedTileObject.transform.position + eastOffset, Quaternion.identity, tiles.Find("UndergroundObjects"));
                dirtObj.GetComponent<TileCollectionData>().tileData = new TileData();
                dirtObj.GetComponent<TileCollectionData>().tileData.currentDurability = 100;
                dirtObj.GetComponent<TileCollectionData>().tileData.holeStability = -1;
            }
            if (!westEmpty)
            {
                GameObject dirtObj = Instantiate(dirtPrefab, touchedTileObject.transform.position + westOffset, Quaternion.identity, tiles.Find("UndergroundObjects"));
                dirtObj.GetComponent<TileCollectionData>().tileData = new TileData();
                dirtObj.GetComponent<TileCollectionData>().tileData.currentDurability = 100;
                dirtObj.GetComponent<TileCollectionData>().tileData.holeStability = -1;
            }

            foreach (Transform tile in tiles.Find("UndergroundObjects"))
            {
                if (tile.name.StartsWith("Dirt(Clone)"))
                {
                    tile.GetComponent<Collider2D>().enabled = true;
                }
                else if (tile.name == "Rock(Clone)" || tile.name == "Mine(Clone)" || tile.name == "Brace(Clone)" || tile.name.StartsWith("DirtEmpty"))
                {
                    tile.GetComponent<SpriteRenderer>().sortingLayerName = "UndergroundVisible";
                }
            }

            //checks if should spawn a rock (40% chance)
            bool shouldRock = false;
            int rand = UnityEngine.Random.Range(1, 10);
            for (int i = 1; i <= 4; i++)
            {
                if(i == rand)
                {
                    shouldRock = true;
                    break;
                }
                else
                {
                    shouldRock = false;
                }
            }

            if (currentMap.tutorial)
            {
                shouldRock = false;
            }

            if (shouldRock)
            {
                GameObject rockPrefab = Resources.Load<GameObject>("PrisonPrefabs/Objects/Rock");
                GameObject rockObject = Instantiate(rockPrefab, touchedTileObject.transform.position, Quaternion.identity, tiles.Find("UndergroundObjects"));
                rockObject.transform.position = touchedTileObject.transform.position + new Vector3(0, 0, -1);
                rockObject.GetComponent<TileCollectionData>().tileData = new TileData();
                rockObject.GetComponent<TileCollectionData>().tileData.holeStability = -1;
                rockObject.GetComponent<SpriteRenderer>().sprite = rockSprite;
                rockObject.GetComponent<BoxCollider2D>().size = new Vector2(1.6f, 1.6f);
                //set percentage
                int aRand = UnityEngine.Random.Range(1, 3);
                if(aRand == 1)
                {
                    yield return new WaitForEndOfFrame();
                    rockObject.GetComponent<TileCollectionData>().tileData.currentDurability = 30;
                }
                else if(aRand == 2)
                {
                    rockObject.GetComponent<TileCollectionData>().tileData.currentDurability = 40;
                    yield return new WaitForEndOfFrame();
                }
                else if(aRand == 3)
                {
                    rockObject.GetComponent<TileCollectionData>().tileData.currentDurability = 50;
                    yield return new WaitForEndOfFrame();
                }
            }
        }
    }
    public void CheckStability(GameObject touchedTileObject)
    {
        Vector3 northOffset = new Vector3(0, 1.6f);
        Vector3 southOffset = new Vector3(0, -1.6f);
        Vector3 eastOffset = new Vector3(1.6f, 0);
        Vector3 westOffset = new Vector3(-1.6f, 0);

        foreach (Transform tile in tiles.Find("UndergroundObjects"))//checks for braces and holes
        {
            if(tile.name == "DirtEmpty(Clone)")
            {
                foreach(Transform obj in tiles.Find("UndergroundObjects"))
                {
                    if(obj.name == "100%HoleUp(Clone)" || obj.name == "HalfHoleUp(Clone)" || obj.name == "Brace(Clone)")
                    {
                        if(obj.position == tile.position)
                        {
                            tile.GetComponent<TileCollectionData>().tileData.holeStability = 3;
                            break;
                        }
                    }
                }
            }
        }
        //check for surrounding empty dirt tiles and set stability value accordingly
        foreach(Transform tile1 in tiles.Find("UndergroundObjects"))
        {
            if(tile1.name != "DirtEmpty(Clone)")
            {
                continue;
            }
            int tile1Stability = tile1.GetComponent<TileCollectionData>().tileData.holeStability;

            if (tile1Stability == 3)
            {
                foreach(Transform tile2 in tiles.Find("UndergroundObjects"))
                {
                    if((tile1.position + northOffset == tile2.position ||
                        tile1.position + southOffset == tile2.position ||
                        tile1.position + eastOffset == tile2.position ||
                        tile1.position + westOffset == tile2.position) &&
                        tile2.name == "DirtEmpty(Clone)" && 
                        tile2.GetComponent<TileCollectionData>().tileData.holeStability != 3)
                    {
                        
                        tile2.GetComponent<TileCollectionData>().tileData.holeStability = 2;
                    }
                }
            }
            else if(tile1Stability == 2)
            {
                foreach (Transform tile2 in tiles.Find("UndergroundObjects"))
                {
                    if ((tile1.position + northOffset == tile2.position ||
                        tile1.position + southOffset == tile2.position ||
                        tile1.position + eastOffset == tile2.position ||
                        tile1.position + westOffset == tile2.position) &&
                        tile2.name == "DirtEmpty(Clone)" && 
                        tile2.GetComponent<TileCollectionData>().tileData.holeStability != 3)
                    {
                        tile2.GetComponent<TileCollectionData>().tileData.holeStability = 1;
                    }
                }
            }
        }

        //look around the dirt to see if stable
        foreach (Transform tile in tiles.Find("UndergroundObjects"))
        {
            if ((touchedTileObject.transform.position == tile.position + eastOffset ||
                touchedTileObject.transform.position == tile.position + westOffset ||
                touchedTileObject.transform.position == tile.position + northOffset ||
                touchedTileObject.transform.position == tile.position + southOffset) &&
                tile.gameObject.name == "DirtEmpty(Clone)" &&
                tile.GetComponent<TileCollectionData>().tileData.holeStability > 1)
            {
                holeIsStable = true;
                break;
            }
            else
            {
                holeIsStable = false;
            }
        }
        if (!holeIsStable)
        {
            foreach(Transform tile in tiles.Find("Underground"))
            {
                if ((touchedTileObject.transform.position == tile.position + eastOffset ||
                    touchedTileObject.transform.position == tile.position + westOffset ||
                    touchedTileObject.transform.position == tile.position + northOffset ||
                    touchedTileObject.transform.position == tile.position + southOffset) &&
                    tile.CompareTag("Digable"))
                {
                    holeIsStable = true;
                    break;
                }
            }
        }
    }
    public void Deselect()
    {
        selectedChippingItem = false;
        selectedCuttingItem = false;
        selectedDiggingItem = false;
        selectedVentBreakingItem = false;
        selectedCleaningItem = false;
        selectedGardeningItem = false;
    }
    public void RemoveItemDurability(int currentDurability, int durability)
    {
        if(usedItemData.durability == -1)
        {
            return;
        }
        usedItemData.currentDurability = currentDurability - durability;
        if(usedItemData.currentDurability <= 0)
        {
            BreakItem();
        }
    }
    public void RemoveTileDurability(GameObject touchedTile, int currentDurability, int itemStrength)
    {
        player.GetComponent<PlayerCollectionData>().playerData.energy += 5;
        if (!solitaryScript.damagedTiles.Contains(touchedTile))
        {
            solitaryScript.damagedTiles.Add(touchedTile);
        }

        TileData touchedTileData = touchedTile.GetComponent<TileCollectionData>().tileData;
        touchedTileData.currentDurability = currentDurability - itemStrength;
        if(whatAction == "digging down")
        {
            StartCoroutine(DigDown(touchedTileData, touchedTile));
        }
        else if(whatAction == "digging up")
        {
            StartCoroutine(DigUp(touchedTileData));
        }
        else if(whatAction == "digging")
        {
            StartCoroutine(Dig(touchedTileData));
        }

        if (touchedTileData.currentDurability <= 0 && whatAction != "digging down" && whatAction != "digging up" && whatAction != "digging")
        {
            BreakTile();
        }
    }
    public IEnumerator DrawActionBar(bool isTool, bool normal)
    {
        cancelBar = false;
        barIsMoving = true;
        oldPlayerTransform.position = PlayerTransform.position;
        usedItemData = selectedItemData;
        usedSlotNumber = slotNumber;
        InventoryCanvas.transform.Find("ActionBar").GetComponent<Image>().enabled = true;
        player.GetComponent<PlayerAnimation>().shouldRestartCycle = true;

        if (isTool)
        {
            StartCoroutine(ParticleLoop());
        }

        yield return new WaitForSeconds(.045f);
        if (cancelBar) { yield break; }
        if (normal)
        {
            GameObject bar = actionBarPanel.transform.Find("BarLine").gameObject;
            RectTransform rect = bar.GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(55, 47.5f);
            rect.sizeDelta = new Vector2(0f, 25f);
            for(int i = 0; i < 49; i++)
            {
                if (cancelBar) { yield break; }
                if (pc.isPaused)
                {
                    yield return null;
                    i--;
                    continue;
                }
                rect.sizeDelta = new Vector2(rect.sizeDelta.x + 5, 25);
                rect.anchoredPosition = new Vector2(rect.anchoredPosition.x + 2.5f, rect.anchoredPosition.y);
                yield return new WaitForSeconds(.045f);
            }
            DestroyActionBar();
        }
        if (isTool)
        {            
            RemoveItemDurability(usedItemData.currentDurability, usedItemData.durability);
            switch (whatAction)
            {
                case "chipping": RemoveTileDurability(touchedTileObject, touchedTileObject.GetComponent<TileCollectionData>().tileData.currentDurability, usedItemData.chippingPower); break;
                case "cutting fence": RemoveTileDurability(touchedTileObject, touchedTileObject.GetComponent<TileCollectionData>().tileData.currentDurability, usedItemData.cuttingPower); break;
                case "cutting electric fence": RemoveTileDurability(touchedTileObject, touchedTileObject.GetComponent<TileCollectionData>().tileData.currentDurability, usedItemData.cuttingPower); break;
                case "cutting bars": RemoveTileDurability(touchedTileObject, touchedTileObject.GetComponent<TileCollectionData>().tileData.currentDurability, usedItemData.cuttingPower / 2); break;
                case "unscrewing vent": RemoveTileDurability(touchedTileObject, touchedTileObject.GetComponent<TileCollectionData>().tileData.currentDurability, usedItemData.ventBreakingPower); break;
                case "cutting vent": RemoveTileDurability(touchedTileObject, touchedTileObject.GetComponent<TileCollectionData>().tileData.currentDurability, usedItemData.cuttingPower); break;
                case "unscrewing slats": RemoveTileDurability(touchedTileObject, touchedTileObject.GetComponent<TileCollectionData>().tileData.currentDurability, usedItemData.ventBreakingPower); break;
                case "cutting slats": RemoveTileDurability(touchedTileObject, touchedTileObject.GetComponent<TileCollectionData>().tileData.currentDurability, usedItemData.cuttingPower); break;
                case "digging down": RemoveTileDurability(touchedTileObject, touchedTileObject.GetComponent<TileCollectionData>().tileData.currentDurability, usedItemData.diggingPower); break;
                case "digging up": RemoveTileDurability(touchedTileObject, touchedTileObject.GetComponent<TileCollectionData>().tileData.currentDurability, usedItemData.diggingPower); break;
                case "digging": RemoveTileDurability(touchedTileObject, touchedTileObject.GetComponent<TileCollectionData>().tileData.currentDurability, usedItemData.diggingPower); break;
                case "chipping rock": RemoveTileDurability(touchedTileObject, touchedTileObject.GetComponent<TileCollectionData>().tileData.currentDurability, usedItemData.chippingPower); break;
                case "weeding": RemoveWeed(touchedTileObject); break;
                case "cleaning": RemoveWeed(touchedTileObject); break;
                default: break;
            }
        }
    }
    private void RemoveWeed(GameObject obj)
    {
        player.GetComponent<PlayerCollectionData>().playerData.energy += 5;
        switch (obj.name)
        {
            case "Weed":
                weedScript.weedAmount--;
                break;
            case "Spill":
                weedScript.spillAmount--;
                break;
            case "Poop":
                weedScript.poopAmount--;
                break;
        }
        switch (player.GetComponent<PlayerCollectionData>().playerData.job)
        {
            case "Gardening":
                if(obj.name == "Weed")
                {
                    jobsScript.AddToQuota(1, 5);
                }
                break;
            case "Janitor":
                if(obj.name == "Spill")
                {
                    jobsScript.AddToQuota(1, 5);
                }
                break;
            case "Manure Control":
                if(obj.name == "Poop")
                {
                    jobsScript.AddToQuota(1, 5);
                }
                break;
        }
        Destroy(obj);
    }
    private IEnumerator ParticleLoop()
    {
        yield return new WaitForSeconds(.266f);
        switch (whatAction)
        {
            case "chipping":
            case "cutting fence":
            case "cutting electric fence":
            case "cutting bars":
            case "unscrewing vent":
            case "cutting vent":
            case "unscrewing slats":
            case "cutting slats":
            case "chipping rock":
            case "weeding":
            case "cleaning":
                while (barIsMoving)
                {
                    particlesScript.CreateDust(touchedTileObject.transform.position, 1, player.GetComponent<SpriteRenderer>().sortingLayerName);
                    PSoundController.PlaySound("open");
                    float time = 0;
                    while(time < .532f && barIsMoving)
                    {
                        if (pc.isPaused)
                        {
                            yield return null;
                            continue;
                        }
                        time += Time.deltaTime;
                        yield return null;
                    }
                }
                break;
            case "digging down":
            case "digging up":
            case "digging":
                while (barIsMoving)
                {
                    particlesScript.CreateDust(touchedTileObject.transform.position, 1, player.GetComponent<SpriteRenderer>().sortingLayerName);
                    particlesScript.CreateDirtParticles(touchedTileObject.transform.position, player.GetComponent<SpriteRenderer>().sortingLayerName);
                    PSoundController.PlaySound("open");
                    float time = 0;
                    while (time < .532f && barIsMoving)
                    {
                        if (pc.isPaused)
                        {
                            yield return null;
                            continue;
                        }
                        time += Time.deltaTime;
                        yield return null;
                    }
                }
                break;
        }
    }
    public void CreateActionText(string text)
    {
        ActionTextBox.text = text;
    }
    public void DestroyActionBar()
    {
        barIsMoving = false;
        cancelBar = true;
        actionBarPanel.transform.Find("BarLine").GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 25f);
        InventoryCanvas.transform.Find("ActionBar").GetComponent<Image>().enabled = false;
        ActionTextBox.text = "";
        isDigging = false;
        isChipping = false;
        isCutting = false;
        isScrewing = false;
        isCleaning = false;
        isWeeding = false;
    }
    public void BreakItem()
    {
        StartCoroutine(warningScript.CreateWarningMessage("The " + inventoryList[usedSlotNumber].itemData.displayName + " breaks..."));
        inventoryList[usedSlotNumber].itemData = null;
        switch (usedSlotNumber)
        {
            case 0: InventoryCanvas.transform.Find("GUIPanel").Find("Slot1").GetComponent<Image>().sprite = clearSprite; break;
            case 1: InventoryCanvas.transform.Find("GUIPanel").Find("Slot2").GetComponent<Image>().sprite = clearSprite; break;
            case 2: InventoryCanvas.transform.Find("GUIPanel").Find("Slot3").GetComponent<Image>().sprite = clearSprite; break;
            case 3: InventoryCanvas.transform.Find("GUIPanel").Find("Slot4").GetComponent<Image>().sprite = clearSprite; break;
            case 4: InventoryCanvas.transform.Find("GUIPanel").Find("Slot5").GetComponent<Image>().sprite = clearSprite; break;
            case 5: InventoryCanvas.transform.Find("GUIPanel").Find("Slot6").GetComponent<Image>().sprite = clearSprite; break;
        }
    }
    public void BreakTile()
    {
        if(whatAction == "unscrewing vent" || whatAction == "cutting vent")
        {
            Vector3 ventPosition = new Vector3(touchedTileObject.transform.position.x, touchedTileObject.transform.position.y);
            Quaternion ventRotation = Quaternion.identity;
            Destroy(touchedTileObject);
            GameObject emptyVentObj = Instantiate(emptyVentCover, ventPosition, ventRotation, tiles.Find("VentObjects"));
            emptyVentObj.GetComponent<SpriteRenderer>().sprite = emptyVentSprite;
            if(!Physics2D.GetIgnoreLayerCollision(playerLayer, groundLayer))
            {
                Color color = emptyVentObj.GetComponent<SpriteRenderer>().color;
                color.a = .75f;
                emptyVentObj.GetComponent<SpriteRenderer>().color = color;
            }
            BadObjectData data = new BadObjectData
            {
                solitary = true,
                attachedObject = emptyVentObj
            };
            mbo.CreateBadObject(data, "openVent");
        }
        else if(whatAction == "unscrewing slats" || whatAction == "cutting slats")
        {
            Destroy(touchedTileObject);
        }
        else if (whatAction == "digging down" || whatAction == "digging up")
        {
            touchedTileObject.GetComponent<Collider2D>().enabled = false;

            Vector3 holePosition = new Vector3(touchedTileObject.transform.position.x, touchedTileObject.transform.position.y);
            Quaternion holeRotation = Quaternion.identity;
            GameObject holePrefab = Resources.Load<GameObject>("PrisonPrefabs/Objects/100%HoleDown");
            GameObject holeObject = Instantiate(holePrefab, holePosition, holeRotation, tiles.Find("GroundObjects"));
            holeObject.GetComponent<SpriteRenderer>().sprite = hole100;
            GameObject holeUpPrefab = Resources.Load<GameObject>("PrisonPrefabs/Objects/100%HoleUp");
            GameObject obj = Instantiate(holeUpPrefab, holePosition, holeRotation, tiles.Find("UndergroundObjects"));
            obj.GetComponent<Light2D>().lightCookieSprite = holeUp100;
            obj.GetComponent<Light2D>().intensity = 15;
        }
        else if (whatAction == "chipping rock")
        {
            Destroy(touchedTileObject);
        }
        else
        {
            Vector3 tilePosition = new Vector3(touchedTileObject.transform.position.x, touchedTileObject.transform.position.y);
            Quaternion rotation = Quaternion.identity;
            touchedTileObject.GetComponent<Collider2D>().enabled = false;
            GameObject emptyTile = new GameObject("BrokenTile");
            emptyTile.AddComponent<TileCollectionData>().tileData = new TileData();
            emptyTile.GetComponent<TileCollectionData>().tileData.currentDurability = 100;
            emptyTile.GetComponent<TileCollectionData>().tileData.holeStability = -1;
            emptyTile.AddComponent<BoxCollider2D>().isTrigger = true;
            emptyTile.GetComponent<BoxCollider2D>().size = new Vector2(1.6f, 1.6f);
            emptyTile.AddComponent<SpriteRenderer>().sprite = TileTools.GetBrokenTileSprite(currentMap);
            emptyTile.GetComponent<SpriteRenderer>().drawMode = SpriteDrawMode.Sliced;
            emptyTile.GetComponent<SpriteRenderer>().size = new Vector2(1.6f, 1.6f);
            emptyTile.AddComponent<NavMeshModifier>();
            emptyTile.AddComponent<BrokenTileConnection>().connectedTile = touchedTileObject;
            emptyTile.tag = "Digable";
            if(!Physics2D.GetIgnoreLayerCollision(playerLayer, groundLayer))
            {
                emptyTile.layer = LayerMask.NameToLayer("Ground");
                emptyTile.GetComponent<SpriteRenderer>().sortingOrder = 1;
                emptyTile.GetComponent<SpriteRenderer>().sortingLayerName = "Ground";
                emptyTile.transform.parent = tiles.Find("Ground");

                //bad object stuff
                BadObjectData data = new BadObjectData
                {
                    solitary = true,
                    attachedObject = emptyTile
                };
                switch (whatAction)
                {
                    case "chipping":
                        mbo.CreateBadObject(data, "openWall");
                        break;
                    case "cutting":
                        if(TileTools.GetTileObj(touchedTileObject, currentMap).GetTileType() == "bars")
                        {
                            mbo.CreateBadObject(data, "openBars");
                        }
                        else
                        {
                            mbo.CreateBadObject(data, "openFence");
                        }
                        break;
                }
            }
            else if (!Physics2D.GetIgnoreLayerCollision(playerLayer, undergroundLayer))
            {
                emptyTile.layer = LayerMask.NameToLayer("Underground");
                emptyTile.GetComponent<SpriteRenderer>().sortingOrder = 1;
                emptyTile.GetComponent<SpriteRenderer>().sortingLayerName = "UndergroundVisible";
                emptyTile.transform.parent = tiles.Find("Underground");
                holeClimbScript.brokenTileSRs.Add(emptyTile.GetComponent<SpriteRenderer>());
            }
            else if (!Physics2D.GetIgnoreLayerCollision(playerLayer, ventLayer))
            {
                emptyTile.layer = LayerMask.NameToLayer("Vents");
                emptyTile.GetComponent<SpriteRenderer>().sortingOrder = 1;
                emptyTile.GetComponent<SpriteRenderer>().sortingLayerName = "Vents";
                emptyTile.transform.parent = tiles.Find("Vents");
            }
            else if (!Physics2D.GetIgnoreLayerCollision(playerLayer, roofLayer))
            {
                emptyTile.layer = LayerMask.NameToLayer("Roof");
                emptyTile.GetComponent<SpriteRenderer>().sortingOrder = 1;
                emptyTile.GetComponent<SpriteRenderer>().sortingLayerName = "Roof";
                emptyTile.transform.parent = tiles.Find("Roof");
            }
            emptyTile.transform.position = tilePosition;
            Vector3 renderVector = new Vector3(0, 0, -1);
            emptyTile.transform.position += renderVector;

            if (touchedTileObject.GetComponent<TileCollectionData>().tileData.holeIsUnder)
            {
                emptyTile.GetComponent<TileCollectionData>().tileData.currentDurability = touchedTileObject.GetComponent<TileCollectionData>().tileData.holeDurability;
                if(emptyTile.GetComponent<TileCollectionData>().tileData.currentDurability <= 0)
                {
                    emptyTile.GetComponent<BoxCollider2D>().enabled = false;
                }
                foreach(Transform obj in tiles.Find("GroundObjects"))
                {
                    if (obj.name.Contains("HoleDown"))
                    {
                        float distance = Vector2.Distance(obj.position, touchedTileObject.transform.position);
                        if(distance < .01f)
                        {
                            obj.GetComponent<BoxCollider2D>().enabled = true;
                            obj.GetComponent<SpriteRenderer>().enabled = true;

                            GameObject boAttachment = new GameObject("BOAttachment");
                            boAttachment.transform.position = obj.position;
                            boAttachment.transform.parent = tiles.Find("GroundObjects");
                            BadObjectData aBOData = new BadObjectData
                            {
                                solitary = true,
                                attachedObject = boAttachment //this is super aids. super duper aids. this is js cuz i dont have a reference to the original tile at this point in the code unless if i do a search on all tiles which i dont wanna do so sorry!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
                            };
                            mbo.CreateBadObject(aBOData, "openHole");
                            break;
                        }
                    }
                }
            }
        }

        AddBrokenTileItem();
    }
    private void AddBrokenTileItem()
    {
        if (currentMap.tutorial)
        {
            return;
        }
        
        bool shouldGoToFloor = true;
        for(int i = 0; i < 6; i++)
        {
            if (inventoryList[i].itemData != null)
            {
                shouldGoToFloor = true;
            }
            else if (inventoryList[i].itemData == null)
            {
                shouldGoToFloor = false;
                break;
            }
        }

        int layer = 1;
        switch (touchedTileObject.transform.parent.name)
        {
            case "Ground":
            case "GroundObjects":
                layer = 1;
                break;
            case "Underground":
            case "UndergroundObjects":
                layer = 0;
                break;
            case "Vents":
            case "VentObjects":
                layer = 2;
                break;
            case "Roof":
            case "RoofObjects":
                layer = 3;
                break;
        }

        Vector2 pos = touchedTileObject.transform.position;

        int id = -1;
        switch (whatAction)
        {
            case "chipping":
                id = 154;
                break;
            case "unscrewing vent":
                id = 151;
                break;
            case "digging down":
            case "digging up":
            case "digging":
                id = 123;
                break;
        }

        if(id == -1)
        {
            return;
        }

        ItemData data = creator.CreateItemData(id);
        if (shouldGoToFloor)
        {
            GameObject itemObj = Instantiate(data.prefab);
            itemObj.transform.position = touchedTileObject.transform.position;
            itemObj.GetComponent<ItemCollectionData>().itemData = data;
            itemObj.GetComponent<SpriteRenderer>().sprite = data.sprite;
            switch (layer)
            {
                case 0:
                    itemObj.transform.parent = tiles.Find("UndergroundObjects");
                    itemObj.layer = LayerMask.NameToLayer("Underground");
                    itemObj.GetComponent<SpriteRenderer>().sortingOrder = 2;
                    itemObj.GetComponent<SpriteRenderer>().sortingLayerName = "UndergroundVisible";
                    break;
                case 1:
                    itemObj.transform.parent = tiles.Find("GroundObjects");
                    itemObj.layer = LayerMask.NameToLayer("Ground");
                    itemObj.GetComponent<SpriteRenderer>().sortingOrder = 2;
                    itemObj.GetComponent<SpriteRenderer>().sortingLayerName = "Ground";
                    break;
                case 2:
                    itemObj.transform.parent = tiles.Find("VentObjects");
                    itemObj.layer = LayerMask.NameToLayer("Vents");
                    itemObj.GetComponent<SpriteRenderer>().sortingOrder = 2;
                    itemObj.GetComponent<SpriteRenderer>().sortingLayerName = "Vents";
                    break;
                case 3:
                    itemObj.transform.parent = tiles.Find("RoofObjects");
                    itemObj.layer = LayerMask.NameToLayer("Roof");
                    itemObj.GetComponent<SpriteRenderer>().sortingOrder = 2;
                    itemObj.GetComponent<SpriteRenderer>().sortingLayerName = "Roof";
                    break;
            }
        }
        else
        {
            foreach(InventoryItem item in inventoryList)
            {
                if(item.itemData == null)
                {
                    item.itemData = data;
                    break;
                }
            }
            foreach(GameObject slot in invSlots)
            {
                if(slot.GetComponent<Image>().sprite == clearSprite)
                {
                    slot.GetComponent<Image>().sprite = data.sprite;
                    break;
                }
            }
        }
    }
}
