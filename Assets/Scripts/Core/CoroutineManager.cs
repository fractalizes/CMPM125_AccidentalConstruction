using System.Collections;
using System.Collections.Generic;
//using UnityEditor;
using UnityEngine;

//allow to use coroutine with regular C# scripts
public class CoroutineManager : MonoBehaviour
{
    //keep reference to all active coroutines
    private List<IEnumerator> coroutines = new List<IEnumerator>();
    private static CoroutineManager _instance;
    public static CoroutineManager Instance { get { return _instance; } }
    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            _instance = this;
        }
    }
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Run(IEnumerator coroutine)
    {
        StartCoroutine(coroutine);
        coroutines.Add(coroutine);
    }

    public void Stop()
    {
        foreach (IEnumerator coroutine in coroutines)
        {
            if (coroutine != null)
                StopCoroutine(coroutine);
        }
        coroutines.Clear();
    }

    public GameObject Spawn(GameObject prefab, Vector3 position)
    {
                GameObject spawnedObj = Instantiate(prefab); // (build-safe)
        spawnedObj.name = prefab.name;
        spawnedObj.transform.position = position;

        return spawnedObj;
    }
}
