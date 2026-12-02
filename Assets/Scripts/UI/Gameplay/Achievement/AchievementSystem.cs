//ian file
using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public class AchievementSystem : MonoBehaviour
{

    public class Achievement
    {
        public string title { get; private set; }
        public string description { get; private set; }
        public AchievementPopup popup { get; private set; }

        public Achievement(string title, string description)
        {
            this.title = title;
            this.description = description;
        }

        public void SetPopup(AchievementPopup popup)
            => this.popup = popup;
    }

    [Header("[== ACHIEVEMENT REFERENCES ==]")]
    [SerializeField] private AchievementPopup achievementPrefab;
    [SerializeField] private Transform canvasTransform;

    [Header("[== SYSTEM REFERENCES ==]")]
    [SerializeField] private BlockStats blockStats;
    [SerializeField] private StructureValidator validator;

    private List<Achievement> achievements = new();
    private bool containsAchievement(string title)
        => achievements.Any(a => a.title == title);

    private void Awake()
    {
        GameEvents.onCorrectBlockLanded += FirstCorrectBlock;
    }

    private void OnDestroy()
    {
        GameEvents.onCorrectBlockLanded -= FirstCorrectBlock;
    }

    private void FirstCorrectBlock()
    {
        // if player already has achievement, return
        // we are not a charity! do not give duplicate achievements!
        if (containsAchievement("First Steps!")) return;

        CreateAchievementPopup(
            new Achievement(
                title: "First Steps!",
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
