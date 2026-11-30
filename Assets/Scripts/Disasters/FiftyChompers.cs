using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public class FiftyChompers : DisasterState
{
    public string name { get { return "50 Chompers"; } }
    private GameObject[] chompers = new GameObject[50];
    public void OnAwake()
    {
        for(int i=0; i< chompers.Length; i++)
            chompers[i] = CreateChomper();
    }

    public void UpdateDisaster()
    {

    }

    public void EndDisaster()
    {
        for (int i = 0; i < chompers.Length; i++)
            Object.Destroy(chompers[i]);
    }

    private GameObject CreateChomper()
    {
        GameObject chomper;
        chomper = PrefabUtility.InstantiatePrefab(DisasterManager.Instance.disasterMobs[0]) as GameObject;
        chomper.transform.position = new Vector3(-10.2f, 0.5f, -10.6f);
        chomper.name = "Chomper";

        return chomper;
    }
}
