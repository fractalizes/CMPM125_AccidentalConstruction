using System.Collections;
using System.Linq;
//using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public class FiftyChompers : EnemySpawnRoutines, DisasterState
{
    public string name { get { return "50 Chompers"; } }
    private GameObject[] chompers = new GameObject[50];
    public void OnAwake()
    {
        GameEvents.OnMobKilled += SpawnNew;
        for(int i=0; i< chompers.Length; i++)
            chompers[i] = CreateChomper();
    }

    public void UpdateDisaster()
    {
        
    }

    public void EndDisaster()
    {
        GameEvents.OnMobKilled -= SpawnNew;
        CoroutineManager.Instance.Stop();
        for (int i = 0; i < chompers.Length; i++)
            Object.Destroy(chompers[i]);
    }

    private GameObject CreateChomper()
    {
        GameObject chomper;
        chomper = Object.Instantiate(DisasterManager.Instance.disasterMobs[0]);
        chomper.transform.position = new Vector3(-10.2f, 0.5f, -10.6f);
        chomper.name = "Chomper";

        return chomper;
    }

    protected override IEnumerator ISpawnNew(string name)
    {
        yield return new WaitForSeconds(10f);
        for (int i = 0; i < chompers.Length; i++)
        {
            if (chompers[i] == null)
            {
                chompers[i] = CreateChomper();
            
                break;
            }
        }
    }
}
