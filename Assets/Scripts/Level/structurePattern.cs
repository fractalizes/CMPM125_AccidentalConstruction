using System.Collections.Generic;
using UnityEngine;

//for grid, whole num positions
[CreateAssetMenu(fileName = "Structure_", menuName = "Game/Structure Pattern")]
public class structurePattern : ScriptableObject
{
    public string displayName = "new struct.";
    public GameObject prefab;
    public List<Vector3Int> cells = new List<Vector3Int>();
    public int BlockCount => cells.Count;

    //get{
  //  [ContextMenu("Bake from prefab")]
    private void OnValidate()
    {
        if (prefab != null)
        {
            BakeFromPrefab();
        }
    }

    [ContextMenu("Bake from prefab")]
    private void BakeFromPrefab()
    {
        cells.Clear();
        foreach (Transform child in prefab.transform)
        {
            Vector3 position = child.localPosition;
            //no float errors here
            int cellX = Mathf.RoundToInt(position.x);
            int cellY = Mathf.RoundToInt(position.y);
            int cellZ = Mathf.RoundToInt(position.z);
            Vector3Int cell = new Vector3Int(cellX, cellY, cellZ);



            float distanceFromGrid = Vector3.Distance(position, cell);

            //add cell
            cells.Add(cell);
        }
        Startcellszero();
        //this if endif mark dirty scriptable objects and save to assets
#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }

    private void Startcellszero()
    {
        // do nothing if no cells
        if (cells.Count == 0)
        {
            return;
        }
        int smallestX = cells[0].x;
        int smallestY = cells[0].y;
        int smallestZ = cells[0].z;

        foreach (Vector3Int cell in cells)
        {
            if (cell.x < smallestX) { smallestX = cell.x; }
            if (cell.y < smallestY) { smallestY = cell.y; }
            if (cell.z < smallestZ) { smallestZ = cell.z; }
        }

        Vector3Int smallestCorner = new Vector3Int(smallestX, smallestY, smallestZ);

        for (int i = 0; i < cells.Count; i++)
        {
            Vector3Int oldCell = cells[i];
            Vector3Int newCell = oldCell - smallestCorner;
            cells[i] = newCell;
        }
    }
}