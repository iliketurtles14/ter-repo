using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShowerEnergySet : MonoBehaviour
{
    private List<Showers> showers = new List<Showers>();
    private Transform tiles;
    private bool ready = false;
    private bool inShower;
    private Transform player;
    private VitalController vitalScript;
    private void Start()
    {
        tiles = RootObjectCache.GetRoot("Tiles").transform;
        player = RootObjectCache.GetRoot("Player").transform;
        vitalScript = player.GetComponent<VitalController>();
        StartCoroutine(StartWait());
    }
    private IEnumerator StartWait()
    {
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        foreach(Transform obj in tiles.Find("GroundObjects"))
        {
            if(obj.name == "InmateShower")
            {
                showers.Add(obj.GetComponent<Showers>());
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

        inShower = false;
        foreach(Showers shower in showers)
        {
            if (shower.playerIsInShower)
            {
                inShower = true;
                break;
            }
        }

        if (inShower)
        {
            player.Find("Outfit").GetComponent<SpriteRenderer>().enabled = false;
            vitalScript.energyRate = 1;
            vitalScript.energyRateAmount = 5;
        }
        else
        {
            if (player.GetComponent<OutfitController>().currentOutfitID != -1)
            {
                player.Find("Outfit").GetComponent<SpriteRenderer>().enabled = true;
            }
            if (vitalScript.energyRateAmount == 5)
            {
                vitalScript.energyRate = 5;
                vitalScript.energyRateAmount = 1;
            }
        }
    }
}
