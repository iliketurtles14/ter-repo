using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class Inventory : MonoBehaviour
{
    private GameObject InventoryCanvas;
    public List<InventoryItem> inventory = new List<InventoryItem>();
    private GameObject Player;
    private Sprite ClearSprite;
    private Transform tiles;
    private DeskStand deskStandScript;
    private ItemBehaviours itemBehavioursScript;
    private PlayerFloorCollision playerCollisionScript;
    private int slotIndex;
    private MouseCollisionOnItems mouseCollisionScript;
    private Transform PlayerTransform;
    private string slotName;
    public int droppedDurability = 100;
    public bool isDropped = false;
    private ItemSwell swellScript;
    private MakeBadObject mbo;
    private Transform badObjects;
    private Map currentMap;
    private int groundLayer;
    private int undergroundLayer;
    private int ventLayer;
    private int roofLayer;
    private int playerLayer;
    private int uiLayer;
    public void Start()
    {
        InventoryCanvas = RootObjectCache.GetRoot("InventoryCanvas");
        Player = RootObjectCache.GetRoot("Player");
        ClearSprite = Resources.Load<Sprite>("PrisonResources/UI Stuff/clear");
        tiles = RootObjectCache.GetRoot("Tiles").transform;
        deskStandScript = GetComponent<DeskStand>();
        itemBehavioursScript = GetComponent<ItemBehaviours>();
        playerCollisionScript = Player.GetComponent<PlayerFloorCollision>();
        PlayerTransform = Player.transform;
        mouseCollisionScript = InventoryCanvas.transform.Find("MouseOverlay").GetComponent<MouseCollisionOnItems>();
        swellScript = GetComponent<ItemSwell>();
        groundLayer = LayerMask.NameToLayer("Ground");
        undergroundLayer = LayerMask.NameToLayer("Underground");
        ventLayer = LayerMask.NameToLayer("Vents");
        roofLayer = LayerMask.NameToLayer("Roof");
        playerLayer = LayerMask.NameToLayer("Player");
        uiLayer = LayerMask.NameToLayer("UI");
        mbo = GetComponent<MakeBadObject>();
        badObjects = RootObjectCache.GetRoot("BadObjects").transform;
        for (int i = 0; i < 6; i++)
        {
            InventoryItem blankItem = new InventoryItem();
            inventory.Add(blankItem);
        }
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
        Transform slot1 = InventoryCanvas.transform.Find("GUIPanel/Slot1");
        PolygonCollider2D slot1Collider = slot1.GetComponent<PolygonCollider2D>();
        Transform slot2 = InventoryCanvas.transform.Find("GUIPanel/Slot2");
        PolygonCollider2D slot2Collider = slot2.GetComponent<PolygonCollider2D>();
        Transform slot3 = InventoryCanvas.transform.Find("GUIPanel/Slot3");
        PolygonCollider2D slot3Collider = slot3.GetComponent<PolygonCollider2D>();
        Transform slot4 = InventoryCanvas.transform.Find("GUIPanel/Slot4");
        PolygonCollider2D slot4Collider = slot4.GetComponent<PolygonCollider2D>();
        Transform slot5 = InventoryCanvas.transform.Find("GUIPanel/Slot5");
        PolygonCollider2D slot5Collider = slot5.GetComponent<PolygonCollider2D>();
        Transform slot6 = InventoryCanvas.transform.Find("GUIPanel/Slot6");
        PolygonCollider2D slot6Collider = slot6.GetComponent<PolygonCollider2D>();
        Image slot1Image = slot1.GetComponent<Image>();
        Image slot2Image = slot2.GetComponent<Image>();
        Image slot3Image = slot3.GetComponent<Image>();
        Image slot4Image = slot4.GetComponent<Image>();
        Image slot5Image = slot5.GetComponent<Image>();
        Image slot6Image = slot6.GetComponent<Image>();
        GameObject itemObject = mouseCollisionScript.touchedItem;

        List<Transform> slots = new List<Transform>()
        {
            slot1, slot2, slot3, slot4, slot5, slot6
        };

        for(int i = 0; i < 6; i++)
        {
            try
            {
                if (inventory[i].itemData.sprite == null)
                {
                    inventory[i] = new InventoryItem();
                    slots[i].GetComponent<Image>().sprite = ClearSprite;
                }
            }
            catch 
            {
                inventory[i] = new InventoryItem();
                slots[i].GetComponent<Image>().sprite = ClearSprite;
            }
        }

        if(inventory[0].itemData == null || 
            inventory[1].itemData == null || 
            inventory[2].itemData == null || 
            inventory[3].itemData == null || 
            inventory[4].itemData == null || 
            inventory[5].itemData == null)
        {
            if (mouseCollisionScript.touchedItem != null)
            {
                Transform ItemTransform = mouseCollisionScript.touchedItem.transform;
                if (Input.GetMouseButtonDown(1) && mouseCollisionScript.isTouchingItem == true && Vector2.Distance(PlayerTransform.position, ItemTransform.position) <= 2.4f && !Physics2D.GetIgnoreLayerCollision(playerLayer, mouseCollisionScript.touchedItem.layer))
                {
                    ItemCollectionData itemCollectionData = itemObject.GetComponent<ItemCollectionData>();
                    Add(itemCollectionData.itemData);
                    PSoundController.PlaySound("pickup");
                    foreach(Transform badObject in badObjects)
                    {
                        if(badObject.GetComponent<BadObjectData>().attachedObject == ItemTransform.gameObject)
                        {
                            Destroy(badObject.gameObject);
                            break;
                        }
                    }
                    Destroy(itemObject);
                }
            }
        }

        foreach(Transform child in InventoryCanvas.transform.Find("GUIPanel"))
        {
            if(child.GetComponent<Image>().sprite == ClearSprite)
            {
                child.GetComponent<BoxCollider2D>().enabled = false;
            }
            else
            {
                child.GetComponent<BoxCollider2D>().enabled = true;
            }
        }

        if (Input.GetMouseButtonDown(1) && mouseCollisionScript.isTouchingInvSlot == true)
        {
            if(mouseCollisionScript.touchedInvSlot.name == "Slot1") 
            {
                slotIndex = 0;
                slotName = "Slot1";
            }else if(mouseCollisionScript.touchedInvSlot.name == "Slot2")
            {
                slotIndex = 1;
                slotName = "Slot2";
            }
            else if(mouseCollisionScript.touchedInvSlot.name == "Slot3")
            {
                slotIndex = 2;
                slotName = "Slot3";
            }
            else if(mouseCollisionScript.touchedInvSlot.name == "Slot4")
            {
                slotIndex = 3;
                slotName = "Slot4";
            }
            else if(mouseCollisionScript.touchedInvSlot.name == "Slot5")
            {
                slotIndex = 4;
                slotName = "Slot5";
            }
            else if(mouseCollisionScript.touchedInvSlot.name == "Slot6")
            {
                slotIndex = 5;
                slotName = "Slot6";
            }
            else
            {
                return;
            }
            DropItem(slotIndex, slotName);
        }
    }
    public void Add(ItemData itemData)
    {
        isDropped = false;
        InventoryItem newItem = new InventoryItem();
        Transform slot1 = InventoryCanvas.transform.Find("GUIPanel/Slot1");
        Image slot1Image = slot1.GetComponent<Image>();
        Transform slot2 = InventoryCanvas.transform.Find("GUIPanel/Slot2");
        Image slot2Image = slot2.GetComponent<Image>();
        Transform slot3 = InventoryCanvas.transform.Find("GUIPanel/Slot3");
        Image slot3Image = slot3.GetComponent<Image>();
        Transform slot4 = InventoryCanvas.transform.Find("GUIPanel/Slot4");
        Image slot4Image = slot4.GetComponent<Image>();
        Transform slot5 = InventoryCanvas.transform.Find("GUIPanel/Slot5");
        Image slot5Image = slot5.GetComponent<Image>();
        Transform slot6 = InventoryCanvas.transform.Find("GUIPanel/Slot6");
        Image slot6Image = slot6.GetComponent<Image>();

        if (slot1Image.sprite == ClearSprite)
        {
            StartCoroutine(swellScript.Swell(slot1.gameObject));
            slot1Image.sprite = itemData.sprite;
            inventory[0].itemData = itemData;
            return;
        } else if(slot2Image.sprite == ClearSprite)
        {
            StartCoroutine(swellScript.Swell(slot2.gameObject));
            slot2Image.sprite = itemData.sprite;
            inventory[1].itemData = itemData;
            return;
        } else if(slot3Image.sprite == ClearSprite)
        {
            StartCoroutine(swellScript.Swell(slot3.gameObject));
            slot3Image.sprite = itemData.sprite;
            inventory[2].itemData = itemData;
            return;
        } else if(slot4Image.sprite == ClearSprite)
        {
            StartCoroutine(swellScript.Swell(slot4.gameObject));
            slot4Image.sprite = itemData.sprite;
            inventory[3].itemData = itemData;
            return;
        } else if(slot5Image.sprite == ClearSprite)
        {
            StartCoroutine(swellScript.Swell(slot5.gameObject));
            slot5Image.sprite = itemData.sprite;
            inventory[4].itemData = itemData;
            return;
        } else if( slot6Image.sprite == ClearSprite)
        {
            StartCoroutine(swellScript.Swell(slot6.gameObject));
            slot6Image.sprite = itemData.sprite;
            inventory[5].itemData = itemData;
            return;
        } else
        {
            return;
        }
    }
    public void DropItem(int slotIndex, string slotName)
    {
        if (currentMap.tutorial)
        {
            PSoundController.PlaySound("lose");
            return;
        }
        
        if (!deskStandScript.hasClimbed && !deskStandScript.isClimbing && !itemBehavioursScript.isRoping) //checks if standing on a desk
        {
            foreach(GameObject item in GameObject.FindGameObjectsWithTag("Item"))//checks if item is in the way
            {
                if (item.transform.position == playerCollisionScript.playerFloor.transform.position)
                {
                    return;
                }
            }

            //ground dropping
            if (!Physics2D.GetIgnoreLayerCollision(playerLayer, groundLayer))
            {
                Vector3 playerPosition = Player.transform.position;
                GameObject droppedItem = Instantiate(inventory[slotIndex].itemData.prefab, playerCollisionScript.playerFloor.transform.position, Quaternion.identity, tiles.Find("GroundObjects"));
                droppedItem.GetComponent<ItemCollectionData>().itemData = inventory[slotIndex].itemData;
                droppedItem.GetComponent<SpriteRenderer>().sprite = droppedItem.GetComponent<ItemCollectionData>().itemData.sprite;
                droppedItem.GetComponent<SpriteRenderer>().sortingOrder = 2;
                droppedItem.GetComponent<SpriteRenderer>().sortingLayerName = "Ground";
                droppedItem.layer = groundLayer;
                if (inventory[slotIndex].itemData.isContraband)
                {
                    BadObjectData data = new BadObjectData
                    {
                        item = true,
                        attachedObject = droppedItem
                    };
                    mbo.CreateBadObject(data, "item");
                }
                PSoundController.PlaySound("throw");
            }
            else if (!Physics2D.GetIgnoreLayerCollision(playerLayer, ventLayer)) //vent dropping
            {
                Vector3 playerPosition = Player.transform.position;
                GameObject droppedItem = Instantiate(inventory[slotIndex].itemData.prefab, playerCollisionScript.playerFloor.transform.position, Quaternion.identity, tiles.Find("VentObjects"));
                droppedItem.GetComponent<ItemCollectionData>().itemData = inventory[slotIndex].itemData;
                droppedItem.GetComponent<SpriteRenderer>().sprite = droppedItem.GetComponent<ItemCollectionData>().itemData.sprite;
                droppedItem.GetComponent<SpriteRenderer>().sortingOrder = 2;
                droppedItem.GetComponent<SpriteRenderer>().sortingLayerName = "Vents";
                droppedItem.layer = ventLayer;
                PSoundController.PlaySound("throw");
            }
            else if (!Physics2D.GetIgnoreLayerCollision(playerLayer, roofLayer)) // roof dropping
            {
                Vector3 playerPosition = Player.transform.position;
                GameObject droppedItem = Instantiate(inventory[slotIndex].itemData.prefab, playerCollisionScript.playerFloor.transform.position, Quaternion.identity, tiles.Find("RoofObjects"));
                droppedItem.GetComponent<ItemCollectionData>().itemData = inventory[slotIndex].itemData;
                droppedItem.GetComponent<SpriteRenderer>().sprite = droppedItem.GetComponent<ItemCollectionData>().itemData.sprite;
                droppedItem.GetComponent<SpriteRenderer>().sortingOrder = 2;
                droppedItem.GetComponent<SpriteRenderer>().sortingLayerName = "Roof";
                droppedItem.layer = roofLayer;
                PSoundController.PlaySound("throw");
            }
            else if (!Physics2D.GetIgnoreLayerCollision(playerLayer, undergroundLayer)) //underground deropping
            {
                if (inventory[slotIndex].itemData.id == 123)
                {
                    PSoundController.PlaySound("lose");
                    return;
                }
                Vector3 playerPosition = Player.transform.position;
                GameObject droppedItem = Instantiate(inventory[slotIndex].itemData.prefab, playerCollisionScript.playerFloor.transform.position, Quaternion.identity, tiles.Find("UndergroundObjects"));
                droppedItem.GetComponent<ItemCollectionData>().itemData = inventory[slotIndex].itemData;
                droppedItem.GetComponent<SpriteRenderer>().sprite = droppedItem.GetComponent<ItemCollectionData>().itemData.sprite;
                droppedItem.GetComponent<SpriteRenderer>().sortingOrder = 2;
                droppedItem.GetComponent<SpriteRenderer>().sortingLayerName = "UndergroundVisible";
                droppedItem.layer = undergroundLayer;
                PSoundController.PlaySound("throw");
            }
            else { return; }
            droppedDurability = inventory[slotIndex].itemData.currentDurability;
            isDropped = true;
            inventory[slotIndex].itemData = null;

            Image slotImage = InventoryCanvas.transform.Find("GUIPanel/" + slotName).GetComponent<Image>();
            slotImage.sprite = ClearSprite;
        }
    }
}
