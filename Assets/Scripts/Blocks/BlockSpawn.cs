// BlockSpawn.cs
// Kevin

/* How block spawning and falling works
- Blocks spawn every few seconds
- Blocks snap into grids by rounding the player's X and Z coords to the nearest integer
- Block prefabs are always scaled (1, 1, 1) so they are perfectly flush against each other in a grid
- Blocks fall by Y transformation, not gravity. 
- TODO Blocks should ignore collisions with the player so they don't crush you or trap you
- As far as I'm aware, it's impossible for the blocks to not be in a grid pattern unless 
    some unforseen physics thing like bouncing or pushing happens
*/

using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.VFX;

public class BlockSpawn : MonoBehaviour
{
    [Header("[== SYSTEM REFERENCES ==]")]
    //[SerializeField] private TimerSystem timerSystem;

    [Header("[== OBJ REFERENCES ==]]")]
    [SerializeField] private GameObject blockPrefab;
    public ObjectPool<GameObject> blockPool;

    [Header("[== SPAWN SETTINGS ==]")]
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private float fallSpeed = 5f;
    [SerializeField] private int blockPoolCount = 50; 

    [Header("[== DEBUG SETTINGS ==]")]
    //[SerializeField] private bool isSpawning = false;

    private GameObject player;
    private float spawnTimer = 0f;
    private int blocksLeftToDrop = 0;
    SFXManager sfxManager;

    private void Awake()
    {
        GameEvents.StructureChosen += SetBlocksForRound; //listen in awake not start cuz  level manager picks structure in its start AVA ADDED
    }

    private void Start()
    {
        player = MovementManager.Instance.player;
        blockPool = new ObjectPool<GameObject>(
            createFunc: SpawnBlock,
            actionOnGet: GetBlock,
            actionOnRelease: DespawnBlock,
            actionOnDestroy: DestroyBlock,
            maxSize: blockPoolCount
        );
        GameEvents.onBlockDespawn += Despawn;
        //if (timerSystem == null) return;
        //GameStateManager.Instance.levelManager.onRoundEnd += StopSpawning;
    }

    private void OnDestroy()
    {
        GameEvents.onBlockDespawn -= Despawn;
        GameEvents.StructureChosen -= SetBlocksForRound;
        //if (timerSystem != null) return;
        //GameStateManager.Instance.levelManager.onRoundEnd -= StopSpawning;
    }

    private void Update()
    {
        CreateFallingBlocks();
    }

    private void CreateFallingBlocks()
    {
        /*
        // NOTE: CANNOT USE GETKEYDOWN WITH NEW UNITY INPUT SYSTEM
        if (Input.GetKeyDown(KeyCode.E)) // Temporary. Toggle spawning on and off
        {
            isSpawning = !isSpawning;
            Debug.Log("Spawning clock = " + isSpawning);
            spawnTimer = spawnInterval;
        }
        */
        if (GameStateManager.Instance.state != GameStateManager.GameState.Play) return;

        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            TrySpawnFromPool(); // Check if pool is empty.
        }
    }

    public void TrySpawnFromPool()
    {
        if (blocksLeftToDrop <= 0) return; // ava added! this rounds blocks are all used up so no need to spawn/drop more
        if (blockPoolCount > 0)
        {
            Transform playerPos = player.GetComponent<Transform>();
            Vector3 spawnCoords = CalculateCoordinate(playerPos.position.x, playerPos.position.y, playerPos.position.z);
            GameObject block = blockPool.Get();
            block.transform.position = spawnCoords;
            blockPoolCount--;
            blocksLeftToDrop--;
        }
        //else
        //{
        //    isSpawning = false;
        //}
    }

    private void SetBlocksForRound(structurePattern structure)
    {
        blocksLeftToDrop = structure.BlockCount;
        spawnTimer = 0f; // ava added reseting timer
    }

    public Vector3 CalculateCoordinate(float playerX, float playerY, float playerZ)
    {
        float targetY = playerY + 10.0f;

        // Take player's X and Z, round them to nearest int
        int roundedX = Mathf.RoundToInt(playerX);
        int roundedZ = Mathf.RoundToInt(playerZ);

        return new Vector3(roundedX, targetY, roundedZ);
    }

    //Branson: 11/21 changed to actually use pooling system
    public GameObject SpawnBlock()
    {
        // Clone prefab at spawn corods (Used Google AI to debug here)
        GameObject newBlock = Instantiate(blockPrefab);
        newBlock.name = "block";
        BlockFall blockFallSpeed = newBlock.AddComponent<BlockFall>();
        blockFallSpeed.fallSpeed = fallSpeed;
        newBlock.SetActive(false);
        SFXManager.Instance.PlaySpawn(); 
        return newBlock;
    }
    //pool functions
    public void GetBlock(GameObject block)
    {
        block.SetActive(true);
        Transform playerPos = player.GetComponent<Transform>();
        Vector3 spawnCoords = CalculateCoordinate(playerPos.position.x, playerPos.position.y, playerPos.position.z);
        block.transform.position = spawnCoords;
        block.GetComponent<BlockFall>().Unlock();
    }

    public void DespawnBlock(GameObject block)
    {
        block.SetActive(false);
        blockPoolCount++;
        //GameEvents.BlockDepawned(block); //triggered by Enemy_Chomper so this is redundant
    }
    private void Despawn(GameObject block)
    {
        blockPool.Release(block);
    }

    public void DestroyBlock(GameObject block)
    {
        Destroy(block);
    }

    //private void StopSpawning()
    //{
    //    isSpawning = false;
    //}
}