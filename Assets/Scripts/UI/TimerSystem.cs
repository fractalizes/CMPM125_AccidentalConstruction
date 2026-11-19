using System.Collections;
using TMPro;
using UnityEngine;

public class TimerSystem : MonoBehaviour
{
    [Header("[== SETTINGS ==]")]
    [SerializeField] private float startTime = 30f;

    private TMP_Text timerText;
    private float timer;
    //private bool start = false;

    //private UnityEvent startTimerEvent;
    //private UnityEvent timerFinishedEvent;
    //public UnityEvent TimerFinishedEvent => timerFinishedEvent;
    //public UnityEvent StartTimerEvent => startTimerEvent;

    private void Awake()
    {
        //if (timerFinishedEvent == null) timerFinishedEvent = new UnityEvent();
        //if (startTimerEvent == null) startTimerEvent = new UnityEvent();
        //timerFinishedEvent.AddListener(timerFinished);
        //startTimerEvent.AddListener(startTimer);
        GameEvents.onRoundStart += startTimer;
        GameEvents.onRoundEnd += timerFinished;
    }

    private void OnDestroy()
    {
        GameEvents.onRoundEnd -= timerFinished;
        GameEvents.onRoundStart -= startTimer;
    }

    private void Start()
    {
        timerText = GetComponent<TMP_Text>();
        timer = startTime;
        FormatTimerText(timer);
    }

    private void Update()
    {
        UpdateTimer();
    }

    private void UpdateTimer()
    {
        if (GameStateManager.Instance.state != GameStateManager.GameState.Play && GameStateManager.Instance.state != GameStateManager.GameState.RoundOver) return;

        if (timer > 0)
        {
            timer -= Time.deltaTime;
            FormatTimerText(timer);
        }
        else
        {
            timer = 0;
            if (GameStateManager.Instance.state == GameStateManager.GameState.Play)
                GameEvents.EndRound();
        }
    }

    private void FormatTimerText(float timeToDisplay)
    {
        timeToDisplay = Mathf.Max(0, timeToDisplay);
        int minutes = Mathf.FloorToInt(timeToDisplay / 60);
        int seconds = Mathf.FloorToInt(timeToDisplay % 60);
        string displayText = GameStateManager.Instance.state == GameStateManager.GameState.Play ? 
            string.Format("Time to Recreate Structure: {0:00}:{1:00}", minutes, seconds) : string.Format("Intermission: {0:00}:{1:00}", minutes, seconds);
        timerText.text = displayText;
    }

    private void startTimer()
        => timer = startTime;

    private void timerFinished()
    {
        StartCoroutine(finishText());
    }

    IEnumerator finishText()
    {
        timerText.text = "TIME IS UP!";
        timerText.color = Color.red;
        yield return new WaitForSeconds(3);
        GameEvents.RoundIntermission(GameStateManager.Instance.intermissionTime);
        timerText.text = " ";
        timerText.color = Color.white;
        timer = GameStateManager.Instance.intermissionTime;
    }
}