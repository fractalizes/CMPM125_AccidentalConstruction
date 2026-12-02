//ian file
using UnityEngine;
using System.Collections.Generic;

public class AchievementSystem : MonoBehaviour
{
    public class Achievement
    {
        public string title { get; private set; }
        public string description { get; private set; }
        public AchievementPopup popup { get; private set; }
        public bool earned { get; private set; } = false;

        public Achievement(string title, string description)
        {
            this.title = title;
            this.description = description;
        }

        public void SetPopup(AchievementPopup popup)
            => this.popup = popup;
    }

    [Header("[== REFERENCES ==]")]
    [SerializeField] private AchievementPopup achievementPrefab;
    [SerializeField] private Transform canvasTransform;

    private List<Achievement> achievements = new();

    private void Awake()
    {
        GameEvents.onCorrectScore += FirstCorrectBlock;
    }

    private void OnDestroy()
    {
        GameEvents.onCorrectScore -= FirstCorrectBlock;
    }

    private void FirstCorrectBlock(int val)
    {
        foreach (Achievement a in achievements)
            if (a.title == "First Steps") return;

        CreateAchievementPopup(
            new Achievement(
                title: "First Steps",
                description: "You landed your first correct block!"
            )
        );
    }

    public void CreateAchievementPopup(Achievement achievement)
    {
        AchievementPopup popup = Instantiate(
            achievementPrefab,
            canvasTransform,
            false
        );
        achievement.SetPopup(popup);

        achievements.Add(achievement);
        popup.Initialize(
            title: achievement.title,
            description: achievement.description
        );
    }
}
