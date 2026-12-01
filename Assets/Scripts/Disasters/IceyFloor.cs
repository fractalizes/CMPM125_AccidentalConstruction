using UnityEngine;

public class IceyFloor : DisasterState
{
    public string name {  get { return "Icey Floor"; } }
    private GameObject platform;
    public void OnAwake()
    {
        MovementManager.Instance.PlayerController.ChangeMovement(true);
        platform = GameObject.Find("BuildZone");
        platform.GetComponent<MeshRenderer>().material = DisasterManager.Instance.disasterMaterials[1];
    }

    public void UpdateDisaster()
    {
        
    }

    public void EndDisaster()
    {
        MovementManager.Instance.PlayerController.ChangeMovement(false);
        platform.GetComponent<MeshRenderer>().material = DisasterManager.Instance.disasterMaterials[0];
    }
}
