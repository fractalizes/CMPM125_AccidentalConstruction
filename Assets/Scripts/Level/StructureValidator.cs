using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;

public class StructureValidator : MonoBehaviour
{
    [SerializeField] private Transform structCheckPoint;
    private GameObject currentTemplate;
    private List<Vector3Int> targetCells = new List<Vector3Int>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Awake()
    {
        GameEvents.StructureChosen += ShowStructure;
    }

    private void OnDestroy()
    {
        GameEvents.StructureChosen -= ShowStructure;
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void ShowStructure(structurePattern structure)
    {
        if (currentTemplate != null)
        {
            Destroy(currentTemplate);
        }

        Transform checkerSpawn = structCheckPoint.transform;
        currentTemplate = Instantiate(structure.prefab, checkerSpawn.position, checkerSpawn.rotation, checkerSpawn); // ava - same spawn as before, but now we remember it
        DisableCollision(currentTemplate);

        // write down the grid cell of every cube in the outline
        targetCells.Clear();
        foreach (Transform child in currentTemplate.transform)
        {
            child.gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");
            child.GetComponent<BoxCollider>().enabled = false;
        }
        Debug.Log("Target cells this round: " + string.Join(", ", targetCells));

    }

    //helper function
    private void DisableCollision(GameObject obj)
    {
        foreach (Transform child in obj.transform)
        {
            child.gameObject.layer = LayerMask.NameToLayer("Ignore Raycast"); //player ignores collisions with this layer
            //child.gameObject.GetComponent<MeshRenderer>().enabled = false; //make invisible
            child.GetComponent<BoxCollider>().isTrigger = true;
            child.AddComponent<BlockTrigger>(); //add OnTrigger function
        }
    }
    //is a block at this position in a correct spot?
    public bool IsCorrectCell(Vector3 blockPosition)
    {
        Vector3Int blockCell = Vector3Int.RoundToInt(blockPosition); //which grid cell the block sits in
        return targetCells.Contains(blockCell); // true if that cell is part of the structure, false if not
    }
}
