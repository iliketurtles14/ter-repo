using System;
using UnityEngine;

public class HighlightGrid : MonoBehaviour
{
    public GameObject highlight;
    private RuntimeGrid grid;
    public ObjectSelect objectSelectScript;
    public ObjectPlacer objectPlacerScript;
    public MouseCollisionOnMap mcs;
    private void Awake()
    {
        grid = GetComponent<RuntimeGrid>();
    }

    private void Update()
    {
        float cellSize = grid.cellSize; // Should be 1.6f
        int columns = grid.sizeX;
        int rows = grid.sizeY;
        Vector3 offset = new Vector3(-0.8f, -0.8f, 0f);

        // Convert mouse position to world, then to grid-local coordinates
        Vector2 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition) - offset;

        // Calculate grid indices (do NOT clamp yet)
        int gridX = Mathf.FloorToInt(mouseWorld.x / cellSize);
        int gridY = Mathf.FloorToInt(mouseWorld.y / cellSize);

        // Check if mouse is inside the grid bounds
        if (gridX < 0 || gridX >= columns || gridY < 0 || gridY >= rows)
        {
            HighlightSquare(new Vector2(9999f, 9999f));
            return;
        }

        // Calculate the world position of the cell center
        Vector2 cellWorldPos = new Vector2(
            gridX * cellSize + cellSize / 2f,
            gridY * cellSize + cellSize / 2f
        ) + new Vector2(-0.8f, -0.8f);

        HighlightSquare(cellWorldPos);
        if (objectSelectScript.hasSelected && !objectPlacerScript.inDeleteMode)
        {
            RectTransform rt = objectSelectScript.selectedObj.GetComponent<RectTransform>();
            Vector2 worldSize = rt.sizeDelta / 50.0f;
            Vector3 bottomLeft = new Vector3(
                highlight.transform.position.x + worldSize.x / 2f,
                highlight.transform.position.y + worldSize.y / 2f,
                0.0f
            ) - new Vector3(.9f, .9f, 0f);

            if(objectSelectScript.hasSelectedSpecial)
            {
                bottomLeft += new Vector3(.1f, .1f, 0f);
            }

            if (objectSelectScript.hasSelectedETPlaque)
            {
                bottomLeft += new Vector3(.5f, .3f, 0f);
            }

            if (objectSelectScript.hasSelectedVertToilet)
            {
                bottomLeft += new Vector3(0, .4f, 0);
            }

            HighlightSquare(bottomLeft);
        }

        if (mcs.isTouchingBlack)
        {
            HighlightSquare(new Vector2(9999, 9999));
        }
    }

    private void HighlightSquare(Vector2 pos)
    {
        highlight.transform.position = pos;
    }
}