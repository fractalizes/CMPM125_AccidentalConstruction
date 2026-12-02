using UnityEngine;
using UnityEditor;
using UnityEngine.AI;
using System.Collections;

public class Chompers : EnemySpawnRoutines, DisasterState
{
    public string name { get { return "Chomper"; } }
    private GameObject chomper;
    public void OnAwake()
    {
        GameEvents.OnMobKilled += SpawnNew;
        chomper = PrefabUtility.InstantiatePrefab(DisasterManager.Instance.disasterMobs[0]) as GameObject;
        chomper.transform.position = new Vector3(-10.2f, 0.5f, -10.6f);
        chomper.name = "Chomper";
    }

    public void UpdateDisaster()
    {

    }

    public void EndDisaster()
    {
        GameEvents.OnMobKilled -= SpawnNew;
        CoroutineManager.Instance.Stop();
        Object.Destroy(chomper);
    }

    protected override IEnumerator ISpawnNew(string name)
    {
        yield return new WaitForSeconds(10f);
        chomper = CoroutineManager.Instance.Spawn(DisasterManager.Instance.disasterMobs[0], new Vector3(-10.2f, 0.5f, -10.6f));
    }
}
