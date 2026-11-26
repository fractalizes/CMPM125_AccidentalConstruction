using UnityEngine;
using UnityEngine.UI;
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
    }

    private void OnDestroy()
    {
        GameEvents.onRoundStart -= ResetStats;
        GameEvents.onBlockSpawn -= addPoint;
        GameEvents.onBlockDespawn -= removePoint;
        GameEvents.onCorrectScore -= UpdateCorrect;
        GameEvents.onIncorrectScore -= UpdateWrong;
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
    }


    public int GetCorrect()
    {
        return correctCount;
    }
}
