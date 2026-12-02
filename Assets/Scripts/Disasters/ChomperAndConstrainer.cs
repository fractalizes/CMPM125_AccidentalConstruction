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
        GameObject chmper = PrefabUtility.InstantiatePrefab(DisasterManager.Instance.disasterMobs[0]) as GameObject;
        chmper.transform.position = new Vector3(-10.2f, 0.5f, -10.6f);
        chmper.name = "Chomper";

        GameObject hugger = PrefabUtility.InstantiatePrefab(DisasterManager.Instance.disasterMobs[1]) as GameObject;
        hugger.transform.position = new Vector3(4f, 0.5f, -10.6f);
        hugger.name = "Constrainer";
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
                CoroutineManager.Instance.Spawn(DisasterManager.Instance.disasterMobs[0], new Vector3(-10.2f, 0.5f, -10.6f));
                break;
            case "Constrainer":
                CoroutineManager.Instance.Spawn(DisasterManager.Instance.disasterMobs[1], new Vector3(4f, 0.5f, -10.6f));
                break;
            default:
                break;
        }
    }
}
