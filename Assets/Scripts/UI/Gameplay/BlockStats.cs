using UnityEngine;
using TMPro;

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

    private void addPoint(GameObject throwaway)
    {
        RecalculateScore();
    }
    private void removePoint(GameObject throwaway)
    {
        RecalculateScore();
    }

    public void UpdateCorrect(int changeVal)
    {
        correctCount += changeVal;
        correctText.text = correctCount.ToString();
    }

    public void UpdateWrong(int changeVal)
    {
        wrongCount += changeVal;
        wrongText.text = wrongCount.ToString();
    }

    public void ResetStats(bool discardedBool)
    {
        float accuracyPercentage = existingCount == 0 ? 0 : (float)correctCount / existingCount * 100;
        GameEvents.PlayerScore(accuracyPercentage);
        RecalculateScore(); // a fresh count at round start puts every number back to the truth
    }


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
                GameEvents.CorrectBlockLanded();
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
