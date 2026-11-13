using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class TimerSystem : MonoBehaviour
{
    [Header("[== SETTINGS ==]")]
    [SerializeField] private float startTime = 30f;

    private TMP_Text timerText;
    private float timer;
    private bool start = false;

    private UnityEvent startTimerEvent;
    private UnityEvent timerFinishedEvent;
    public UnityEvent TimerFinishedEvent => timerFinishedEvent;
    public UnityEvent StartTimerEvent => startTimerEvent;

    private void Awake()
    {
        if (timerFinishedEvent == null) timerFinishedEvent = new UnityEvent();
        if (startTimerEvent == null) startTimerEvent = new UnityEvent();
        timerFinishedEvent.AddListener(timerFinished);
        startTimerEvent.AddListener(startTimer);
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
        if (!start) return;

        if (timer > 0)
        {
            timer -= Time.deltaTime;
            FormatTimerText(timer);
        }
        else
        {
            timer = 0;
            start = false;
            timerFinishedEvent.Invoke();
        }
    }

    private void FormatTimerText(float timeToDisplay)
    {
        timeToDisplay = Mathf.Max(0, timeToDisplay);
        int minutes = Mathf.FloorToInt(timeToDisplay / 60);
        int seconds = Mathf.FloorToInt(timeToDisplay % 60);
        timerText.text = string.Format("Time to Recreate Structure: {0:00}:{1:00}", minutes, seconds);
    }

    private void startTimer()
        => start = true;

    private void timerFinished()
    {
        timerText.text = "TIME IS UP!";
        timerText.color = Color.red;
    }
}