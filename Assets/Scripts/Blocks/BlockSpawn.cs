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

public class BlockSpawn : MonoBehaviour
{
    [Header("[== SYSTEM REFERENCES ==]")]
    //[SerializeField] private TimerSystem timerSystem;

    [Header("[== OBJ REFERENCES ==]]")]
    [SerializeField] private GameObject blockPrefab;
    public ObjectPool<GameObject> blockPool;

    [Header("[== SPAWN SETTINGS ==]")]
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private float fallhowFast = 5f;
    [SerializeField] private int blockPoolCount = 50; 

    [Header("[== DEBUG SETTINGS ==]")]
    //[SerializeField] private bool isSpawning = false;

    private GameObject player;
    private float spawnTimer = 0f;
    private int blocksLeftToDrop = 0;
    private BlockFall currentBlock; // ava added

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
        if (currentBlock != null && currentBlock.IsFalling) return; //ava added to prevent spawning a new block if the current one is still falling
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
            currentBlock = block.GetComponent<BlockFall>(); // ava added to remember which block falling
            if (SFXManager.Instance != null) SFXManager.Instance.PlaySpawn();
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
        //float targetY = playerY + 10.0f;
        float targetY = Mathf.Round(playerY) + 10.0f; //ava added so the block line up w/ grid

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
        BlockFall blockfallhowFast = newBlock.AddComponent<BlockFall>();
        blockfallhowFast.fallhowFast = fallhowFast;
        newBlock.SetActive(false);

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
        //GameEvents.BlockDespawned(block); //triggered by Enemy_Chomper so this is redundant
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