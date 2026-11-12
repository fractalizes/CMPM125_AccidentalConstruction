using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public float distance = 15f;
    public float height = 15f;
    public float smoothSpeed = 15f; // Credit: ChatGPT for teaching smooth camera movement

    private void LateUpdate()
    {
        Vector3 offset = new Vector3(0f, height, -distance);
        Vector3 cameraPosition = player.position + offset;
        transform.position = Vector3.Lerp(
            transform.position,
            cameraPosition,
            smoothSpeed * Time.deltaTime
        );
        transform.rotation = Quaternion.Euler(45f, 0f, 0f);
    }
}