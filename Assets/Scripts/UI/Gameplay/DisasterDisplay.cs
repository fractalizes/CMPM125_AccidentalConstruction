using TMPro;
using UnityEngine;

public class DisasterDisplay : MonoBehaviour
{
    [Header("[References]")]
    [SerializeField] private TextMeshProUGUI disasterDisplay;
    //private string disasterName = "Bottom Text";

    void Awake()
    {
        GameEvents.DisasterChosen += GetDisasterName;
        GameEvents.onRoundEnd += HideName;

        GameObject text = gameObject;
        RectTransform rect = text.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(1000f, 75f);
        rect.anchoredPosition = new Vector3(0, 218, 0);
        disasterDisplay = text.AddComponent<TextMeshProUGUI>();
        disasterDisplay.alignment = TextAlignmentOptions.Center;
        disasterDisplay.color = new Color32(224, 64, 64, 255);
    }

    private void OnDestroy()
    {
        GameEvents.DisasterChosen -= GetDisasterName;
        GameEvents.onRoundEnd -= HideName;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void GetDisasterName(DisasterState disaster)
    {
        disasterDisplay.text = "Disaster: " + disaster.name;
        disasterDisplay.gameObject.SetActive(true);
    }

    private void HideName()
    {
        disasterDisplay.text = " ";
        disasterDisplay.gameObject.SetActive(false);
    }
}
