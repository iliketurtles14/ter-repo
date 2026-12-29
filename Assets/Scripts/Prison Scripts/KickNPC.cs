using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KickNPC : MonoBehaviour //I HATE THIS I HATE THIS I HATE THIS I HATE THIS
{
    private MouseCollisionOnItems mcs;
    private Transform player;
    private List<Transform> seats = new List<Transform>();
    private List<Transform> equipments = new List<Transform>();
    private List<Transform> inmates = new List<Transform>();
    private Transform tiles;
    private Transform aStar;
    private bool ready = false;
    private void Start()
    {
        mcs = RootObjectCache.GetRoot("InventoryCanvas").transform.Find("MouseOverlay").GetComponent<MouseCollisionOnItems>();
        player = RootObjectCache.GetRoot("Player").transform;
        tiles = RootObjectCache.GetRoot("Tiles").transform;
        aStar = RootObjectCache.GetRoot("A*").transform;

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
        yield return new WaitForEndOfFrame(); //wait extra long for SeatNumberSet.cs
        foreach (Transform obj in tiles.Find("GroundObjects"))
        {
            if((obj.name == "Seat" || obj.name == "ETChair") && obj.GetComponent<SeatNumber>().isValidSeat)
            {
                seats.Add(obj);
            }
            else if(obj.CompareTag("Equipment") && obj.GetComponent<EquipmentNumber>().isValidEquipment)
            {
                equipments.Add(obj);
            }
        }
        foreach(Transform npc in aStar)
        {
            if (npc.name.Contains("Inmate"))
            {
                inmates.Add(npc);
            }
        }

        ready = true;
    }
    private void Update()
    {
        if (!ready)
        {
            return;
        }

        bool kickOffSeat = false;
        bool kickOffEquipment = false;

        GameObject currentInmate = null;
        GameObject currentObj = null;

        if (Input.GetMouseButtonDown(0) && mcs.isTouchingNPC && mcs.touchedNPC.name.Contains("Inmate") && mcs.touchedNPC.GetComponent<NPCCollectionData>().npcData.isSitting)
        {
            currentInmate = mcs.touchedNPC;
            bool weGood = false; //this bool is for weird edge cases where seats and inmates dont agree with whether or not they are being used or sitting respectively
            foreach (Transform seat in seats)
            {
                if (Vector2.Distance(seat.position, mcs.touchedNPC.transform.position) <= .01f && seat.GetComponent<SeatNumber>().isBeingUsed)
                {
                    currentObj = seat.gameObject;
                    weGood = true;
                    break;
                }
            }
            if (Vector2.Distance(player.position, mcs.touchedNPC.transform.position) <= 2.4f && weGood)
            {
                kickOffSeat = true;
            }
            if (!weGood)
            {
                mcs.touchedNPC.GetComponent<NPCCollectionData>().npcData.isSitting = false;
                return;
            }
        }
        else if (Input.GetMouseButtonDown(0) && mcs.isTouchingSittable && (mcs.touchedSittable.name == "Seat" || mcs.touchedSittable.name == "ETChair") && mcs.touchedSittable.GetComponent<SeatNumber>().isBeingUsed)
        {
            currentObj = mcs.touchedSittable;
            bool weGood = false;
            foreach (Transform inmate in inmates)
            {
                if (Vector2.Distance(inmate.position, mcs.touchedSittable.transform.position) <= .01f && inmate.GetComponent<NPCCollectionData>().npcData.isSitting)
                {
                    currentInmate = inmate.gameObject;
                    weGood = true;
                    break;
                }
            }
            if (Vector2.Distance(player.position, mcs.touchedSittable.transform.position) <= 2.4f && weGood)
            {
                kickOffSeat = true;
            }
            if (!weGood)
            {
                mcs.touchedSittable.GetComponent<SeatNumber>().isBeingUsed = false;
                return;
            }
        }
        else if (Input.GetMouseButtonDown(0) && mcs.isTouchingNPC && mcs.touchedNPC.name.Contains("Inmate") && mcs.touchedNPC.GetComponent<NPCCollectionData>().npcData.isExercising)
        {
            currentInmate = mcs.touchedNPC;
            bool weGood = false;
            foreach (Transform equipment in equipments)
            {
                if (Vector2.Distance(equipment.position, mcs.touchedNPC.transform.position) <= .01f && equipment.GetComponent<EquipmentNumber>().isBeingUsed)
                {
                    currentObj = equipment.gameObject;
                    weGood = true;
                    break;
                }
            }
            if (Vector2.Distance(player.position, mcs.touchedNPC.transform.position) <= 2.4f && weGood)
            {
                kickOffEquipment = true;
            }
            if (!weGood)
            {
                mcs.touchedNPC.GetComponent<NPCCollectionData>().npcData.isExercising = false;
                return;
            }
        }
        else if (Input.GetMouseButtonDown(0) && mcs.isTouchingEquipment && mcs.touchedEquipment.GetComponent<EquipmentNumber>().isBeingUsed)
        {
            currentObj = mcs.touchedEquipment;
            bool weGood = false;
            foreach (Transform inmate in inmates)
            {
                if (Vector2.Distance(inmate.position, mcs.touchedEquipment.transform.position) <= .01f && inmate.GetComponent<NPCCollectionData>().npcData.isExercising)
                {
                    currentInmate = inmate.gameObject;
                    weGood = true;
                    break;
                }
            }
            if (Vector2.Distance(player.position, mcs.touchedEquipment.transform.position) <= 2.4f && weGood)
            {
                kickOffEquipment = true;
            }
            if (!weGood)
            {
                mcs.touchedEquipment.GetComponent<EquipmentNumber>().isBeingUsed = false;
                return;
            }
        }

        if (currentObj == null || currentInmate == null)
        {
            return;
        }

        if (kickOffSeat)
        {
            StartCoroutine(SeatWait(currentInmate, currentObj));
        }
        else if (kickOffEquipment)
        {
            StartCoroutine(EquipmentWait(currentInmate, currentObj));
        }
    }
    private IEnumerator SeatWait(GameObject currentInmate, GameObject currentObj)
    {
        StartCoroutine(currentInmate.GetComponent<NPCAI>().RerouteCanteen());
        yield return new WaitForEndOfFrame();
        currentObj.GetComponent<SeatNumber>().isBeingUsed = false;
        Debug.Log("Rerouting canteen");
        PSoundController.PlaySound("en_hit");
    }
    private IEnumerator EquipmentWait(GameObject currentInmate, GameObject currentObj)
    {
        StartCoroutine(currentInmate.GetComponent<NPCAI>().RerouteEquipment());
        yield return new WaitForEndOfFrame();
        currentObj.GetComponent<EquipmentNumber>().isBeingUsed = false;
        FixEquipmentBag(currentObj);
        Debug.Log("Rerouting Equipemtn");
        PSoundController.PlaySound("en_hit");
    }
    private void FixEquipmentBag(GameObject obj)
    {
        DataSender ds = DataSender.instance;
        if (obj.name == "PunchingMat")
        {
            obj.transform.Find("Bag").GetComponent<SpriteRenderer>().sprite = ds.PrisonObjectImages[234];
        }
        else if (obj.name == "SpeedBag")
        {
            obj.transform.Find("Bag").GetComponent<SpriteRenderer>().sprite = ds.PrisonObjectImages[258];
        }

    }
}
