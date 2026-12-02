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
// ava adding next few lines for juice shake 12/1
    [Header("juice shake")]
    public float shakeStrength = 0.18f; // how far the camera moves (world units)
    public float shakeDuration = 0.16f; // how long the shake lasts
    public const float constrainerShakeDuration = 2.5f;
    private float shakeTimeLeft = 0f;
    private Vector3 smoothPosition; // https://www.youtube.com/watch?v=9A9yj8KnM8c
    [SerializeField] ParticleSystem waveParticles;
    private void Awake()
    {
        MovementManager.Instance.CameraController = this;
        GameEvents.onBlockSpawn += OnBlockLanded;

    }

    private void Start()
    {
        player = MovementManager.Instance.player.transform;
        changeCamState();
        smoothPosition = transform.position;
    }

        private void OnDestroy()
    {
        GameEvents.onBlockSpawn -= OnBlockLanded;
    }
    private void LateUpdate()
    {
        ReadCameraInput();

        Vector3 offset = new Vector3(0f, height, -distance);
        offset = offset * zoom;
        offset = Quaternion.Euler(0f, yaw, 0f) * offset;
        Vector3 cameraPosition = player.position + offset;
        smoothPosition = Vector3.Lerp(smoothPosition, cameraPosition, smoothSpeed * Time.deltaTime);
        // shake doesnt mess it up

        Vector3 shakeOffset = Vector3.zero; //no shake by default
        if (shakeTimeLeft > 0f)
        {
            shakeTimeLeft -= Time.deltaTime; // count down
            float fade = shakeTimeLeft / shakeDuration; // landed to done
            shakeOffset = UnityEngine.Random.insideUnitSphere * shakeStrength * fade; // up to 1
        }

        transform.position = smoothPosition + shakeOffset; // smooth pos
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
    private void OnBlockLanded(GameObject block)
    {
        BlockFall fall = block.GetComponent<BlockFall>();
        if (fall == null || !fall.CanDestroy()) return;//shake for landed blocks checker
        Instantiate(waveParticles, block.transform.position, Quaternion.identity);
        shakeTimeLeft = shakeDuration;
    }

    public void ConstrainerShake()
    {
        shakeTimeLeft = constrainerShakeDuration;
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