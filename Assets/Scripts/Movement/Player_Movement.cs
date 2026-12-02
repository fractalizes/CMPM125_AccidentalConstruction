using System;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;


public enum Player_States { Grounded, Jumping};
public class Player_Movement : MonoBehaviour
{
    public event Action OnMove;
    private float horizontalInput;
    private float verticalInput;
    private float xVelocity;
    private float zVelocity;
    private Vector2 playerInput;

    private Vector2 rawInput; //AVA ADDED 11/19 for camera-relative movement
    private float jumpInput; //Branson added 11/24
    private Vector3 spawnPosition;
    [SerializeField] private float fallLimitY = -10f;
    private GameObject player;
    private Rigidbody rb;
    private  float playerMoveSpeed;
    private const float moveSpeedCap = 8;
    private const float velocityIncreaseRate = .2f;
    private const float velocityDecreaseRate = .05f;

    private bool isSlipping = false;
    private CapsuleCollider body; //ava added working on bug fix where ya boi flies lamo

    public Player_States playerState { get; private set; }

    void Awake()
    {
        player = GameObject.Find("Player");
        MovementManager.Instance.player = player;
        MovementManager.Instance.PlayerController = this;
        spawnPosition = player.transform.position;
        GameEvents.onRoundStart += ResetPlayer;
        //GameStateManager.Instance.state = GameStateManager.GameState.Play; // 11/28 Eliah added for testing 
    }

    private void OnDestroy()
    {
        GameEvents.onRoundStart -= ResetPlayer;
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
        if (player.transform.position.y < fallLimitY) ResetPlayer(false);
        MatchInputToCamera(); // AVA ADDED 11/19 for camera updated, i was working on the camera orbiting and stuff which is also in my lines from CameraFollow.cs
        if (GameStateManager.Instance.IsState(GameStateManager.GameState.Play)) //Branson added 11/21
        {
            if (!isSlipping)
                BaseMovement();
            else 
                SlipperyMovement();
        CheckForGround(); // ava added calling the func to fix flying around bug
            Hop();
        }
        else //ava added if not in play state reset velocity to 0 so no more sliding 
        {
            xVelocity = 0f; // ava added stops sideawy
            zVelocity = 0f;
        }
           

        //print("X Input: " + xVelocity + "          Z Input: " + zVelocity);
        rb.linearVelocity = new Vector3(xVelocity, rb.linearVelocity.y, zVelocity);
    }


    
    public void Move(InputAction.CallbackContext context)
    {
        horizontalInput = context.ReadValue<Vector2>().x;
        verticalInput = context.ReadValue<Vector2>().y;
        rawInput = context.ReadValue<Vector2>(); // AVA ADDED 11/19  - i added this for camera stuff
        //print("horizontalInput: " + horizontalInput + "          vertial Input: " + verticalInput);
        OnMove?.Invoke();
    }

    public void Jump(InputAction.CallbackContext context)
    {
        jumpInput = context.ReadValue<float>();
    }

    private void Hop()
    {
        if (jumpInput > 0f && playerState == Player_States.Grounded)
        {
            playerState = Player_States.Jumping;
            rb.constraints = RigidbodyConstraints.None;
            rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            rb.AddForce(Vector3.up * 6f, ForceMode.Impulse);
            StartCoroutine(LockY());
        }
    }

    //private bool isGrounded() //isGrounded solution https://discussions.unity.com/t/how-can-i-check-if-my-rigidbody-player-is-grounded/256346
    //{
    //    return rb.linearVelocity.y == 0;
    //}


//elijah
    private void SlipperyMovement()
    {
        if (horizontalInput != 0f)
        {
            xVelocity += velocityIncreaseRate * horizontalInput;
        }
        else
        {
            if (xVelocity > 0f)
            {
                xVelocity -= velocityDecreaseRate;
            }
            else if (xVelocity < 0f)
            {
                xVelocity += velocityDecreaseRate;
            }
        }
        if (verticalInput != 0f)
        {
            zVelocity += velocityIncreaseRate * verticalInput;
        }
        else
        {
            if (zVelocity > 0f)
            {
                zVelocity -= velocityDecreaseRate;
            }
            else if (zVelocity < 0f)
            {
                zVelocity += velocityDecreaseRate;
            }
        }

        xVelocity = Mathf.Clamp(xVelocity, -moveSpeedCap, moveSpeedCap);
        zVelocity = Mathf.Clamp(zVelocity, -moveSpeedCap, moveSpeedCap);
    }

    private void BaseMovement()
    {
        xVelocity = horizontalInput * playerMoveSpeed;
        zVelocity = verticalInput * playerMoveSpeed;
    }

    public void ChangeMovement(bool set)
    {
        isSlipping = set;
    }

    //added 11/19 to make movement relative to camera direction
    private void MatchInputToCamera()
    {
        if (Camera.main == null)
        {
            horizontalInput = rawInput.x;
            verticalInput = rawInput.y;
            return; }

        float cameraAngle = Camera.main.transform.eulerAngles.y; // which way the camera faces left right  0 tuh 360 degrees
        Vector3 inputDirection = new Vector3(rawInput.x, 0f, rawInput.y);
        Vector3 turnedDirection = Quaternion.Euler(0f, cameraAngle, 0f) * inputDirection;
        horizontalInput = turnedDirection.x;
        verticalInput = turnedDirection.z;
    }

    private void ResetPlayer(bool discardedBool) //ava added 11/23 fixing bug falling off map and stuck and it was a mess
    {
        if (rb == null) rb = player.GetComponent<Rigidbody>();
        rb.position = spawnPosition;
        player.transform.position = spawnPosition;
        rb.linearVelocity = Vector3.zero;
        xVelocity = 0f;
        zVelocity = 0f;
        playerState = Player_States.Grounded; }


    //probably useful for blockfalling script
    public Vector2 getPosition()
    {
        return new Vector2(player.transform.position.x, player.transform.position.y);
    }

// ava adding to fix bug... using spherecast because the middle of player would say no ground
// righttt as center passes enge of block even if ur toes r on the block so we ball
// https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/physics/spherecast
// found out about this from google ai overview through questions about how to make the player not just fall when center goes over
// can be taxxing on cpu...... but only fix i found for now
// ik tyler said not to use unless we must but i think we must.....

    private void CheckForGround()
    {
        if (playerState != Player_States.Grounded) return;

        if (body == null) body = player.GetComponent<CapsuleCollider>(); // find player
        if (body == null) return; // no capsule safety moment

        int groundMask = Physics.DefaultRaycastLayers & ~LayerMask.GetMask("Player", "Falling", "Enemy"); // everything EXCEPT the player, falling blocks and bad bois

        float radius = body.bounds.extents.x * 0.9f; // a ball slightly more bella hadid than the player
        Vector3 start = body.bounds.center; // center - not using raycast cuz we would fall too early...
        float distance = body.bounds.extents.y - radius + 0.15f;

        bool hasGround = Physics.SphereCast(start, radius, Vector3.down, out RaycastHit hit, distance, groundMask, QueryTriggerInteraction.Ignore); // hit smthg?

        if (!hasGround) //we off edge
        {
            playerState = Player_States.Jumping;
            rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            StartCoroutine(LockY());
        }
    }



    IEnumerator LockY()
    {
        yield return new WaitUntil(() =>playerState == Player_States.Grounded);
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ | RigidbodyConstraints.FreezePositionY;
    }

    private void OnCollisionEnter(Collision context)
    {
        if (context.gameObject.tag == "Floor" || context.gameObject.tag == "Block") // ava added so you can still jump after hopping on a block :p
        {
            playerState = Player_States.Grounded;
        }
    }

}
