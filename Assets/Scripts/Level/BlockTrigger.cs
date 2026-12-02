using UnityEngine;

public class BlockTrigger : MonoBehaviour
{
    private GameObject pairedBlock;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {

    }

    private void OnDestroy()
    {
        
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (pairedBlock != null && !pairedBlock.activeSelf)
        {
            GameEvents.CorrectScore(-1);
            pairedBlock = null;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // TODO: get trigger working
        if (!pairedBlock && other.gameObject.GetComponent<BlockFall>() != null)
        {
            pairedBlock = other.gameObject;
            Debug.Log("triggered!");
            GameEvents.CorrectScore(1);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (pairedBlock && other.gameObject.GetComponent<BlockFall>() != null)
        {
            GameEvents.CorrectScore(-1);
            pairedBlock = null;
        }
    }
}
