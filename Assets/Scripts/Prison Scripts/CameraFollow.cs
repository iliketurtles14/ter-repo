using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CameraFollow : MonoBehaviour
{

    private Vector3 offset = new Vector3(0f, 0f, -10f);
    public	float smoothTime = 0.25f;
    private Vector3 velocity = Vector3.zero;

    public float minX = float.NegativeInfinity;
    public float maxX = float.PositiveInfinity;
    public float minY = float.NegativeInfinity;
    public float maxY = float.PositiveInfinity;
    public bool canFlip;

    private Transform target;
    private PauseController pc;
    private Image guiImage;
    private Transform ic;
    private bool hasFlipped = false;
    private void Start()
    {
        target = RootObjectCache.GetRoot("Player").transform;
        pc = RootObjectCache.GetRoot("ScriptObject").GetComponent<PauseController>();
        ic = RootObjectCache.GetRoot("InventoryCanvas").transform;
        guiImage = ic.Find("GUIPanel").GetComponent<Image>();
    }
    private void Update()
    {
        if (pc.isPaused)
        {
            return;
        }
        Vector3 targetPosition = target.position + offset;
        Vector3 smoothedPosition = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);

        float clampedX = Mathf.Clamp(smoothedPosition.x, minX, maxX);
        float clampedY = Mathf.Clamp(smoothedPosition.y, minY, maxY);

        transform.position = new Vector3(clampedX, clampedY, transform.position.z);

        if(transform.position.y <= minY && canFlip && !hasFlipped)
        {
            hasFlipped = true;
            FlipGUI();
        }
        else if(hasFlipped && transform.position.y > minY)
        {
            hasFlipped = false;
            UnflipGUI();
        }
    }
    private void FlipGUI()
    {
        Transform time = ic.Find("Time");
        Transform igt = ic.Find("IGT");
        Transform pausedIGT = ic.Find("PausedIGT");
        Transform selectionPanel = ic.Find("SelectionPanel");
        Transform playerIDButton = ic.Find("PlayerIDButton");
        Transform craftButton = ic.Find("CraftButton");
        Transform invHitBox = ic.Find("InventoryHitBox");
        Transform bell = ic.Find("Bell");
        List<Transform> thingsToFlip = new List<Transform>
        {
            time, igt, pausedIGT, playerIDButton, craftButton, invHitBox, bell
        };
        guiImage.sprite = Resources.Load<Sprite>("PrisonResources/UI Stuff/GUI Image Flipped");
        ic.Find("GUIPanel").GetComponent<GridLayoutGroup>().childAlignment = TextAnchor.UpperCenter;
        foreach(Transform thing in thingsToFlip)
        {
            thing.localPosition = new Vector3(thing.localPosition.x, thing.localPosition.y * -1, thing.localPosition.z);
        }
        selectionPanel.localPosition = new Vector3(selectionPanel.localPosition.x, selectionPanel.localPosition.y + 850, selectionPanel.localPosition.z);
    }
    private void UnflipGUI()
    {
        Transform time = ic.Find("Time");
        Transform igt = ic.Find("IGT");
        Transform pausedIGT = ic.Find("PausedIGT");
        Transform selectionPanel = ic.Find("SelectionPanel");
        Transform playerIDButton = ic.Find("PlayerIDButton");
        Transform craftButton = ic.Find("CraftButton");
        Transform invHitBox = ic.Find("InventoryHitBox");
        Transform bell = ic.Find("Bell");
        List<Transform> thingsToFlip = new List<Transform>
        {
            time, igt, pausedIGT, playerIDButton, craftButton, invHitBox, bell
        };
        guiImage.sprite = Resources.Load<Sprite>("PrisonResources/UI Stuff/GUI Image");
        ic.Find("GUIPanel").GetComponent<GridLayoutGroup>().childAlignment = TextAnchor.LowerCenter;
        foreach (Transform thing in thingsToFlip)
        {
            thing.localPosition = new Vector3(thing.localPosition.x, thing.localPosition.y * -1, thing.localPosition.z);
        }
        selectionPanel.localPosition = new Vector3(selectionPanel.localPosition.x, 0, selectionPanel.localPosition.z);
    }
}
