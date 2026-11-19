using TMPro;
using UnityEngine;

public class UISystem : MonoBehaviour
{
    [Header("[== SYSTEM REFERENCES ==]")]
    [SerializeField] private TimerSystem timerSystem;

    [Header("[== OBJ REFERENCES ==]")]
    [SerializeField] private TMP_Text timerText;

    private void Start()
    {
        //timerSystem.StartTimerEvent.Invoke();
    }

    private void Update()
    {
        
    }
}
