using System.Collections;
using TMPro;
using UnityEngine;

public class TimerSystem : MonoBehaviour
{
    [Header("[== REFERENCES ==]")]
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private BarTimer barTimer;

    [Header("[== SETTINGS ==]")]
    [SerializeField] private float startTime = 30f;
    [SerializeField] private Color startColor = Color.white;
    [SerializeField] private Color endColor = Color.red;

    private float timer;
    private float elapsed = 0f;
    private bool countdownPlayed = false;
    /*
    private bool start = false;

    private UnityEvent startTimerEvent;
    private UnityEvent timerFinishedEvent;
    public UnityEvent TimerFinishedEvent => timerFinishedEvent;
    public UnityEvent StartTimerEvent => startTimerEvent;
    */

    private void Awake()
    {
        /*
        if (timerFinishedEvent == null) timerFinishedEvent = new UnityEvent();
        if (startTimerEvent == null) startTimerEvent = new UnityEvent();
        timerFinishedEvent.AddListener(timerFinished);
        startTimerEvent.AddListener(startTimer);
        */
        GameEvents.onRoundStart += StartTimer;
        GameEvents.onRoundEnd += TimerFinished;
    }

    private void OnDestroy()
    {
        GameEvents.onRoundStart -= StartTimer;
        GameEvents.onRoundEnd -= TimerFinished;
    }

    private void Start()
    {
        timer = startTime;
        FormatTimerText(timer);
    }

    private void Update()
    {
        UpdateTimer();
        UpdateUI();
    }

    private void UpdateTimer()
    {
        if (!gameStatePlay && !gameStateGameOver) return;

        if (timer > 0)
        {
            timer -= Time.deltaTime;
            elapsed += Time.deltaTime;
            FormatTimerText(timer);
        }
        else
        {
            timer = 0;
            if (gameStatePlay) GameEvents.EndRound();
        }
    }

    private void UpdateUI()
    {
        float timerProgress = 1 - Mathf.Clamp01(elapsed / startTime);
        barTimer.SetFillAmount(timerProgress);

        // convert rgb (red, green, blue) values
        // into hsv (hue, saturation, value) values
        Color.RGBToHSV(
            startColor,
            out float startHue,
            out float startSaturation,
            out float startLight
        );
        Color.RGBToHSV(
            endColor,
            out float endHue,
            out float endSaturation,
            out float endLight
        );

        // calculate new lerp values
        float
            hue = Mathf.LerpAngle(
                endHue,
                startHue,
                timerProgress
            ),
            saturation = Mathf.Lerp(
                endSaturation,
                startSaturation,
                timerProgress
            ),
            light = Mathf.Lerp(
                endLight,
                startLight,
                timerProgress
            );
        
        Color progressColor = Color.HSVToRGB(
            hue,
            saturation,
            light
        );
        timerText.color = progressColor;
        barTimer.SetColor(progressColor);
    }

    private void FormatTimerText(float timeToDisplay)
    {
        timeToDisplay = Mathf.Max(0, timeToDisplay);
        int minutes = Mathf.FloorToInt(timeToDisplay / 60);
        int seconds = Mathf.FloorToInt(timeToDisplay % 60);
        string displayText = gameStatePlay
            ? string.Format("Time to Recreate Structure: {0:00}:{1:00}", minutes, seconds)
            : string.Format("Intermission: {0:00}:{1:00}", minutes, seconds);
        timerText.text = displayText;
    }

    private void StartTimer(bool discardedBool)
    {
        timer = startTime;
        elapsed = 0f;
    }

    private void TimerFinished()
        => StartCoroutine(finishText());

    IEnumerator finishText()
    {
        timerText.text = "TIME IS UP!";
        timerText.color = Color.red;
        yield return new WaitForSeconds(3);
        //GameEvents.RoundIntermission(GameStateManager.Instance.intermissionTime);
        timerText.text = " ";
        timerText.color = Color.white;
        //timer = GameStateManager.Instance.intermissionTime;
    }

    private bool gameStatePlay
        => GameStateManager.Instance.IsState(GameStateManager.GameState.Play);
        // => GameStateManager.Instance.state == GameStateManager.GameState.Play;

    private bool gameStateGameOver
        => GameStateManager.Instance.IsState(GameStateManager.GameState.GameOver);
        // => GameStateManager.Instance.state == GameStateManager.GameState.GameOver;
}
