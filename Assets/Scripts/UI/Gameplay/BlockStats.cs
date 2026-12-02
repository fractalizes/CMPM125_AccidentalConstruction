using TMPro;
using UnityEngine;
using static Unity.Collections.AllocatorManager;

public class BlockStats : MonoBehaviour
{
    public static BlockStats Instance { get; private set;  }
    [Header("Counters")]
    [SerializeField] private TextMeshProUGUI existingText;
    [SerializeField] private TextMeshProUGUI correctText;
    [SerializeField] private TextMeshProUGUI wrongText;
    [SerializeField] private TextMeshProUGUI accuracy;
    private int existingCount = 0;
    private int correctCount = 0;
    private int wrongCount = 0;

    private int targetCount = 0; //ava added, i did this one 18 19 and 20
    private int totalCorrect = 0;
    private int totalTargets = 0;
    [SerializeField] private TextMeshProUGUI overallAccuracyText;
    public BlockArray blockArray;
    [SerializeField] private StructureValidator validator;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        blockArray = new BlockArray();
        GameEvents.onRoundStart += ResetStats;
        GameEvents.onBlockSpawn += addPoint;
        GameEvents.onBlockDespawn += removePoint;
        GameEvents.onCorrectScore += UpdateCorrect;
        GameEvents.onIncorrectScore += UpdateWrong;

        //ava adding two lines below
        GameEvents.StructureChosen += OnStructureChosen;
        GameEvents.onRoundEnd += AddRoundToTotal;
    }

    private void OnDestroy()
    {
        GameEvents.onRoundStart -= ResetStats;
        GameEvents.onBlockSpawn -= addPoint;
        GameEvents.onBlockDespawn -= removePoint;
        GameEvents.onCorrectScore -= UpdateCorrect;
        GameEvents.onIncorrectScore -= UpdateWrong;

        //ava adding two below
        GameEvents.StructureChosen -= OnStructureChosen;
        GameEvents.onRoundEnd -= AddRoundToTotal;
    }

    public void UpdateExisting(int changeVal) //depreciated 11/23; updates via events now - Branson
    {
        existingCount += changeVal;
        existingText.text = existingCount.ToString();
    }

    private void addPoint(GameObject block)
    {
        existingCount++;
        existingText.text = existingCount.ToString();
        if (validator.IsCorrectCell(block.transform.position))
            GameEvents.CorrectScore(1);
        else
            GameEvents.IncorrectScore(1);
        //RecalculateScore();
    }
    private void removePoint(GameObject block)
    {
        existingCount--;
        existingText.text = existingCount.ToString();
        if (validator.IsCorrectCell(block.transform.position))
            GameEvents.CorrectScore(-1);
        else
            GameEvents.IncorrectScore(-1);
        //RecalculateScore();
    }

    public void UpdateCorrect(int changeVal)
    {
        correctCount += changeVal;
        correctText.text = correctCount.ToString();
        accuracy.text = "Accuracy: " + Mathf.RoundToInt(GetRoundAccuracy()) + "%";
    }

    public void UpdateWrong(int changeVal)
    {
        wrongCount += changeVal;
        wrongText.text = wrongCount.ToString();
        accuracy.text = "Accuracy: " + Mathf.RoundToInt(GetRoundAccuracy()) + "%";
    }

    public void ResetStats(bool discardedBool)
    {
        // Branson 11/2 updated to use targetCount
        float accuracyPercentage = existingCount == 0 ? 0 : (float)correctCount / targetCount * 100;
        GameEvents.PlayerScore(accuracyPercentage);
        RecalculateScore(); // a fresh count at round start puts every number back to the truth
    }

    // Branson 12/2 - Refactored to use the original events to keep score and enable achievement tracking
    private void RecalculateScore()
    {
        int landed = 0;
        int correct = 0;

        foreach (GameObject block in blockArray.list)
        {
            BlockFall fall = block.GetComponent<BlockFall>();
            if (fall == null || !fall.CanDestroy()) continue;
            // a - This is what stops floating blocks from being counted in the total

            landed++;
            if (validator != null && validator.IsCorrectCell(block.transform.position))
            {
                correct++;
            }
        }

        existingCount = landed;
        correctCount = correct;
        wrongCount = landed - correct;

        existingText.text = existingCount.ToString();
        correctText.text = correctCount.ToString();
        wrongText.text = wrongCount.ToString();
        //float accuracyPercentage = existingCount == 0 ? 0 : (float)correctCount / existingCount * 100;
        //accuracy.text = $"Accuracy: {accuracyPercentage:F0}%";

        if (accuracy != null)
        {
            accuracy.text = "Accuracy: " + Mathf.RoundToInt(GetRoundAccuracy()) + "%";
        }

    }

    private void OnStructureChosen(structurePattern structure)
    {
        targetCount = structure.BlockCount;
        RecalculateScore();
    }

    public float GetRoundAccuracy()
    {
        if (targetCount == 0) return 0f;
        return (float)correctCount / targetCount * 100f;
    }

    public float GetOverallAccuracy()
    {
        if (totalTargets == 0) return 0f;
        return (float)totalCorrect / totalTargets * 100f;
    }

    private void AddRoundToTotal()
    {
        totalCorrect = totalCorrect + correctCount;
        totalTargets = totalTargets + targetCount;
        if (overallAccuracyText != null)
        {
            overallAccuracyText.text = "Overall: " + Mathf.RoundToInt(GetOverallAccuracy()) + "%";
        }}


    public int GetCorrect()
    {
        return correctCount;
    }

    public int GetWrong()
    {
        return wrongCount;
    }

}
