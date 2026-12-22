using UnityEngine;
using UnityEngine.UI;

public class ETPlaque : MonoBehaviour //completely forgot to implement ts omggggg
{
    private MouseCollisionOnItems mcs;
    private Transform player;
    private bool menuIsOpen;
    private Transform mc;
    private PauseController pc;
    private void Start()
    {
        player = RootObjectCache.GetRoot("Player").transform;
        Transform so = RootObjectCache.GetRoot("ScriptObject").transform;
        mcs = RootObjectCache.GetRoot("InventoryCanvas").transform.Find("MouseOverlay").GetComponent<MouseCollisionOnItems>();
        mc = RootObjectCache.GetRoot("MenuCanvas").transform;
        pc = so.GetComponent<PauseController>();
        Close();
    }
    private void Update()
    {
        if (menuIsOpen && !mcs.isTouchingInvSlot && !mcs.isTouchingButton && !mcs.isTouchingExtra && !mcs.isTouchingIDPanel && Input.GetMouseButtonDown(0))
        {
            PSoundController.PlaySound("close");
            Close();
        }
        if (Input.GetMouseButtonDown(0) && mcs.isTouchingETPlaque)
        {
            if(Vector2.Distance(player.position, mcs.touchedETPlaque.transform.position) > 2.4f)
            {
                return;
            }
            Open();
        }
    }
    private void Open()
    {
        menuIsOpen = true;
        PSoundController.PlaySound("open");
        mc.Find("Black").GetComponent<Image>().enabled = true;
        GetComponent<Image>().enabled = true;
        GetComponent<BoxCollider2D>().enabled = true;
        transform.Find("Text").gameObject.SetActive(true);
        pc.Pause(true);
    }
    private void Close()
    {
        menuIsOpen = false;
        mc.Find("Black").GetComponent<Image>().enabled = false;
        GetComponent<Image>().enabled = false;
        GetComponent<BoxCollider2D>().enabled = false;
        transform.Find("Text").gameObject.SetActive(false);
        pc.Unpause();
    }
}
