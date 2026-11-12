using UnityEngine;
using UnityEngine.InputSystem;

public class Player_Movement : MonoBehaviour
{
    private float horizontalInput;
    private float verticalInput;
    private float xVelocity;
    private float zVelocity;
    private Vector2 playerInput;
    private GameObject player;
    private Rigidbody rb;
    private  float playerMoveSpeed;
    private const float moveSpeedCap = 8;
    private const float velocityIncreaseRate = .2f;
    private const float velocityDecreaseRate = .05f;
    void Awake()
    {
        player = GameObject.Find("Player");
        rb = player.GetComponent<Rigidbody>();
        horizontalInput = 0f;
        verticalInput = 0f;
        playerMoveSpeed = 3f;
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        SlipperyMovement();
        //BaseMovement();

        print("X Input: " + xVelocity + "          Z Input: " + zVelocity);
        rb.linearVelocity = new Vector3(xVelocity, rb.linearVelocity.y, zVelocity);
    }


    
    public void Move(InputAction.CallbackContext context)
    {
        horizontalInput = context.ReadValue<Vector2>().x;
        verticalInput = context.ReadValue<Vector2>().y;
        
        //print("horizontalInput: " + horizontalInput + "          vertial Input: " + verticalInput);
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
}
