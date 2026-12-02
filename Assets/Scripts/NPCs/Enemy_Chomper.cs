using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using static Unity.Collections.AllocatorManager;

public enum Chomper_States {NeedBlock, EatingBlock };
public class Enemy_Chomper : MonoBehaviour
{
    private NavMeshAgent agent;
    SFXManager sfxManager;
    //private GameObject player;
    //private GameObject[] blocks;
    private Chomper_States currentState;
    [SerializeField] private ParticleSystem eatParticles;

    private Animator chomperAnimator;
    void Awake()
    {
        agent = gameObject.GetComponent<NavMeshAgent>();
        //player = GameObject.Find("Player");
        chomperAnimator = gameObject.GetComponent<Animator>();
        currentState = Chomper_States.NeedBlock;
}

    void FixedUpdate()
    {

        switch (currentState)
        {
            case Chomper_States.NeedBlock:
                if (!GameStateManager.Instance.IsState(GameStateManager.GameState.Play)) return; //don't eat blocks if round over -Branson 11/23
                GameObject target = GetClosestBlock();
                if (target)
                {
                    agent.SetDestination(target.transform.position);
                }
                //else
                //{
                //    print("AGENT HAS NO TARGET");
                //}
                    break;
            case Chomper_States.EatingBlock:
                break;
        }
    }

    private GameObject GetClosestBlock()
    {
        return BlockStats.Instance.blockArray.FindClosest(transform.position);
        //float distToBlock;
        //GameObject closestBlock = null;
        //float closestDist = 100f;
        //foreach (GameObject block in GameObject.FindGameObjectsWithTag("Block"))
        //{
        //    distToBlock = Vector3.Distance(transform.position, block.transform.position);
        //    if (distToBlock < closestDist)
        //    {
        //        closestDist = distToBlock;
        //        closestBlock = block;
        //    }
        //}

        //return closestBlock;
    }


    private void OnCollisionStay(Collision context)
    {
        if (context.gameObject.tag == "Block" &&  !chomperAnimator.GetBool("hitting"))
        {
            chomperAnimator.SetBool("hitting", true);
            if (context.gameObject.activeSelf) StartCoroutine(DestroyBlock(context.gameObject)); 
     
            //print("eating block");
            SFXManager.Instance.PlayCrush();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            Instantiate(eatParticles, transform.position, Quaternion.identity);
            SFXManager.Instance.PlayCrush();
            GameEvents.KilledMob(gameObject.name);
            Destroy(gameObject);
        }
        
    }

    IEnumerator DestroyBlock(GameObject block)
    {
        yield return new WaitForSeconds(0.7f);
        GameEvents.BlockDepawned(block);
        if (eatParticles) Instantiate(eatParticles, transform.position, Quaternion.identity);
        chomperAnimator.SetBool("hitting", false);
    }
}
