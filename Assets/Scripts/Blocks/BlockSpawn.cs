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
//using UnityEngine.InputSystem;

public class BlockSpawn : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public GameObject blockPrefab;
    [Header("Settings")]
    public float spawnInterval = 2f;
    public float fallSpeed = 3f;
    public int blockPoolCount = 10; 
    private bool isSpawning = false;
    private float spawnTimer = 0f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E)) // Temporary. Toggle spawning on and off
        {
            isSpawning = !isSpawning;
            Debug.Log("Spawning clock = " + isSpawning);
            spawnTimer = spawnInterval;
        }

        if (!isSpawning) return;
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            TrySpawnFromPool(); // Check if pool is empty.
        }
    }

    public void TrySpawnFromPool()
    {
        if (blockPoolCount > 0)
        {
            Vector3 spawnCoords = CalculateCoordinate(player.position.x, player.position.y, player.position.z);
            SpawnBlock(spawnCoords);
            blockPoolCount--;
        }
        else
        {
            isSpawning = false;
        }
    }

    public Vector3 CalculateCoordinate(float playerX, float playerY, float playerZ)
    {
        float targetY = playerY + 10.0f;

        // Take player's X and Z, round them to nearest int
        int roundedX = Mathf.RoundToInt(playerX);
        int roundedZ = Mathf.RoundToInt(playerZ);

        return new Vector3(roundedX, targetY, roundedZ);
    }

    public void SpawnBlock(Vector3 spawnCoords)
    {
        // Clone prefab at spawn corods (Used Google AI to debug here)
        GameObject newBlock = Instantiate(blockPrefab, spawnCoords, Quaternion.identity);
        if (newBlock.TryGetComponent<BlockFall>(out BlockFall faller))
        {
            faller.fallSpeed = fallSpeed;
        }
    }
}