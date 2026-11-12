using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    public event Action<bool> OnCameraControl;

    [SerializeField] private Camera camera;
    [SerializeField] private float distance = 5.0f;
    [SerializeField] private float mouseSensitivity = 1.0f;
    private Vector3 camMovement;
    private bool isLocked = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Awake()
    {
        MovementManager.Instance.CameraController = this;
        camera = this.GetComponent<Camera>();
    }
    void Start()
    {
        changeCamState();
    }

    // Update is called once per frame
    void Update()
    {
        camMovement.x += Mouse.current.delta.ReadValue().x * mouseSensitivity;
        camMovement.y += Mouse.current.delta.ReadValue().y * mouseSensitivity;
        //move camera based on mouse movement; solution to rotation https://discussions.unity.com/t/how-do-i-make-the-camera-stop-rotating-at-a-certain-point/768385
        camMovement.y = Mathf.Clamp(camMovement.y, -90, 90);
        transform.eulerAngles = new Vector3(-camMovement.y, camMovement.x);
        //maintain distance relationship
        this.transform.position = MovementManager.Instance.player.transform.position - this.transform.forward * distance;
    }

    public void changeCamState()
    {
        if(!isLocked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            isLocked = true;
        } else
        {
            Cursor.lockState = CursorLockMode.None;
            isLocked = false;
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
        return camera;
    }
}
