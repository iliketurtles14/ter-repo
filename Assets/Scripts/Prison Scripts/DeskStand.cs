using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;
using Unity.VisualScripting;
using System;

public class DeskStand : MonoBehaviour
{
    private DeskPickUp deskPickUpScript;
    private GameObject player;
    private GameObject inventoryCanvas;
    private Transform tiles;
    public bool hasClimbed;
    public bool isClimbing;
    public bool hasJumped;
    public bool isPickedUp;
    public GameObject[] desks;
    public List<GameObject> stepladders = new List<GameObject>();
    private Vector2 colliderOffset = new Vector2();
    private Vector3 playerOffset = new Vector3();
    public bool shouldStepOff = true;
    public HPAChecker HPAScript;
    private bool desksAreLoaded;
    private List<GameObject> tables = new List<GameObject>();
    private PauseController pc;
    public List<GameObject> climbables = new List<GameObject>(); //for VentClimb.cs
    private void Start()
    {
        StartCoroutine(StartWait());
        deskPickUpScript = RootObjectCache.GetRoot("MenuCanvas").transform.Find("DeskMenuPanel").GetComponent<DeskPickUp>();
        player = RootObjectCache.GetRoot("Player");
        inventoryCanvas = RootObjectCache.GetRoot("InventoryCanvas");
        tiles = RootObjectCache.GetRoot("Tiles").transform;
        HPAScript = player.GetComponent<HPAChecker>();
        pc = RootObjectCache.GetRoot("ScriptObject").GetComponent<PauseController>();

        colliderOffset.y = -.05f;
        colliderOffset.x = 0;
        playerOffset.y = .5f;
        playerOffset.x = 0;
        playerOffset.z = 0;
    }
    private IEnumerator StartWait()
    {
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();

        desks = GameObject.FindGameObjectsWithTag("Desk");
        foreach(Transform obj in tiles.Find("GroundObjects"))
        {
            if (obj.CompareTag("Table"))
            {
                tables.Add(obj.gameObject);
            }
            else if (obj.CompareTag("FoodTable"))
            {
                tables.Add(obj.gameObject);
            }
        }
        desksAreLoaded = true;
    }
    private void Update()
    {
        if (!desksAreLoaded)
        {
            return;
        }

        stepladders.Clear();
        foreach(Transform obj in tiles.Find("GroundObjects"))
        {
            if(obj.name == "Stepladder")
            {
                stepladders.Add(obj.gameObject);
            }
        }

        climbables.Clear();
        foreach(GameObject desk in desks)
        {
            climbables.Add(desk);
        }
        foreach(GameObject sl in stepladders)
        {
            climbables.Add(sl);
        }
        foreach(GameObject table in tables)
        {
            climbables.Add(table);
        }

        if (hasClimbed)
        {
            foreach(GameObject sl in stepladders)
            {
                sl.GetComponent<BoxCollider2D>().isTrigger = true;
            }
        }
        
        if (!HPAScript.isBusy && !hasClimbed && !isClimbing && !isPickedUp && !pc.isPaused)
        {
            foreach (GameObject desk in desks)
            {
                if (player.GetComponent<CapsuleCollider2D>().IsTouching(desk.transform.Find("ClimbingArea").GetComponent<BoxCollider2D>()) && Input.GetKeyDown(KeyCode.F))
                {
                    isClimbing = true;
                    StartCoroutine(ClimbDesk(desk));
                    break;
                }
            }
            if (!isClimbing)
            {
                foreach (GameObject sl in stepladders)
                {
                    if (player.GetComponent<CapsuleCollider2D>().IsTouching(sl.transform.Find("ClimbingArea").GetComponent<BoxCollider2D>()) && Input.GetKeyDown(KeyCode.F))
                    {
                        isClimbing = true;
                        StartCoroutine(ClimbDesk(sl));
                        break;
                    }
                }
            }
            if (!isClimbing)
            {
                foreach(GameObject table in tables)
                {
                    if (player.GetComponent<CapsuleCollider2D>().IsTouching(table.transform.Find("ClimbingArea").GetComponent<BoxCollider2D>()) && Input.GetKeyDown(KeyCode.F))
                    {
                        isClimbing = true;
                        StartCoroutine(ClimbDesk(table));
                        break;
                    }
                }
            }
        }
        else if (hasClimbed && !isClimbing && shouldStepOff)
        {
            bool isOnADesk = false;
            foreach(GameObject desk in desks)
            {
                if (player.GetComponent<CapsuleCollider2D>().IsTouching(desk.GetComponent<BoxCollider2D>()))
                {
                    isOnADesk = true;
                    break;
                }
            }
            if (!isOnADesk)
            {
                foreach(GameObject sl in stepladders)
                {
                    if (player.GetComponent<CapsuleCollider2D>().IsTouching(sl.GetComponent<BoxCollider2D>()))
                    {
                        isOnADesk = true;
                        break;
                    }
                }
            }
            if (!isOnADesk)
            {
                foreach(GameObject table in tables)
                {
                    if (player.GetComponent<CapsuleCollider2D>().IsTouching(table.GetComponent<BoxCollider2D>()))
                    {
                        isOnADesk = true;
                        break;
                    }
                }
            }
            if (!isOnADesk)
            {
                hasClimbed = false;
                hasJumped = false;
                StepOffDesk();
            }
        }
    }
    private IEnumerator ClimbDesk(GameObject desk)
    {
        HPAScript.isBusy = true;

        player.GetComponent<PlayerCtrl>().enabled = false;
        player.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeAll;
        yield return new WaitForFixedUpdate();
        foreach (GameObject aDesk in desks)
        {
            aDesk.GetComponent<BoxCollider2D>().isTrigger = true;
        }
        foreach(GameObject sl in stepladders)
        {
            sl.GetComponent<BoxCollider2D>().isTrigger = true;
        }
        foreach(GameObject table in tables)
        {
            table.GetComponent<BoxCollider2D>().isTrigger = true;
        }
        Vector3 deskVector = desk.transform.position;
        float speed = 5f;
        Vector3 direction = ((deskVector) - player.transform.position).normalized;
        while(Vector3.Distance(player.transform.position, deskVector + playerOffset) > 0.1f)//move player
        {
            player.transform.position += speed * Time.deltaTime * direction;

            //little offset to show that the player is on the desk
            if (player.transform.Find("MidBox").GetComponent<BoxCollider2D>().IsTouching(desk.GetComponent<BoxCollider2D>()) && !hasJumped)
            {
                hasJumped = true;

                player.GetComponent<CapsuleCollider2D>().offset += colliderOffset;
                player.transform.position += playerOffset;
                ShowVents();
            }

            yield return null;
        }
        player.transform.position = deskVector + playerOffset;
        player.GetComponent<PlayerCtrl>().enabled = true;
        player.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeRotation;
        isClimbing = false;
        hasClimbed = true;
        HPAScript.isBusy = false;

        int uiLayer = LayerMask.NameToLayer("UI");
        int ventCoverLayer = LayerMask.NameToLayer("VentCovers");
        Physics2D.IgnoreLayerCollision(uiLayer, ventCoverLayer, false);
    }
    public void StepOffDesk()
    {
        player.GetComponent<CapsuleCollider2D>().offset -= colliderOffset;
        player.GetComponent<Transform>().position -= playerOffset;

        HideVents();

        foreach(GameObject sl in stepladders)
        {
            sl.GetComponent<BoxCollider2D>().isTrigger = false;
        }
        foreach (GameObject aDesk in desks)
        {
            aDesk.GetComponent<BoxCollider2D>().isTrigger = false;
        }
        foreach(GameObject table in tables)
        {
            table.GetComponent<BoxCollider2D>().isTrigger = false;
        }
        int uiLayer = LayerMask.NameToLayer("UI");
        int ventCoverLayer = LayerMask.NameToLayer("VentCovers");
        Physics2D.IgnoreLayerCollision(uiLayer, ventCoverLayer, true);
    }
    public void ShowVents()
    {
        tiles.Find("Backdrop").GetComponent<SpriteRenderer>().enabled = true; //enable backdrop
        Color aColor = tiles.Find("Backdrop").GetComponent<SpriteRenderer>().color;
        aColor.a = 170f / 256f;
        tiles.Find("Backdrop").GetComponent<SpriteRenderer>().color = aColor;
        tiles.Find("VentTiles").gameObject.SetActive(true);
        tiles.Find("VentTopTiles").gameObject.SetActive(true);
        tiles.Find("VentObjects").gameObject.SetActive(true); //enable vent objects

        SpriteRenderer ventTilesSpriteRenderer = tiles.Find("VentTiles").GetComponent<SpriteRenderer>();
        SpriteRenderer[] ventObjectSpriteRenderers = tiles.Find("VentObjects").GetComponentsInChildren<SpriteRenderer>();
        ventTilesSpriteRenderer.color = new Color(ventTilesSpriteRenderer.color.r, ventTilesSpriteRenderer.color.g, ventTilesSpriteRenderer.color.b, .75f);
        foreach (SpriteRenderer sr in ventObjectSpriteRenderers)
        {
            aColor = sr.color;
            aColor.a = .75f;
            sr.color = aColor;
        }
        SpriteRenderer ventTopTilesSpriteRenderer = tiles.Find("VentTopTiles").GetComponent<SpriteRenderer>();
        ventTilesSpriteRenderer.color = new Color(ventTopTilesSpriteRenderer.color.r, ventTopTilesSpriteRenderer.color.g, ventTopTilesSpriteRenderer.color.b, .75f);
    }
    private void HideVents()
    {
        tiles.Find("Backdrop").GetComponent<SpriteRenderer>().enabled = false; //diable backdrop
        tiles.Find("VentObjects").gameObject.SetActive(false); //disable vent objects
        tiles.Find("VentTiles").gameObject.SetActive(false); //disable vent tiles
        tiles.Find("VentTopTiles").gameObject.SetActive(false); //disable vent tiles

        SpriteRenderer ventTilesSpriteRenderer = tiles.Find("VentTiles").GetComponent<SpriteRenderer>();
        SpriteRenderer[] ventObjectSpriteRenderers = tiles.Find("VentObjects").GetComponentsInChildren<SpriteRenderer>();
        ventTilesSpriteRenderer.color = new Color(ventTilesSpriteRenderer.color.r, ventTilesSpriteRenderer.color.g, ventTilesSpriteRenderer.color.b, 1);
        foreach (SpriteRenderer sr in ventObjectSpriteRenderers)
        {
            Color aColor = sr.color;
            aColor.a = 1;
            sr.color = aColor;
        }
        SpriteRenderer ventTopTilesSpriteRenderer = tiles.Find("VentTopTiles").GetComponent<SpriteRenderer>();
        ventTilesSpriteRenderer.color = new Color(ventTopTilesSpriteRenderer.color.r, ventTopTilesSpriteRenderer.color.g, ventTopTilesSpriteRenderer.color.b, 1);
    }
}
