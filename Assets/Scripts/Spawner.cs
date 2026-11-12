using UnityEngine;
using System.Collections;


public class Spawner : MonoBehaviour
{
    [SerializeField] LootTable table;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == MovementManager.Instance.player)
        {
            StartCoroutine(SpawnCoroutine());
        }
    }

    IEnumerator SpawnCoroutine()
    {
        Instantiate(table.dropItem(), transform.position + new Vector3(0, 5, 2), Quaternion.identity);
        //summoned.layer = LayerMask.NameToLayer("Interactables");
        yield return new WaitForSeconds(1.0f);
    }
}
