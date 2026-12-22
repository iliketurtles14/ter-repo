using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ObjectSelect : MonoBehaviour
{
    public MouseCollisionOnMap mcs;
    public GameObject selectedObj;
    public bool hasSelected;
    public Material outlineMat;
    public Material unlitMat;
    public GameObject highlight;
    public bool hasSelectedSpecial;
    public bool hasSelectedETPlaque;
    public TextMeshProUGUI selectedTMP;

    private void Update()
    {
        string currentPanel = GetComponent<PanelSelect>().currentPanel;
        
        if(currentPanel == "ObjectsPanel" && mcs.isTouchingObject && Input.GetMouseButtonDown(0))
        {
            if(selectedObj != null) 
            {
                selectedObj.GetComponent<Image>().material = unlitMat;
            }
            SelectObject(mcs.touchedObject);
        }

        if(currentPanel != "ObjectsPanel" && hasSelected)
        {
            DeselectObject();
        }

        if(hasSelected && selectedObj != null)
        {
            selectedTMP.text = selectedObj.name;
        }
        else
        {
            selectedTMP.text = "";
        }
    }
    public void SelectObject(GameObject obj)
    {
        obj.GetComponent<Image>().material = outlineMat;
        selectedObj = obj;
        hasSelected = true;

        highlight.SetActive(true);
        highlight.GetComponent<SpriteRenderer>().size = obj.GetComponent<BoxCollider2D>().size / new Vector2(50f, 50f);
        highlight.GetComponent<BoxCollider2D>().size = obj.GetComponent<BoxCollider2D>().size / new Vector2(50f, 50f) - new Vector2(.1f, .1f);

        if (obj.name == "GuardCanteen" || obj.name == "GuardRollcall" || obj.name == "GuardGym" ||
            obj.name == "GuardShower" || obj.name == "GuardWaypoint" || obj.name == "InmateRollcall" ||
            obj.name == "InmateCanteen" || obj.name == "InmateWaypoint" || obj.name == "InmateShower" ||
            obj.name.StartsWith("Jeep") || obj.name == "JobWaypoint" || obj.name == "MedicWaypoint" ||
            obj.name == "Mines" || obj.name == "NPCSpawnpoint" || obj.name == "Spotlight" || obj.name == "Light" ||
            obj.name == "Raft" || obj.name == "InmateSet" || obj.name == "GuardSet")
        {
            hasSelectedSpecial = true;
        }
        else
        {
            hasSelectedSpecial = false;
        }

        if(obj.name == "ETStatuePlaque")
        {
            hasSelectedETPlaque = true;
        }
        else
        {
            hasSelectedETPlaque = false;
        }
    }
    public void DeselectObject()
    {
        selectedObj.GetComponent<Image>().material = unlitMat;
        selectedObj = null;
        hasSelected = false;

        highlight.SetActive(false);
    }
}
