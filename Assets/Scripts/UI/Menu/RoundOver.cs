using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class RoundOver : MonoBehaviour
{
    [SerializeField] CameraController cameraController;
    [Header("results")]
    [SerializeField] private TextMeshProUGUI resultsText; // the lines correct wrong accuracy overall
    [SerializeField] private TextMeshProUGUI gradeText; // letter grade based on accuracy

    private CanvasGroup roundOverGroup;

    private void Awake()
    {
        roundOverGroup = GetComponent<CanvasGroup>();
        GameEvents.onRoundStart += RemoveRoundOverMenu;
        GameEvents.onRoundEnd += DisplayRoundOverMenu;
    }

    private void OnDestroy()
    {
        GameEvents.onRoundStart -= RemoveRoundOverMenu;
        GameEvents.onRoundEnd -= DisplayRoundOverMenu;
        Time.timeScale = 1f;
    }

    private void Start()
    {
        RemoveRoundOverMenu(true);
    }

    private void RemoveRoundOverMenu(bool discardedBool)
    {
        roundOverGroup.alpha = 0;
        roundOverGroup.interactable = false;
        roundOverGroup.blocksRaycasts = false;
        cameraController.changeCamState(true);
        Time.timeScale = 1f;
    }

    private void DisplayRoundOverMenu()
    {
        roundOverGroup.alpha = 1;
        roundOverGroup.interactable = true;
        roundOverGroup.blocksRaycasts = true;
        cameraController.changeCamState(false);
        // Time.timeScale = 0f;
        StartCoroutine(ShowResults());
    }

    private IEnumerator ShowResults()
    {
        yield return null;

        BlockStats stats = BlockStats.Instance;
        if (stats == null) yield break;

        float roundAccuracy = stats.GetRoundAccuracy();
        float overallAccuracy = stats.GetOverallAccuracy();

        if (resultsText != null)
        {
            resultsText.text = "Correct: " + stats.GetCorrect() + "    Wrong: " + stats.GetWrong() + "\n" +
                "Round accuracy: " + Mathf.RoundToInt(roundAccuracy) + "%\n" + "Overall: " + Mathf.RoundToInt(overallAccuracy) + "%";
        }

        if (gradeText != null)
        {
            gradeText.text = GetGrade(roundAccuracy);
        }
    }

    private string GetGrade(float accuracy)
    {
        if (accuracy >= 100f) return "S";
        if (accuracy >= 80f) return "A";
        if (accuracy >= 60f) return "B";
        if (accuracy >= 40f) return "C";
        return "D"; // anything under 40
    }


    // TODO replace with next round logic!
    // simple round logic -Branson 11/21
    public void NextRound()
        //=> SceneManager.LoadSceneAsync("Prototype");
        {
            //Debug.Log("testing!");
            GameEvents.StartRound(true);
    }

    public void RestartRound()
        //=> SceneManager.LoadSceneAsync("Prototype");
        {
            //Debug.Log("testing!!!!");
            GameEvents.StartRound(false);
        }

    public void QuitGame()
        => Application.Quit();
}
