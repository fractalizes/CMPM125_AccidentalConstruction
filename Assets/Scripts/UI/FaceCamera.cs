using UnityEngine;

public class FaceCamera : MonoBehaviour
{
    void LateUpdate()
    {
        if (Camera.main == null) return;

        transform.rotation = Camera.main.transform.rotation;
    }
}