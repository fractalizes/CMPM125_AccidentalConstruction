using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player_Movement : MonoBehaviour
{
    public event Action OnMove;
    private float horizontalInput;
    private float verticalInput;
    private float xVelocity;
    private float zVelocity;
    private Vector2 playerInput;

    private Vector2 rawInput; //AVA ADDED 11/19
    private GameObject player;
    private Rigidbody rb;
    private  float playerMoveSpeed;
    private const float moveSpeedCap = 8;
    private const float velocityIncreaseRate = .2f;
    private const float velocityDecreaseRate = .05f;

    void Awake()
    {
        player = GameObject.Find("Player");
        MovementManager.Instance.player = player;
        MovementManager.Instance.PlayerController = this;
    }
    void Start()
    {
        rb = player.GetComponent<Rigidbody>();
        horizontalInput = 0f;
        verticalInput = 0f;
        playerMoveSpeed = 3f;
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        MatchInputToCamera(); // AVA ADDED 11/19
        SlipperyMovement();
        //BaseMovement();

        //print("X Input: " + xVelocity + "          Z Input: " + zVelocity);
        rb.linearVelocity = new Vector3(xVelocity, rb.linearVelocity.y, zVelocity);
    }


    
    public void Move(InputAction.CallbackContext context)
    {
        horizontalInput = context.ReadValue<Vector2>().x;
        verticalInput = context.ReadValue<Vector2>().y;
        rawInput = context.ReadValue<Vector2>(); // AVA ADDED 11/19 
        //print("horizontalInput: " + horizontalInput + "          vertial Input: " + verticalInput);
        OnMove?.Invoke();
    }

    private void SlipperyMovement()
    {
        if (horizontalInput != 0f)
        {
            xVelocity += velocityIncreaseRate * horizontalInput;
            Mathf.Clamp(xVelocity, -moveSpeedCap, moveSpeedCap);
        }
        else
        {
            if (xVelocity > 0f)
            {
                xVelocity -= velocityDecreaseRate;
                Mathf.Clamp(xVelocity, -moveSpeedCap, moveSpeedCap);
            }
            else if (xVelocity < 0f)
            {
                xVelocity += velocityDecreaseRate;
                Mathf.Clamp(xVelocity, -moveSpeedCap, moveSpeedCap);
            }
        }
        if (verticalInput != 0f)
        {
            zVelocity += velocityIncreaseRate * verticalInput;
            Mathf.Clamp(zVelocity, -moveSpeedCap, moveSpeedCap);
        }
        else
        {
            if (zVelocity > 0f)
            {
                zVelocity -= velocityDecreaseRate;
                Mathf.Clamp(zVelocity, -moveSpeedCap, moveSpeedCap);
            }
            else if (zVelocity < 0f)
            {
                zVelocity += velocityDecreaseRate;
                Mathf.Clamp(zVelocity, -moveSpeedCap, moveSpeedCap);
            }
        }
    }

    private void BaseMovement()
    {
        xVelocity = horizontalInput * playerMoveSpeed;
        zVelocity = verticalInput * playerMoveSpeed;
    }

    //probably useful for blockfalling script

    //added 11/19 to make movement relative to camera direction
    private void MatchInputToCamera()
    {
        if (Camera.main == null)
        {
            horizontalInput = rawInput.x;
            verticalInput = rawInput.y;
            return; }

        float cameraAngle = Camera.main.transform.eulerAngles.y; // which way the camera faces left/right, 0-360 degrees
        Vector3 inputDirection = new Vector3(rawInput.x, 0f, rawInput.y);
        Vector3 turnedDirection = Quaternion.Euler(0f, cameraAngle, 0f) * inputDirection;
        horizontalInput = turnedDirection.x;
        verticalInput = turnedDirection.z;
    }
    public Vector2 getPosition()
    {
        return new Vector2(player.transform.position.x, player.transform.position.y);
    }
}
