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
    [SerializeField] private StructureValidator validator;

    private List<Achievement> achievements = new();
    private AchievementFactory initializer;
    private bool containsAchievement(string title)
        => achievements.Any(a => a.title == title);

    private void Awake()
    {
        initializer = new AchievementFactory(this);
        initializer.SubscribeAll();
    }

    private void OnDestroy()
    {
        initializer.UnsubscribeAll();
    }

    public void AddAchievement(string title, string description)
    {
        // if player already has achievement, return
        // we are not a charity! do not give duplicate achievements!
        if (containsAchievement(title)) return;

        Achievement achievement = new Achievement(
            title: title,
            description: description
        );
        CreateAchievementPopup(achievement);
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
