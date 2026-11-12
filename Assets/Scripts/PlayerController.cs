using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour //some reused code from Branson(me)
{
    public event Action<bool> OnMove;
    public event Action<bool> OnJump;

    private GameObject player;
    private Rigidbody body;

    private Camera camera;
    [SerializeField] private float speed = 5.0f;
    [SerializeField] private float jumpPower = 5.0f;

    //help from example https://docs.unity3d.com/6000.6/Documentation/ScriptReference/CharacterController.Move.html
    [Header("Input Actions")]
    [SerializeField] private InputActionReference moveInput;
    [SerializeField] private InputActionReference jumpInput;
    [SerializeField] private InputActionReference menuInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //set gamemanager player model
        MovementManager.Instance.player = this.gameObject;
        MovementManager.Instance.PlayerController = this;
        player = MovementManager.Instance.player;
        body = player.GetComponent<Rigidbody>();
        camera = MovementManager.Instance.CameraController.cam();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 input = moveInput.action.ReadValue<Vector2>();
        //movement direction based on where camera is facing
        Vector3 camDir = new Vector3(camera.transform.forward.x, 0, camera.transform.forward.z).normalized;
        if (input == Vector2.zero) camDir = Vector3.zero;
        Vector3 move = Quaternion.AngleAxis(camera.transform.rotation.y,Vector3.up) * (new Vector3(input.x, 0, input.y).normalized * speed);
        movement(camDir, move);

        //if(menuInput.action.triggered)
        //{
        //    MovementManager.Instance.CameraController.changeCamState();
        //}
    }

    private void movement(Vector3 camDir, Vector3 move)
    {
        if (jumpInput.action.triggered) //configure jump
        {
            body.AddForce(Vector3.up * jumpPower, ForceMode.Impulse);
            OnJump?.Invoke(true);
        }

        if (moveInput.action.IsPressed()) //movement controls
        {
            transform.forward = camDir;
            body.linearVelocity = transform.TransformDirection(new Vector3(move.x, body.linearVelocity.y, move.z));
            OnMove?.Invoke(true);
        }
    }

    public void setSpeed(float zoom)
    {
        speed = zoom;
    }

    public void setJumpPower(float jumpHeight)
    {
        jumpPower = jumpHeight;
    }

    public Vector2 getPosition()
    {
        return new Vector2(player.transform.position.x, player.transform.position.y);
    }
}
