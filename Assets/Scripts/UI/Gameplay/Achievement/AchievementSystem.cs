//ian file
using UnityEngine;
using System.Collections.Generic;

public class AchievementSystem : MonoBehaviour
{
    public class Achievement
    {
        public string title { get; private set; }
        public string description { get; private set; }
        public bool earned { get; private set; } = false;

        public Achievement(string title, string description)
        {
            this.title = title;
            this.description = description;
        }
    }

    [Header("[== REFERENCES ==]")]
    [SerializeField] private AchievementPopup achievementPrefab;
    [SerializeField] private Transform canvasTransform;

    private List<AchievementPopup> achievementPopups = new();

    public void CreateAchievementPopup(Achievement achievement)
    {
        AchievementPopup popup = Instantiate(
            achievementPrefab,
            canvasTransform,
            false
        );

        achievementPopups.Add(popup);
        popup.Initialize(
            title: achievement.title,
            description: achievement.description
        );
    }
}
