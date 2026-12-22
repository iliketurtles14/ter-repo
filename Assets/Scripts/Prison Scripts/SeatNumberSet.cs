using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SeatNumberSet : MonoBehaviour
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

        SetSeatNumbers();
    }
    private void SetSeatNumbers()
    {
        int i = 1;
        foreach(Transform seat in tiles.Find("GroundObjects"))
        {
            if((seat.name == "Seat" || seat.name == "ETChair") && IsInCanteenZone(seat))
            {
                seat.GetComponent<SeatNumber>().seatNumber = i;
                seat.GetComponent<SeatNumber>().isValidSeat = true;
                i++;
            }
        }
    }
    private bool IsInCanteenZone(Transform seat)
    {
        BoxCollider2D bc = seat.GetComponent<BoxCollider2D>();
        List<Collider2D> hitCols = new List<Collider2D>();
        ContactFilter2D filter = ContactFilter2D.noFilter;

        bc.Overlap(filter, hitCols);
        bool isHit = false;
        foreach(Collider2D col in hitCols)
        {
            if(col.gameObject.name == "Canteen")
            {
                isHit = true;
                break;
            }
        }
        return isHit;
    }
}
