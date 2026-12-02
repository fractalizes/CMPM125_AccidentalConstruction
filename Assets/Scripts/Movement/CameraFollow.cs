//kevin file
using System;
using UnityEngine;
using UnityEngine.InputSystem;
public class CameraController : MonoBehaviour
{
    public event Action<bool> OnCameraControl;
    public Transform player;
    public float distance = 15f;
    public float height = 15f;
    public float smoothSpeed = 15f; // Credit: ChatGPT for teaching smooth camera movement

    [Header("Player-controlled camera")]
    public float mouseRotateSpeed = 0.2f; // how fast the camera turns when you drag with right mouse
    public float keyRotateSpeed = 90f;
    public float zoomStep = 0.1f;
    public float minZoom = 0.5f;
    public float maxZoom = 1.5f;
    private float yaw = 0f;
    private float zoom = 1f;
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
        ReadCameraInput();

        Vector3 offset = new Vector3(0f, height, -distance);
        offset = offset * zoom;
        offset = Quaternion.Euler(0f, yaw, 0f) * offset;
        Vector3 cameraPosition = player.position + offset;
        transform.position = Vector3.Lerp(
            transform.position,
            cameraPosition,
            smoothSpeed * Time.deltaTime
        );
        transform.LookAt(player);
    }

    // Ava added lines 50 - 72 - 11/19 to make movement relative to camera direction :D
    private void ReadCameraInput()
    {
        if (Mouse.current == null) return;
         //right mouse click to orbit
        if (Mouse.current.rightButton.isPressed)
        {
            float mouseSideways = Mouse.current.delta.ReadValue().x; // camera rotation based on mouse movement
            yaw = yaw + mouseSideways * mouseRotateSpeed; // yaw is y axis rotation
        } 

        if (Keyboard.current != null)
        {
            if (Keyboard.current.qKey.isPressed) yaw = yaw - keyRotateSpeed * Time.deltaTime; // when q is pressed we rotate left
            if (Keyboard.current.eKey.isPressed) yaw = yaw + keyRotateSpeed * Time.deltaTime; // when e is pressed we rotate right
            
        }

        // ava - scroll wheel zooms
        float scroll = Mouse.current.scroll.ReadValue().y; // scroll wheel
        if (scroll > 0f) zoom = zoom - zoomStep; // if scroll up zomm in and down is up
        if (scroll < 0f) zoom = zoom + zoomStep;
        zoom = Mathf.Clamp(zoom, minZoom, maxZoom); //clamp is to not go too far in or too far out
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