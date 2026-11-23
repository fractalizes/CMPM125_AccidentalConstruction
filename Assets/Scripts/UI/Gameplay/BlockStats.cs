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

        GameEvents.onBlockSpawn += addPoint;
        GameEvents.onBlockDespawn += removePoint;
    }

    private void OnDestroy()
    {
        GameEvents.onBlockSpawn -= addPoint;
        GameEvents.onBlockDespawn -= removePoint;
    }

    private void addPoint(GameObject throwaway) => existingCount++;
    private void removePoint(GameObject throwaway) => existingCount--;
    public void UpdateExisting(int changeVal) //depreciated 11/23; updates via events now - Branson
    {
        existingCount += changeVal;
        existingText.text = existingCount.ToString();
    }

    public void UpdateCorrect(int changeVal)
    {
        // TODO
    }

    public void UpdateWrong(int changeVal)
    {
        // TODO
    }

    public void ResetStats()
    {

    }
}
