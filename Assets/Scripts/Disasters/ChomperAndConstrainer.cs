using System.Collections;
using UnityEditor;
using UnityEngine;

public class ChomperAndConstrainer : EnemySpawnRoutines, DisasterState
{
    public string name { get { return "Chomper & Constrainer"; } }
    private GameObject chomper;
    private GameObject constrainer;
    public void OnAwake()
    {
        GameEvents.OnMobKilled += SpawnNew;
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
        GameEvents.OnMobKilled -= SpawnNew;
        CoroutineManager.Instance.Stop();
        Object.Destroy(chomper);
        Object.Destroy(constrainer);
    }

    protected override IEnumerator ISpawnNew(string name)
    {
        yield return new WaitForSeconds(10f);
        switch(name)
        {
            case "Chomper":
                chomper = CoroutineManager.Instance.Spawn(DisasterManager.Instance.disasterMobs[0], new Vector3(-10.2f, 0.5f, -10.6f));
                break;
            case "Constrainer":
                constrainer = CoroutineManager.Instance.Spawn(DisasterManager.Instance.disasterMobs[1], new Vector3(4f, 0.5f, -10.6f));
                break;
            default:
                break;
        }
    }
}
