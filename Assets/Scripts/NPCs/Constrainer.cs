using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public enum Constrainer_States {Chasing, Constraining , Recharging};
public class Constrainer : MonoBehaviour
{

    private NavMeshAgent agent;
    private GameObject player;
    private Rigidbody playerRB;
    //private GameObject[] blocks;
    private Constrainer_States currentState;
    [SerializeField] private ParticleSystem eatParticles;
    Vector3 target;

    private float constrainTimer;
    private float constrainCooldown;
    private float rechargeTimer;
    private float rechargeCooldown;
    private Vector3[] farLocations = { new Vector3(-8f, 1.5f, 5f), new Vector3(-8f, 1.5f, -5f), new Vector3(2f, 1.5f, 5f), new Vector3(2f, 1.5f, -5f) };
    private CameraController cameraFollowScript;

    void Awake()
    {
        agent = gameObject.GetComponent<NavMeshAgent>();
        player = GameObject.Find("Player");
        playerRB = player.GetComponent<Rigidbody>();

        currentState = Constrainer_States.Chasing;
        constrainTimer = 0f;
        constrainCooldown = 2.5f;
        cameraFollowScript = Camera.main.GetComponent<CameraController>();

    }

    void FixedUpdate()
    {
   
        switch (currentState)
        {
            case Constrainer_States.Chasing:
                target = player.transform.position;
                if (!GameStateManager.Instance.IsState(GameStateManager.GameState.Play)) return; //don't eat blocks if round over -Branson 11/23
                if (target != null)
                {
                    agent.SetDestination(target);
                    
                }
                else
                {
                    print("AGENT HAS NO TARGET");
                }
                transform.rotation.SetLookRotation(target);
                break;
            case Constrainer_States.Constraining:
                target = farLocations[Random.Range(0, 4)];
                if (target != null)
                {
                    agent.SetDestination(target);

                }
                else
                {
                    print("AGENT HAS NO TARGET");
                }
                transform.rotation.SetLookRotation(target);
                constrainTimer += Time.deltaTime;
                break;

        }
         
    }

    IEnumerator Pull()
    {
        cameraFollowScript.shakeStrength = 0.15f;
        cameraFollowScript.ConstrainerShake();
        while (constrainTimer < constrainCooldown)
        {
            playerRB.AddForce((transform.position - player.transform.position)*2, ForceMode.Impulse);
            yield return null;
        }
        currentState = Constrainer_States.Chasing;
        constrainTimer = 0f;
    }

    private void OnCollisionEnter(Collision context)
    {
        if (context.gameObject.tag == "Player" && currentState == Constrainer_States.Chasing)
        {
            
            print("constraining");
            currentState = Constrainer_States.Constraining;
            StartCoroutine(Pull());
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            Instantiate(eatParticles, transform.position, Quaternion.identity);
            GameEvents.KilledMob(gameObject.name);
            Destroy(gameObject);
        }
    }
}
