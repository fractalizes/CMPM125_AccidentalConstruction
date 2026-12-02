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
        if (playerTransform != null)
        {
            Vector3 playerPos = playerTransform.position;
            squareSpot = CalculateFloorSpot(playerPos.x, playerPos.y, playerPos.z);
            transform.position = squareSpot;
        }
    }

    public Vector3 CalculateFloorSpot(float playerX, float playerY, float playerZ)
    {
        float roundedDownY = Mathf.FloorToInt(playerY) - belowPlayerY;
        int roundedX = Mathf.RoundToInt(playerX);
        int roundedZ = Mathf.RoundToInt(playerZ);
        return new Vector3(roundedX, roundedDownY, roundedZ);
    }

}