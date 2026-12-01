using UnityEngine;
using UnityEditor;
using UnityEngine.AI;

public class Chompers : DisasterState
{
    public string name { get { return "Chomper"; } }
    private GameObject chomper;
    public void OnAwake()
    {
        chomper = PrefabUtility.InstantiatePrefab(DisasterManager.Instance.disasterMobs[0]) as GameObject;
        chomper.transform.position = new Vector3(-10.2f, 0.5f, -10.6f);
        chomper.name = "Chomper";
    }

    public void UpdateDisaster()
    {

    }

    public void EndDisaster()
    {
        Object.Destroy(chomper);
    }
}
