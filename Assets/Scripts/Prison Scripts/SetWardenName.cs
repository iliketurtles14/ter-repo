using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetWardenName : MonoBehaviour
{
    private Map currentMap;
    private List<string> wardenNames = new List<string>
    {
        "Dean Hall", "Monkey Alan", "Alberto Valero", "Craig Monkford", "Patrick Garratt", "Chinsworth", "Stuart Foot", "Jim Sterling", "Geoff Lamp", "Paul Soares Jr.", "Davis", "Isaac", "Sparrow"
    };
    private void Start()
    {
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
        string randWardName = wardenNames[UnityEngine.Random.Range(0, wardenNames.Count)];
        if (currentMap.warden.Contains("$warden"))
        {
            currentMap.warden = currentMap.warden.Replace("$warden", randWardName);
        }
        if (currentMap.wardenName.Contains("$warden"))
        {
            currentMap.wardenName = currentMap.wardenName.Replace("$warden", randWardName);
        }
    }
}
