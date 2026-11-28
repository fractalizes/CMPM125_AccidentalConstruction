using UnityEngine;
using System.Collections.Generic;

public class AchievementSystem : MonoBehaviour
{
    [Header("[== REFERENCES ==]")]
    [SerializeField] private AchievementPopup achievementPrefab;
    [SerializeField] private Transform canvasTransform;

    private List<AchievementPopup> achievementPopups = new();

    public void CreateAchievementPopup(
        string title = "Title",
        string description = "Allan, please add details!"
    )
    {
        AchievementPopup popup = Instantiate(
            achievementPrefab,
            canvasTransform,
            false
        );

        popup.Initialize(
            title: title,
            description: description
        );
        popup.transform.SetParent(canvasTransform);
        achievementPopups.Add(popup);
    }
}
