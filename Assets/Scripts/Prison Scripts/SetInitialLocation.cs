using System.Collections;
using System.IO;
using UnityEngine;

public class SetInitialLocation : MonoBehaviour
{
    private Transform player;
    private Transform tiles;
    private Sittables sittablesScript;
    private VitalController vitalScript;
    private Transform mc;
    private void Start()
    {
        player = RootObjectCache.GetRoot("Player").transform;
        tiles = RootObjectCache.GetRoot("Tiles").transform;
        sittablesScript = GetComponent<Sittables>();
        vitalScript = player.GetComponent<VitalController>();
        mc = RootObjectCache.GetRoot("MenuCanvas").transform;

        if (!File.Exists(Path.Combine(Application.streamingAssetsPath, "Saves", "Save" + DataSender.instance.currentSave.ToString() + ".ini")))
        {
            StartCoroutine(StartWait());
        }
    }
    private IEnumerator StartWait()
    {
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame(); //there are six waitforframes here because we also wait for the outfit to be set in SetInitialOutfits.cs

        StartCoroutine(SetLocation());
    }
    private IEnumerator SetLocation()
    {
        //get bed location
        Vector3 bedLocation = Vector3.zero;

        bool isHori = false;
        foreach(Transform obj in tiles.Find("GroundObjects"))
        {
            if(obj.name == "PlayerBedVertical" || obj.name == "PlayerBedHorizontal")
            {
                bedLocation = obj.position;
                sittablesScript.sittable = obj.gameObject;
                if(obj.name == "PlayerBedHorizontal")
                {
                    isHori = true;
                }
                break;
            }
        }
        if(bedLocation == Vector3.zero)
        {
            yield break;
        }
        sittablesScript.sittable.GetComponent<BoxCollider2D>().enabled = false;
        player.GetComponent<PlayerCtrl>().enabled = false;
        yield return new WaitForFixedUpdate();
        if(NPCSave.instance.playerCharacter != 1)
        {
            player.position = bedLocation + new Vector3(0, .4f); //offset for beds. this is in Sittables.cs
        }
        else
        {
            player.position = bedLocation + new Vector3(0, .35f); //offset for beds. this is in Sittables.cs
        }
        if (isHori)
        {
            player.position = bedLocation + new Vector3(-.3f, .1f);
        }
        sittablesScript.onSittable = true;
        sittablesScript.onBed = true;

        //stuff pulled from Sittables.cs
        BodyController bc = player.GetComponent<BodyController>();
        OutfitController oc = player.GetComponent<OutfitController>();

        vitalScript.energyRate = 1;
        vitalScript.energyRateAmount = 2;
        player.GetComponent<PlayerAnimation>().enabled = false;
        if (isHori)
        {
            player.GetComponent<SpriteRenderer>().sprite = bc.characterDict[bc.character][0][2];
            player.transform.Find("Outfit").GetComponent<SpriteRenderer>().sprite = oc.outfitDict[oc.outfit][0][2];
        }
        else
        {
            player.GetComponent<SpriteRenderer>().sprite = bc.characterDict[bc.character][0][1];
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
    }
}
