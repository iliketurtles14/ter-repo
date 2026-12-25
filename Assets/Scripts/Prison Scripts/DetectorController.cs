using JetBrains.Annotations;
using NUnit.Framework.Constraints;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class DetectorController : MonoBehaviour
{//15, 25; 83, 92
    private Transform player;
    private bool canTrigger = true;
    private bool hasContraband;
    private Inventory inventoryScript;

    private Sprite horizontalDetectedSprite;
    private Sprite verticalDetectedSprite;
    private Sprite horizontalNormalSprite;
    private Sprite verticalNormalSprite;
    private bool canTouch;
    private CapsuleCollider2D playerCC;
    private BoxCollider2D thisBC;
    private int pouchIndex;
    private Dictionary<int, int> pouchDict = new Dictionary<int, int>
    {
        { 92, 15 }, { 83, 25 }
    };
    private WarningMessage warningScript;
    private void Start()
    {
        player = RootObjectCache.GetRoot("Player").transform;
        inventoryScript = RootObjectCache.GetRoot("ScriptObject").GetComponent<Inventory>();
        playerCC = player.GetComponent<CapsuleCollider2D>();
        thisBC = GetComponent<BoxCollider2D>();
        warningScript = RootObjectCache.GetRoot("ScriptObject").GetComponent<WarningMessage>();
        StartCoroutine(StartWait());
    }
    private IEnumerator StartWait()
    {
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();

        DataSender ds = DataSender.instance;
        verticalNormalSprite = ds.PrisonObjectImages[68];
        verticalDetectedSprite = ds.PrisonObjectImages[69];
        horizontalNormalSprite = ds.PrisonObjectImages[155];
        horizontalDetectedSprite = ds.PrisonObjectImages[156];

        switch (name)
        {
            case "DetectorHorizontal":
                GetComponent<SpriteRenderer>().sprite = horizontalNormalSprite;
                break;
            case "DetectorVertical":
                GetComponent<SpriteRenderer>().sprite = verticalNormalSprite;
                break;
        }
    }
    private void FixedUpdate()
    {
        if(canTouch && playerCC.IsTouching(thisBC))
        {
            pouchIndex = GetPouchIndex();
            canTouch = false;

            if(pouchIndex != -1)
            {
                int id = inventoryScript.inventory[pouchIndex].itemData.id;
                string itemName = inventoryScript.inventory[pouchIndex].itemData.displayName;
                inventoryScript.inventory[pouchIndex].itemData.currentDurability -= pouchDict[id];
                if (inventoryScript.inventory[pouchIndex].itemData.currentDurability <= 0)
                {
                    inventoryScript.inventory[pouchIndex].itemData = null;
                    StartCoroutine(warningScript.CreateWarningMessage("The " + itemName + " breaks..."));
                }
                PSoundController.PlaySound("step");
            }
        }
        if (!playerCC.IsTouching(thisBC))
        {
            pouchIndex = -1;
            canTouch = true;
        }

        if (playerCC.IsTouching(thisBC) && canTrigger && hasContraband && pouchIndex == -1)
        {
            canTrigger = false;
            StartCoroutine(TriggerDetector());
        }
    }
    private void Update()
    {
        foreach(InventoryItem item in inventoryScript.inventory)
        {
            try
            {
                if (item != null && item.itemData != null && item.itemData.isContraband)
                {
                    hasContraband = true;
                    break;
                }
                else
                {
                    hasContraband = false;
                }
            }
            catch { }
        }
    }
    private int GetPouchIndex()
    {
        int index = 0;
        bool foundIt = false;
        foreach(InventoryItem item in inventoryScript.inventory)
        {
            try
            {
                if(item != null && item.itemData != null && (item.itemData.id == 83 || item.itemData.id == 92))
                {
                    foundIt = true;
                    break;
                }
            }
            catch { }
            index++;
        }
        if (!foundIt)
        {
            return -1;
        }
        else
        {
            return index;
        }
    }
    private IEnumerator TriggerDetector()
    {
        PSoundController.PlaySound("hp");
        player.GetComponent<PlayerCollectionData>().playerData.heat = 99;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        switch (name)
        {
            case "DetectorVertical":
                for(int i = 0; i < 3; i++)
                {
                    sr.sprite = verticalDetectedSprite;
                    yield return new WaitForSeconds(.55f);
                    sr.sprite = verticalNormalSprite;
                    yield return new WaitForSeconds(.55f);
                }
                break;
            case "DetectorHorizontal":
                for (int i = 0; i < 3; i++)
                {
                    sr.sprite = horizontalDetectedSprite;
                    yield return new WaitForSeconds(.55f);
                    sr.sprite = horizontalNormalSprite;
                    yield return new WaitForSeconds(.55f);
                }
                break;
        }
        canTrigger = true;
    }
}
