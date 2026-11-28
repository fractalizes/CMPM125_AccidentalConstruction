using UnityEngine;
using TMPro;

public class AchievementPopup : MonoBehaviour
{
    [Header("[== REFERENCES ==]")]
    [SerializeField] private CanvasGroup group;
    [SerializeField] private TMP_Text achievementTitle;    
    [SerializeField] private TMP_Text achievementDescription;

    private void Awake()
    {
        group.alpha = 0f;
    }

    public void Initialize(string title, string description)
    {
        achievementTitle.text = title;
        achievementDescription.text = description;
        Display();
    }

    public void Display()
    {
        group.alpha = 1f;
    }

    public void Hide()
    {
        group.alpha = 0f;
    }
}
