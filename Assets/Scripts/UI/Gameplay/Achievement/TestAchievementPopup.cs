using UnityEngine;

// note from ian:
// this script should NOT be used in the main game!
// only for testing achievementpopup!
public class TestAchievementPopup : MonoBehaviour
{
    [SerializeField] private string title;
    [SerializeField] private string description;

    private AchievementSystem achievementSystem;

    private void Start()
    {
        achievementSystem = FindFirstObjectByType<AchievementSystem>();
        if (!achievementSystem) return;

        achievementSystem.CreateAchievementPopup(
            title: title,
            description: description
        );
    }
}
