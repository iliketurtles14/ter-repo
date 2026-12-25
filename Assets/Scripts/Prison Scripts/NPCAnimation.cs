using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Pathfinding;
using UnityEngine.Rendering;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine.UI;

public class NPCAnimation : MonoBehaviour
{
    public string xLookDir;
    public string yLookDir;
    public string lookDir;
    private int lookNum;
    private float xDif;
    private float yDif;
    private Vector2 oldPos;
    private Vector2 currentPos;
    public List<Sprite> bodyDirSprites;
    public List<Sprite> outfitDirSprites;
    private int whichCycle = 0;
    private NPCAI npcAIScript;
    public bool shouldUseNoLooks;
    public bool shouldUseHalfLooks; //look nums go up by 1 instead of 2
    private NPCCollectionData npcColData;

    public void OnEnable()
    {
        npcColData = GetComponent<NPCCollectionData>();
        oldPos = currentPos = transform.position;
        if (string.IsNullOrEmpty(lookDir))
        {
            lookDir = "down";
        }
        npcAIScript = GetComponent<NPCAI>();
        StartCoroutine(DirWait());
        StartCoroutine(AnimCycle());
    }
    public void OnDisable()
    {
        StopAllCoroutines();
    }

    public void Update()
    {
        //shouldUseHalfLooks = npcColData.npcData.isSleeping;
        
        transform.Find("Outfit").position = transform.position;
        
        if(lookDir != null)
        {
            if (shouldUseHalfLooks)
            {
                switch (lookDir)
                {
                    case "right": lookNum = 0; break;
                    case "up": lookNum = 1; break;
                    case "left": lookNum = 2; break;
                    case "down": lookNum = 3; break;
                }
            }
            else
            {
                switch (lookDir)
                {
                    case "right": lookNum = 0; break;
                    case "up": lookNum = 2; break;
                    case "left": lookNum = 4; break;
                    case "down": lookNum = 6; break;
                }
            }

            if (shouldUseNoLooks)
            {
                lookNum = 0;
            }

            try
            {
                GetComponent<SpriteRenderer>().sprite = bodyDirSprites[lookNum + whichCycle];
                transform.Find("Outfit").GetComponent<SpriteRenderer>().sprite = outfitDirSprites[lookNum + whichCycle];
            }
            catch { }
        }
    }
     
    public IEnumerator AnimCycle()
    {
        while (true)
        {
            whichCycle = 0;
            yield return new WaitForSeconds(.266f);
            whichCycle = 1;
            yield return new WaitForSeconds(.266f);
        }
    }
    public IEnumerator DirWait()
    {
        while (true)
        {
            oldPos = transform.position;
            yield return new WaitForSeconds(.05f); //apparantly this is 20hz or something idk the ai said so
            currentPos = transform.position;
            if(npcAIScript.dirToLook == "any")
            {
                DirGet();
            }
            else
            {
                lookDir = npcAIScript.dirToLook;
            }
        }
    }
    public void DirGet()
    {
        xDif = currentPos.x - oldPos.x;
        yDif = currentPos.y - oldPos.y;

        float threshold = 0.02f;

        // If movement is below threshold, keep current lookDir (don't force "down")
        if (Mathf.Abs(xDif) < threshold && Mathf.Abs(yDif) < threshold)
        {
            return;
        }

        // Prefer horizontal movement (right/left). Use vertical only if horizontal movement is below threshold.
        if (Mathf.Abs(xDif) >= threshold)
        {
            lookDir = xDif > 0 ? "right" : "left";
            return;
        }

        if (Mathf.Abs(yDif) >= threshold)
        {
            lookDir = yDif > 0 ? "up" : "down";
        }
    }
}
