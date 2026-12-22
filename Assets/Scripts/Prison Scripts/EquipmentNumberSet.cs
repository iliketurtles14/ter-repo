using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EquipmentNumberSet : MonoBehaviour
{
    private Transform tiles;
    private void Start()
    {
        tiles = RootObjectCache.GetRoot("Tiles").transform;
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

        SetEquipmentNumbers();
    }
    private void SetEquipmentNumbers()
    {
        int i = 1;
        foreach(Transform equipment in tiles.Find("GroundObjects"))
        {
            if (equipment.gameObject.CompareTag("Equipment") && IsInGymZone(equipment))
            {
                equipment.GetComponent<EquipmentNumber>().equipmentNumber = i;
                equipment.GetComponent<EquipmentNumber>().isValidEquipment = true;
                i++;
            }
        }
    }
    private bool IsInGymZone(Transform equipment)
    {
        BoxCollider2D bc = equipment.GetComponent<BoxCollider2D>();
        List<Collider2D> hitCols = new List<Collider2D>();
        ContactFilter2D filter = ContactFilter2D.noFilter;

        bc.Overlap(filter, hitCols);
        bool isHit = false;
        foreach (Collider2D col in hitCols)
        {
            if (col.gameObject.name == "Gym")
            {
                isHit = true;
                break;
            }
        }
        return isHit;
    }
}
