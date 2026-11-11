using UnityEngine;
using UnityEngine.InputSystem;

public class Player_Movement : MonoBehaviour
{
    private float horizontalInput;
    private float verticalInput;
    private GameObject player;
    private Rigidbody rb;
    private const float playerMoveSpeed = 5;
    void Awake()
    {
        player = GameObject.Find("Player");
        rb = player.GetComponent<Rigidbody>();
        horizontalInput = 0f;
        verticalInput = 0f;
    }

    // Update is called once per frame
    void Fixedpdate()
    {
        rb.linearVelocity = new Vector3(horizontalInput * playerMoveSpeed, rb.linearVelocity.y, verticalInput * playerMoveSpeed);
    }

    public void OnMove(InputValue context)
    {
        horizontalInput = context.Get<Vector2>().x;
        verticalInput = context.Get<Vector2>().y;
        //print("moving");
    }
}
