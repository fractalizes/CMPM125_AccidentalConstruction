using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class StructureValidator : MonoBehaviour
{
    [SerializeField] private Transform structCheckPoint;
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
        Transform checkerSpawn = structCheckPoint.transform;
        GameObject templateOutline = Instantiate(structure.prefab, checkerSpawn.position, checkerSpawn.rotation, checkerSpawn); //this line is to spawn the template outline to fill in -Branson
        DisableCollision(templateOutline);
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
}
