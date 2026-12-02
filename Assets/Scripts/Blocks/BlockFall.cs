// BlockFall.cs
// Kevin 11/24


// tetris rewrite ava 11/30, 12/1 ->drops 1 grid at a time, follows player, F drops it fast like in tetris
using UnityEngine;
using UnityEngine.InputSystem;
public class BlockFall : MonoBehaviour
{
    //public BlockStats blockStats;
    public float fallhowFast = 3f;
    private bool isLocked = false;
    //private LayerMask ignoreLayers;
    //private LayerMask landOnLayers;
    [SerializeField] private ParticleSystem blockPlacedParticles;
    private float stepTimer = 0f;
    private float fastDropMultiplier = 5f;
    private LayerMask solidLayers;
    private BoxCollider myCollider;
    private Collider playerCollider;
    private bool ghostingPlayer = false;
    private static readonly Vector3 halfBox = new Vector3(0.45f, 0.45f, 0.45f);
   /* void Awake()
    {
        GameEvents.onRoundEnd += delunused;
    } */
      void Awake()
    {
        GameEvents.onRoundEnd += delunused;
        myCollider = GetComponent<BoxCollider>();
        solidLayers = Physics.DefaultRaycastLayers & ~LayerMask.GetMask("Player", "Falling", "Enemy"); //squiggly line means not applying to these specific layers in unity https://discussions.unity.com/t/how-can-i-have-a-raycast-ignore-a-layer-completely/116196

        if (MovementManager.Instance.player != null) {
            playerCollider = MovementManager.Instance.player.GetComponent<Collider>();
        } }
     public bool IsFalling
    {
        get {return !isLocked && gameObject.activeInHierarchy;}
    }
      private void OnDestroy()
  {
        GameEvents.onRoundEnd -= delunused;
    }

    void Update()
    {
        if (isLocked) // landed, make solid after player leaves it
        {
            UpdateGhosting();
            return;
        }

        if (!GameStateManager.Instance.IsState(GameStateManager.GameState.Play)) return; //when to freeze


        TrackPlyer();

     /*   if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
        {
            HardDrop();
            return;
        }*/ 
        //i wanna make it soft drop

        stepTimer += Time.deltaTime;
                float currentSpeed = fallhowFast;
        if (Keyboard.current != null && Keyboard.current.fKey.isPressed)
        { // ADDED
            currentSpeed = fallhowFast * fastDropMultiplier;
        } 
        float timestep = 1f / currentSpeed; //less time bw steps
        if (stepTimer >= timestep)
        {
            stepTimer = 0f;
            underWalk();
        }
    }

    private void TrackPlyer()
    {
        if (MovementManager.Instance.player == null) return;

        Vector3 playerPos = MovementManager.Instance.player.transform.position;
        Vector3 target = new Vector3(Mathf.RoundToInt(playerPos.x), transform.position.y, Mathf.RoundToInt(playerPos.z));

        if (target == transform.position) return;
        if (isdaGridFree(target))
        {
            transform.position = target; }
    }

    private void underWalk()
    {
        Vector3 below = transform.position + Vector3.down; // belpw
        if (isdaGridFree(below))
        {
            transform.position = below;
        }
        else {
            Land(); }
    }

  /*  private void HardDrop()
    {
        for (int i = 0; i < 100; i++) // ava: dont want this to loop forever
        {
            Vector3 below = transform.position + Vector3.down;
            if (!isdaGridFree(below)) {
                break;
                } // ava: if the cell below is NOT free, break out of the loop
            transform.position = below;
        }
        Land();
    } */

    private bool isdaGridFree(Vector3 cellCenter)
    {
        bool takenBB = Physics.CheckBox(cellCenter, halfBox, Quaternion.identity, solidLayers, QueryTriggerInteraction.Ignore);
        return !takenBB;
    }

    private void Land()
    {
        isLocked = true; // kevin code
        if (SFXManager.Instance != null) SFXManager.Instance.PlayBlockLand();
        this.gameObject.layer = LayerMask.NameToLayer("Default");
        myCollider.excludeLayers = new LayerMask();

        if (insidePlayer())
        {
            Physics.IgnoreCollision(myCollider, playerCollider, true);
            ghostingPlayer = true;
        }

        // elijah: swap to the SOLID material here (and to see-through in Unlock below)
        // Instantiate(blockPlacedParticles, transform.position, Quaternion.identity);

        if (GameStateManager.Instance.IsState(GameStateManager.GameState.Play)) GameEvents.BlockSpawned(this.gameObject);
    }
//once player leaves block make it solid fr
    private void UpdateGhosting()
    {
        if (ghostingPlayer && !insidePlayer())
        {
            Physics.IgnoreCollision(myCollider, playerCollider, false);
            ghostingPlayer = false;
 }
    }

    private bool insidePlayer()
    {
        if (playerCollider == null) return false;
        Bounds blockBox = myCollider.bounds;
        blockBox.Expand(-0.1f);
        return blockBox.Intersects(playerCollider.bounds); //boxes overlap? -> group collab to figur eout to add this
    }

    // pool, reset to falling
    public void Unlock()
    {
        isLocked = false; //kevin
        stepTimer = 0f;
        this.gameObject.layer = LayerMask.NameToLayer("Falling");
        myCollider.excludeLayers = LayerMask.GetMask("Falling", "Player"); 
        if (ghostingPlayer)
        {
            Physics.IgnoreCollision(myCollider, playerCollider, false);
            ghostingPlayer = false;
        }
        // elijah: swap to the SEE-THROUGH material here
    }

    public bool CanDestroy() //kevin
    {
        return isLocked;
    }

    private void delunused() //kevin
    {
        if (!isLocked)
            GameEvents.BlockSpawned(this.gameObject); // this is making sure block was desotryed
    }
}