using System.Collections;
//using UnityEditor;
using UnityEngine;

public class ConstrainerDisaster : EnemySpawnRoutines, DisasterState
{
    public string name { get { return "Constrainer"; } }
    private GameObject constrainer;
    public void OnAwake()
    {
        GameEvents.OnMobKilled += SpawnNew;
        constrainer = Object.Instantiate(DisasterManager.Instance.disasterMobs[1]);// build safe
        constrainer.transform.position = new Vector3(-10.2f, 0.5f, -10.6f);
        constrainer.name = "Constrainer";
    }

    public void UpdateDisaster()
    {
        
    }

    public void EndDisaster()
    {
        GameEvents.OnMobKilled -= SpawnNew;
        CoroutineManager.Instance.Stop();
        Object.Destroy(constrainer);
    }

    protected override IEnumerator ISpawnNew(string name)
    {
        yield return new WaitForSeconds(10f);
        constrainer = CoroutineManager.Instance.Spawn(DisasterManager.Instance.disasterMobs[1], new Vector3(-10.2f, 0.5f, -10.6f));
    }
}
