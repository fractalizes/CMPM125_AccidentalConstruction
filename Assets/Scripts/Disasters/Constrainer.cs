using System.Runtime.InteropServices.WindowsRuntime;
using UnityEditor;
using UnityEngine;

public class ConstrainerDisaster : DisasterState
{
    public string name { get { return "Constrainer"; } }
    private GameObject constrainer;
    public void OnAwake()
    {
        constrainer = PrefabUtility.InstantiatePrefab(DisasterManager.Instance.disasterMobs[1]) as GameObject;
        constrainer.transform.position = new Vector3(-10.2f, 0.5f, -10.6f);
        constrainer.name = "Constrainer";
    }

    public void UpdateDisaster()
    {

    }

    public void EndDisaster()
    {
        Object.Destroy(constrainer);
    }
}
