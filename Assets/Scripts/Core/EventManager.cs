using Unity.VisualScripting;
using UnityEngine;

//redundant with GameEvents.cs; possibly delete
public class EventManager : MonoBehaviour
{
    //public GameEvents GameEvents; //cannot declare variable of static type :<
    private static EventManager _instance;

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

    public void doEvent()
    {

    }
}
