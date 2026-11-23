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
    private int existingCount = 0;
    private int correctCount = 0;
    private int wrongCount = 0;
    public BlockArray blockArray;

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
        existingCount++;
        existingText.text = existingCount.ToString();
    }
    private void removePoint(GameObject throwaway)
    {
        existingCount--;
        existingText.text = existingCount.ToString();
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
        //existingCount and correctCount account for themselves when blocks are removed
        UpdateWrong(-wrongCount);
    }

    public int GetCorrect()
    {
        return correctCount;
    }
}
