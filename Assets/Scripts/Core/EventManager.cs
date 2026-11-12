using Unity.VisualScripting;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    //public GameEvents GameEvents; //cannot declare variable of static type :<
    private static EventManager _instance;

    private bool testTrigger; //will remove, tesitng purposes only
    public static EventManager Instance { get { return _instance; } }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            _instance = this;
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MovementManager.Instance.PlayerController.OnMove += doEvent;
    }

    private void OnEnable()
    {
        
    }

    private void OnDisable()
    {
        MovementManager.Instance.PlayerController.OnMove -= doEvent;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject == MovementManager.Instance.player)
        {
            testTrigger = !testTrigger;
        }
    }

    public void doEvent()
    {
        if (testTrigger)
        {
            print($"I am at {MovementManager.Instance.player.transform.position}!");
        }
    }
}
