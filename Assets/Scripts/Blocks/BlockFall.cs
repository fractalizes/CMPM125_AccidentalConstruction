// BlockFall.cs
// Kevin
using UnityEngine;

public class BlockFall : MonoBehaviour
{
    SFXManager sfxManager;
    //public BlockStats blockStats;
    public float fallSpeed = 3f;
    private bool isLocked = false;
    private LayerMask ignoreLayers;
    private LayerMask landOnLayers;
    [SerializeField] private ParticleSystem blockPlacedParticles;

    void Awake()
    {
        GameEvents.onRoundEnd += CleanUnfallen;
    }

    private void OnDestroy()
    {
        GameEvents.onRoundEnd -= CleanUnfallen;
    }
    void Start()
    {
        ignoreLayers = LayerMask.GetMask(new string[]{ "Falling","Player" });
        landOnLayers = Physics.DefaultRaycastLayers & ~LayerMask.GetMask("Player");
    }

    void Update()
    {
        if (isLocked) return;

        this.gameObject.layer = LayerMask.NameToLayer("Falling"); //11/24 needs to refresh when resummoned from itempool
        GetComponent<BoxCollider>().excludeLayers = ignoreLayers;
        float step = fallSpeed * Time.deltaTime;
        // Detect floor or other blocks below while ignoring adjacent side blocks
        // Credit: AI helped
        if (Physics.BoxCast
            (transform.position,
            new Vector3(0.45f, 0.45f, 0.45f),
            Vector3.down,
            out RaycastHit hit,
            Quaternion.identity,
            step + 0.05f,
            landOnLayers,
            QueryTriggerInteraction.Ignore))//)) //ava added last two lines here to fix  bug
        {
            //ignore player
            if ((ignoreLayers & (1 << hit.collider.gameObject.layer)) != 0) return; // Branson: layermask help https://discussions.unity.com/t/checking-if-a-layer-is-in-a-layer-mask/860331/3
            float snapY = hit.point.y + 0.5f;
            transform.position = new Vector3(
                transform.position.x,
                snapY,
                transform.position.z
            );
            isLocked = true;
            SFXManager.Instance.PlayBlockLand();
            this.gameObject.layer = LayerMask.NameToLayer("Default");
            GetComponent<BoxCollider>().excludeLayers = new LayerMask(); //can now be touched by player
            //Debug.Log("Updating stats");
            if(GameStateManager.Instance.IsState(GameStateManager.GameState.Play)) GameEvents.BlockSpawned(this.gameObject); //BlockStats.Instance.UpdateExisting(1); replaced 11/23; using events to update instead = Branson
            /*
             * if placement == correctSpot
             *  then blockStats.UpdateCorrect(1)
             * else
             *  then blockStats.UpdateWrong(1)
            */
            //Instantiate(blockPlacedParticles,transform.position,Quaternion.identity); //11/19 trying to add particle effects for when the blocks land
            return;



        }
        transform.Translate(Vector3.down * step, Space.World); // Fall
    }

    public void Unlock()
    {
        isLocked = false;
    }

    public bool CanDestroy() 
    { 
        return isLocked;
    }

    private void CleanUnfallen()
    {
        if(!isLocked)
            GameEvents.BlockSpawned(this.gameObject); //adds it to array to be cleaned later
    }
}