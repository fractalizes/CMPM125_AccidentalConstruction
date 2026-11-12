using System;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public event Action<bool> OnCameraControl;
    public Transform player;
    public float distance = 15f;
    public float height = 15f;
    public float smoothSpeed = 15f; // Credit: ChatGPT for teaching smooth camera movement

    private bool isLocked = false;

    private void Awake()
    {
        MovementManager.Instance.CameraController = this;
    }

    private void Start()
    {
        player = MovementManager.Instance.player.transform;
        changeCamState();
    }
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

    public void changeCamState()
    {
        if (!isLocked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            isLocked = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            isLocked = true;
        }
        OnCameraControl?.Invoke(isLocked);
    }

    public void changeCamState(bool isOn)
    {
        if (isOn)
        {
            Cursor.lockState = CursorLockMode.Locked;
            isLocked = isOn;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            isLocked = isOn;
        }
        OnCameraControl?.Invoke(isLocked);
    }

    public Camera cam()
    {
        return this.GetComponent<Camera>();
    }
}