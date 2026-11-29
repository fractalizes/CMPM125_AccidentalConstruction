using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public enum Constrainer_States {Chasing, Constraining };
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
    void Awake()
    {
        agent = gameObject.GetComponent<NavMeshAgent>();
        player = GameObject.Find("Player");
        playerRB = player.GetComponent<Rigidbody>();
        target = player.transform.position;

        currentState = Constrainer_States.Chasing;
        constrainTimer = 0f;
        constrainCooldown = 1f;
    }

    void FixedUpdate()
    {

        switch (currentState)
        {
            case Constrainer_States.Chasing:
                //GameStateManager.Instance.state = GameStateManager.GameState.Play;
                if (!GameStateManager.Instance.IsState(GameStateManager.GameState.Play)) return; //don't eat blocks if round over -Branson 11/23
                if (target != null)
                {
                    agent.SetDestination(target);
                }
                else
                {
                    print("AGENT HAS NO TARGET");
                }
                break;
            case Constrainer_States.Constraining:
                constrainTimer += Time.deltaTime;
                break;
        }

         
    }

    IEnumerator Pull()
    {
        //player.GetComponent<RigidBody>
        playerRB.AddForce(transform.position - player.transform.position, ForceMode.Impulse);
        yield return null;
    }

    private void OnCollisionStay(Collision context)
    {
        if (context.gameObject.tag == "Player" && constrainTimer < constrainCooldown)
        {
            
            //print("constraining");
            StartCoroutine(Pull());
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Instantiate(eatParticles, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
