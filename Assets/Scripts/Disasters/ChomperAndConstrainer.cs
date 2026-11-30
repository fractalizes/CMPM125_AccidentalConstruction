using UnityEditor;
using UnityEngine;

public class ChomperAndConstrainer : DisasterState
{
    public string name { get { return "Chomper & Constrainer"; } }
    private GameObject chomper;
    private GameObject constrainer;
    public void OnAwake()
    {
        chomper = PrefabUtility.InstantiatePrefab(DisasterManager.Instance.disasterMobs[0]) as GameObject;
        chomper.transform.position = new Vector3(-10.2f, 0.5f, -10.6f);
        chomper.name = "Chomper";

        constrainer = PrefabUtility.InstantiatePrefab(DisasterManager.Instance.disasterMobs[1]) as GameObject;
        constrainer.transform.position = new Vector3(4f, 0.5f, -10.6f);
        constrainer.name = "Constrainer";
    }

    public void UpdateDisaster()
    {

    }

    public void EndDisaster()
    {
        Object.Destroy(chomper);
        Object.Destroy(constrainer);
    }
}
