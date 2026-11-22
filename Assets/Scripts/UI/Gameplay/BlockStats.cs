using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BlockStats : MonoBehaviour
{
    public static BlockStats Instance { get; private set;  }
    [Header("Counters")]
    [SerializeField] private Text existingText;
    [SerializeField] private Text correctText;
    [SerializeField] private Text wrongText;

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
    }

    public void UpdateExisting(int howMany)
    {
        // TODO
    }   

    public void UpdateCorrect(int howMany)
    {
        // TODO
    }

    public void UpdateWrong(int howMany)
    {
        // TODO
    }
}
