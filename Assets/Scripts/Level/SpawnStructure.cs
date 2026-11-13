// TEMP SCRIPT ONLY USED FOR PROTOTYPE SHOWCASE
// PLEASE DELETE ME AFTERWARDS TYYYY :DDDD
using UnityEngine;

public class SpawnStructure : MonoBehaviour
{
    [SerializeField] private GameObject structureSpawn;

    private void Awake()
    {
        structureSpawn.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            structureSpawn.SetActive(true);
            Destroy(GetComponent<GameObject>());
        }
    }
}
