using NUnit.Framework;
using Pathfinding;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class Death : MonoBehaviour
{
    private GameObject player;
    private Transform deathCanvas;
    private Transform tiles;
    private Sittables sittablesScript;
    private VitalController vitalScript;
    private Transform mc;
    private Inventory inventoryScript;
    private Transform ic;
    private Sprite clearSprite;
    private SetInitialOutfits setInitialOutfitsScript;
    private LadderClimb ladderClimbScript;
    private Transform badObjects;
    private Escaping escapingScript;
    private Lockdown lockdownScript;
    private LoadPrison loadPrisonScript;
    private NPCSleep sleepScript;
    private Exercising exercisingScript;
    private MissionAsk missionAskScript;
    private SpecialMessages specialMessagesScript;
    private void Start()
    {
        player = RootObjectCache.GetRoot("Player");
        deathCanvas = RootObjectCache.GetRoot("DeathBlockerCanvas").transform;
        tiles = RootObjectCache.GetRoot("Tiles").transform;
        sittablesScript = RootObjectCache.GetRoot("ScriptObject").GetComponent<Sittables>();
        vitalScript = player.GetComponent<VitalController>();
        mc = RootObjectCache.GetRoot("MenuCanvas").transform;
        inventoryScript = RootObjectCache.GetRoot("ScriptObject").GetComponent<Inventory>();
        ic = RootObjectCache.GetRoot("InventoryCanvas").transform;
        clearSprite = Resources.Load<Sprite>("PrisonResources/UI Stuff/clear");
        setInitialOutfitsScript = RootObjectCache.GetRoot("ScriptObject").GetComponent<SetInitialOutfits>();
        ladderClimbScript = RootObjectCache.GetRoot("ScriptObject").GetComponent<LadderClimb>();
        badObjects = RootObjectCache.GetRoot("BadObjects").transform;
        escapingScript = RootObjectCache.GetRoot("ScriptObject").GetComponent<Escaping>();
        lockdownScript = RootObjectCache.GetRoot("ScriptObject").GetComponent<Lockdown>();
        loadPrisonScript = RootObjectCache.GetRoot("ScriptObject").GetComponent<LoadPrison>();
        sleepScript = RootObjectCache.GetRoot("ScriptObject").GetComponent<NPCSleep>();
        exercisingScript = player.GetComponent<Exercising>();
        missionAskScript = mc.Find("MissionPanel").GetComponent<MissionAsk>();
        specialMessagesScript = ic.Find("SpecialMessagePanel").GetComponent<SpecialMessages>();

        deathCanvas.gameObject.SetActive(false);
    }
    public void KillPlayer()
    {
        if (exercisingScript.onEquipment)
        {
            exercisingScript.goToTile = player.GetComponent<PlayerFloorCollision>().playerFloor;
            StartCoroutine(exercisingScript.LeaveEquipment());
        }
        if (sittablesScript.onBed)
        {
            escapingScript.bad += 10;
        }
        if (sittablesScript.onSittable)
        {
            sittablesScript.goToTile = player.GetComponent<PlayerFloorCollision>().playerFloor;
            StartCoroutine(sittablesScript.LeaveSittable());
        }
        player.GetComponent<PlayerCollectionData>().playerData.health = 0;
        player.GetComponent<HPAChecker>().isDead = true;
        player.GetComponent<PlayerCollectionData>().playerData.isDead = true;
        player.GetComponent<PlayerCtrl>().canMove = false;
        player.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeAll;
        player.GetComponent<PlayerAnimation>().enabled = false;
        BodyController bc = player.GetComponent<BodyController>();
        OutfitController oc = player.GetComponent<OutfitController>();
        player.GetComponent<SpriteRenderer>().sprite = bc.characterDict[bc.character][0][1];
        if (player.transform.Find("Outfit").GetComponent<SpriteRenderer>().enabled)
        {
            player.transform.Find("Outfit").GetComponent<SpriteRenderer>().sprite = oc.outfitDict[oc.outfit][0][1];
            int outfitItemID = mc.Find("PlayerMenuPanel").GetComponent<PlayerIDInv>().idInv[0].itemData.id;
            if (outfitItemID == 29 || outfitItemID == 30 || outfitItemID == 31 || outfitItemID == 32 ||
                outfitItemID == 50 || outfitItemID == 51 || outfitItemID == 52 || outfitItemID == 53) //check if its an inmate outfit (this is because the inmate sleeping outfit sprite is not 16x16 like every other sprite for some reason)
            {
                if (NPCSave.instance.playerCharacter != 1)
                {
                    player.transform.Find("Outfit").localPosition = new Vector3(0, -.025f, 0);
                }
                else
                {
                    player.transform.Find("Outfit").localPosition = new Vector3(0, -.02f, 0);
                }
            }
            else if (outfitItemID == 33 || outfitItemID == 34 || outfitItemID == 35 || outfitItemID == 36)
            {
                if (NPCSave.instance.playerCharacter == 1)
                {
                    player.transform.Find("Outfit").localPosition = new Vector3(0, -.035f, 0);
                }
                else
                {
                    player.transform.Find("Outfit").localPosition = new Vector3(0, -.04f, 0);
                }
            }
        }
        StartCoroutine(PlayerFadeOut());
        PSoundController.PlaySound("en_hit");
        escapingScript.bad += 15;
        if (sittablesScript.onBed)
        {
            escapingScript.bad += 10;
        }
        if (lockdownScript.lockdownIsActive)
        {
            escapingScript.bad += 10;
        }
    }
    private IEnumerator PlayerFadeOut()
    {
        deathCanvas.gameObject.SetActive(true);
        player.GetComponent<SpriteRenderer>().sortingOrder = 5;
        player.transform.Find("Outfit").GetComponent<SpriteRenderer>().sortingOrder = 6;
        yield return new WaitForSeconds(1);
        //send player to medic
        GameObject medicBed = null;
        List<GameObject> medicBeds = new List<GameObject>();
        foreach(Transform obj in tiles.Find("GroundObjects"))
        {
            if(obj.name == "MedicBed")
            {
                medicBeds.Add(obj.gameObject);
            }
        }
        int rand = UnityEngine.Random.Range(0, medicBeds.Count);
        medicBed = medicBeds[rand];
        sittablesScript.sittable = medicBed;

        Vector3 bedOffset;
        if(NPCSave.instance.playerCharacter != 1)
        {
            bedOffset = new Vector3(0, .4f);
        }
        else
        {
            bedOffset = new Vector3(0, .35f);
        }

        medicBed.GetComponent<BoxCollider2D>().enabled = false;
        yield return new WaitForFixedUpdate();
        player.transform.position = medicBed.transform.position + bedOffset;

        ladderClimbScript.SendToGround();

        vitalScript.energyRate = 1;
        vitalScript.energyRateAmount = 2;
        vitalScript.healthRate = 1;
        vitalScript.healthRateAmount = 1;

        //lose bad items and reset outfit and weapon
        int i = 0;
        List<int> badItems = new List<int>();
        foreach(InventoryItem item in inventoryScript.inventory)
        {
            if(item.itemData != null)
            {
                if (item.itemData.isContraband)
                {
                    item.itemData = null;
                    badItems.Add(i);
                }
            }
            i++;
        }
        List<Transform> slots = new List<Transform>();
        foreach(Transform slot in ic.Find("GUIPanel"))
        {
            slots.Add(slot);
        }
        foreach(int badNum in badItems)
        {
            slots[badNum].GetComponent<Image>().sprite = clearSprite;
        }

        PlayerIDInv playerIDInvScript = mc.Find("PlayerMenuPanel").GetComponent<PlayerIDInv>();
        
        playerIDInvScript.idInv[0].itemData = setInitialOutfitsScript.outfitData;
        mc.Find("PlayerMenuPanel").Find("Outfit").GetComponent<Image>().sprite = setInitialOutfitsScript.outfitData.sprite;

        if (playerIDInvScript.idInv[1].itemData != null)
        {
            playerIDInvScript.idInv[1].itemData = null;
            mc.Find("PlayerMenuPanel").Find("Weapon").GetComponent<Image>().sprite = clearSprite;
        }

        string outfitStr = "";
        switch (setInitialOutfitsScript.outfitData.id)
        {
            case 29:
                outfitStr = "Inmate";
                break;
            case 33:
                outfitStr = "POW";
                break;
            case 40:
                outfitStr = "Elf";
                break;
            case 50:
                outfitStr = "Prisoner";
                break;
            case 45:
                outfitStr = "Tux";
                break;
            default:
                outfitStr = "Inmate";
                break;
        }

        OutfitController oc = player.GetComponent<OutfitController>();
        player.transform.Find("Outfit").GetComponent<SpriteRenderer>().sprite = oc.outfitDict[outfitStr][0][1];
        int outfitItemID = mc.Find("PlayerMenuPanel").GetComponent<PlayerIDInv>().idInv[0].itemData.id;
        if (outfitItemID == 29 || outfitItemID == 30 || outfitItemID == 31 || outfitItemID == 32 ||
            outfitItemID == 50 || outfitItemID == 51 || outfitItemID == 52 || outfitItemID == 53) //check if its an inmate outfit (this is because the inmate sleeping outfit sprite is not 16x16 like every other sprite for some reason)
        {
            if (NPCSave.instance.playerCharacter != 1)
            {
                player.transform.Find("Outfit").localPosition = new Vector3(0, -.025f, 0);
            }
            else
            {
                player.transform.Find("Outfit").localPosition = new Vector3(0, -.02f, 0);
            }
        }
        else if (outfitItemID == 33 || outfitItemID == 34 || outfitItemID == 35 || outfitItemID == 36)
        {
            if (NPCSave.instance.playerCharacter == 1)
            {
                player.transform.Find("Outfit").localPosition = new Vector3(0, -.035f, 0);
            }
            else
            {
                player.transform.Find("Outfit").localPosition = new Vector3(0, -.04f, 0);
            }
        }

        yield return new WaitForSeconds(1);
        player.GetComponent<PlayerCollectionData>().playerData.heat = 0;
        player.GetComponent<PlayerCollectionData>().playerData.energy -= 50;
        player.GetComponent<PlayerCollectionData>().playerData.health = Mathf.FloorToInt((player.GetComponent<PlayerCollectionData>().playerData.strength / 2) * .75f);
        player.GetComponent<PlayerCollectionData>().playerData.money -= Mathf.CeilToInt(player.GetComponent<PlayerCollectionData>().playerData.money * .1f);

        yield return new WaitForSeconds(1);//waits for the animation to stop and for the game to allow the player to get off the bed
        player.GetComponent<PlayerCollectionData>().playerData.isDead = false;
        sittablesScript.onSittable = true;
        deathCanvas.gameObject.SetActive(false);
    }
    public void KillNPC(GameObject npc, GameObject personWhoKilled)
    {
        Debug.Log("Killing " + npc.name);
        npc.GetComponent<NPCCombat>().isAggro = false;
        npc.GetComponent<NPCCombat>().enabled = false;
        npc.GetComponent<NPCCombat>().isPunching = false;
        npc.GetComponent<NavMeshAgent>().enabled = false;
        npc.GetComponent<AILerp>().enabled = false;
        npc.GetComponent<NPCAI>().enabled = false;
        npc.GetComponent<NPCAnimation>().enabled = false;
        NPCCollectionData npcColData = npc.GetComponent<NPCCollectionData>();
        npcColData.npcData.isRecruited = false;
        npcColData.npcData.isDead = true;
        if (npcColData.npcData.isSleeping)
        {
            sleepScript.Wake(npc);
        }
        npcColData.npcData.isSitting = false;
        npcColData.npcData.isExercising = false;
        BodyController bc = npc.GetComponent<BodyController>();
        OutfitController oc = npc.GetComponent<OutfitController>();
        npc.GetComponent<SpriteRenderer>().sprite = bc.characterDict[bc.character][0][1];
        if (npc.transform.Find("Outfit").GetComponent<SpriteRenderer>().enabled)
        {
            npc.transform.Find("Outfit").GetComponent<SpriteRenderer>().sprite = oc.outfitDict[oc.outfit][0][1];
            int outfitItemID = npc.GetComponent<NPCCollectionData>().npcData.inventory[7].itemData.id;
            if (outfitItemID == 29 || outfitItemID == 30 || outfitItemID == 31 || outfitItemID == 32 ||
                outfitItemID == 50 || outfitItemID == 51 || outfitItemID == 52 || outfitItemID == 53) //check if its an inmate outfit (this is because the inmate sleeping outfit sprite is not 16x16 like every other sprite for some reason)
            {
                if (npc.GetComponent<NPCCollectionData>().npcData.charNum != 1)
                {
                    npc.transform.Find("Outfit").localPosition = new Vector3(0, -.25f, 0);
                }
                else
                {
                    npc.transform.Find("Outfit").localPosition = new Vector3(0, -.2f, 0);
                }
            }
            else if (outfitItemID == 33 || outfitItemID == 34 || outfitItemID == 35 || outfitItemID == 36)
            {
                if (npc.GetComponent<NPCCollectionData>().npcData.charNum == 1)
                {
                    npc.transform.Find("Outfit").localPosition = new Vector3(0, -.35f, 0);
                }
                else
                {
                    npc.transform.Find("Outfit").localPosition = new Vector3(0, -.4f, 0);
                }
            }
        }
        if (!loadPrisonScript.currentMap.tutorial)
        {
            StartCoroutine(NPCWake(npc));
        }
        PSoundController.PlaySound("en_hit");
        if(personWhoKilled != null && personWhoKilled.name == "Player")
        {
            KillFavor(npc);
        }
    }
    private void KillFavor(GameObject npc)
    {
        List<Mission> killMissions = new List<Mission>();
        foreach (Mission mission in missionAskScript.savedMissions)
        {
            if (mission.type == "guardBeat" || mission.type == "inmateBeat")
            {
                killMissions.Add(mission);
            }
        }

        if (killMissions.Count == 0)
        {
            return;
        }

        foreach (Mission mission in killMissions)
        {
            if (mission.target == npc.GetComponent<NPCCollectionData>().npcData.displayName)
            {
                specialMessagesScript.MakeMessage("You completed a Favor!\n+$" + mission.pay, "favor");
                GetComponent<PlayerCollectionData>().playerData.money += mission.pay;
                missionAskScript.savedMissions.Remove(mission);
                PSoundController.PlaySound("buy");
                escapingScript.good += 10;
            }
        }
    }

    private IEnumerator NPCWake(GameObject npc)
    {
        yield return new WaitForEndOfFrame();
        npc.GetComponent<NPCCombat>().isAggro = false;
        
        NPCCollectionData npcColData = npc.GetComponent<NPCCollectionData>();
        float time = 0f;
        while (time < 11f)
        {
            time += Time.deltaTime;

            if (npcColData.npcData.isTied)
            {
                break;
            }

            yield return null;
        }
        if (npcColData.npcData.isTied)
        {
            NPCAnimation anim = npc.GetComponent<NPCAnimation>();
            anim.shouldUseNoLooks = true;
            anim.enabled = true;

            time = 0f;
            while(time < 133f)
            {
                if (!npcColData.npcData.isTied)
                {
                    break;
                }
                time += Time.deltaTime;
                yield return null;
            }
        }
        foreach(Transform bo in badObjects)
        {
            if(bo.GetComponent<BadObjectData>().attachedObject == npc && bo.name == "untie")
            {
                Destroy(bo.gameObject);
                break;
            }
        }
        npc.GetComponent<NPCCombat>().enabled = true;
        npc.GetComponent<AILerp>().enabled = true;
        npc.GetComponent<NPCAI>().enabled = true;
        npc.GetComponent<NPCCollectionData>().npcData.isDead = false;
        npc.GetComponent<NPCAnimation>().enabled = true;
        npc.GetComponent<NPCCollectionData>().npcData.health = Mathf.FloorToInt(npc.GetComponent<NPCCollectionData>().npcData.strength / 2f);
        npc.GetComponent<NPCCollectionData>().npcData.isTied = false;
        npc.GetComponent<NPCAnimation>().shouldUseNoLooks = false;
    }
}
