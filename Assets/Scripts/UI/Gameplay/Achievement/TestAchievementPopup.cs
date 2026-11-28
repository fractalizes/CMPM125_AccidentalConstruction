using UnityEngine;

// note from ian:
// this script should NOT be used in the main game!
// only for testing achievementpopup!
// also showcases how to call the initialization of achievements
public class TestAchievementPopup : MonoBehaviour
{
    [SerializeField] private string title = "Mitya";
    [SerializeField] private string description
        = "Handing in paperwork this late is practically the same as handing it in tomorrow. So, tomorrow it is! Good night!";

    private AchievementSystem achievementSystem;

    private void Start()
    {
        if (!(achievementSystem = FindFirstObjectByType<AchievementSystem>())) return;

        AchievementSystem.Achievement achievement
            = new AchievementSystem.Achievement(
                title: title,
                description: description
            );
        achievementSystem.CreateAchievementPopup(achievement);
    }
}
