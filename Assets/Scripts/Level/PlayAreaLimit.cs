using UnityEngine; //ava 11/20/2026
//citing this despite not really using it cuz i think its outdated and didnt work https://www.youtube.com/watch?v=uqTUjnbn9Wc

//what i ended up using
// https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/mathf/clamp
// https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/gizmos
// unity had a rigid body pdf i found and used for position as well

public class PlayAreaLimit : MonoBehaviour
{
    [Header("[play area]")]
    [SerializeField] private float minX = -8f; //left
    [SerializeField] private float maxX = 2f;  // right
    [SerializeField] private float minZ = -5f; // front
    [SerializeField] private float maxZ = 5f;  //back

    private Rigidbody playerBody;

    private void Start()
    {
        if (MovementManager.Instance.player != null)
        {
            playerBody = MovementManager.Instance.player.GetComponent<Rigidbody>();
        }
    }

    private void FixedUpdate() // same as movement
    {
        if (playerBody == null) return;

        Vector3 position = playerBody.position;
        Vector3 velocity = playerBody.linearVelocity;
        //
        bool hitEdge = false; 

        if (position.x < minX) { position.x = minX; if (velocity.x < 0f) velocity.x = 0f; hitEdge = true; }
        if (position.x > maxX) { position.x = maxX; if (velocity.x > 0f) velocity.x = 0f; hitEdge = true; } //co pilot auto completed these remaining 3 lines for me
        if (position.z < minZ) { position.z = minZ; if (velocity.z < 0f) velocity.z = 0f; hitEdge = true; }
        if (position.z > maxZ) { position.z = maxZ; if (velocity.z > 0f) velocity.z = 0f; hitEdge = true; }

        if (hitEdge)
        {
            playerBody.position = position;
            playerBody.linearVelocity = velocity;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        //Vector3 center = new Vector3((maxX + minX) / 2f, 1f, (maxZ + minZ) / 2f);

        Vector3 center = new Vector3((minX + maxX) / 2f, 1.5f, (minZ + maxZ) / 2f); // halfway b/w edges this time ugh -> used google for this so gemini helped me figure this out and the line below
        Vector3 size = new Vector3(maxX - minX, 2f, maxZ - minZ);
        Gizmos.DrawWireCube(center, size);
    }
}