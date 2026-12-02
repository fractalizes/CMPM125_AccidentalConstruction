//kevin file
using UnityEngine;
//using static UnityEditor.Experimental.GraphView.GraphView; ava removed cuz it was breaking stuff
// using static UnityEngine.GraphicsBuffer; ava removed cuz breaking stuff

public class FallSpot : MonoBehaviour 
{
    public Transform playerTransform;
    public float belowPlayerY = 0.49f; // The Y coordinate the square highlight will spawn. It should always be right below the player's hitbox rounded down to the nearest int
    public Vector3 squareSpot;

    void Update()
    {
        if (playerTransform == null) return; //mad eby kevin, edit by ava 12/1

        int x = Mathf.RoundToInt(playerTransform.position.x);
        int z = Mathf.RoundToInt(playerTransform.position.z);
        Vector3 rayStart = new Vector3(x, playerTransform.position.y + 30f, z);
        LayerMask solid = Physics.DefaultRaycastLayers & ~LayerMask.GetMask("Player", "Falling", "Enemy"); //see blockfall for why i did this - ava

        if (Physics.Raycast(rayStart, Vector3.down, out RaycastHit hit, 100f, solid, QueryTriggerInteraction.Ignore)) // y\raycast down ignore 
        {
            transform.position = new Vector3(x, hit.point.y + 0.01f, z);
        } //i could shoot laser down
    }

    public Vector3 CalculateFloorSpot(float playerX, float playerY, float playerZ)
    {
        float roundedDownY = Mathf.FloorToInt(playerY) - belowPlayerY;
        int roundedX = Mathf.RoundToInt(playerX);
        int roundedZ = Mathf.RoundToInt(playerZ);
        return new Vector3(roundedX, roundedDownY, roundedZ);
    }

}