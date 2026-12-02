using UnityEngine;

public class AchievementFactory
{
    private AchievementSystem ParentSystem;
    public AchievementFactory(AchievementSystem AS)
    {
        ParentSystem = AS;
    }
    public void SubscribeAll()
    {
        GameEvents.onCorrectScore += FirstCorrectBlock;
        GameEvents.OnMobKilled += FirstEnemyStomp;
        GameEvents.onAccuracyScore += PerfectScore;
        GameEvents.onAccuracyScore += ZeroScore;
        GameEvents.StructureChosen += FirstOfThisStructure;
        GameEvents.DisasterChosen += RareDisaster;
    }

    public void UnsubscribeAll()
    {
        GameEvents.onCorrectScore -= FirstCorrectBlock;
        GameEvents.OnMobKilled -= FirstEnemyStomp;
        GameEvents.onAccuracyScore -= PerfectScore;
        GameEvents.onAccuracyScore -= ZeroScore;
        GameEvents.StructureChosen -= FirstOfThisStructure;
        GameEvents.DisasterChosen -= RareDisaster;
    }

    private void FirstCorrectBlock(int notUsed)
        => ParentSystem.AddAchievement(
            title: "First Steps!",
            description: "You landed your first correct block!"
        );

    private void FirstEnemyStomp(string _)
        => ParentSystem.AddAchievement(
            title: "Goomba Stomp",
            description: "STOMP STOMP STOMP!!"
        );

    private void PerfectScore(float score)
    {
        if (score != 100f) return;
        ParentSystem.AddAchievement(
            title: "Perfect!",
            description: "Sick moves you got there!"
        );
    }

    private void ZeroScore(float score)
    {
        if (score != 0) return;
        ParentSystem.AddAchievement(
            title: "Pure Garbage",
            description: "Wow, that is IMPRESSIVELY bad..."
        );
    }

    private void FirstOfThisStructure(structurePattern build)
    {
        string[] list = GameStateManager.Instance.levelManager.ListStructures();
        string buildName = build.name;
        bool check = false;
        foreach(string name in list)
        {
            if (name != buildName) continue;
            check = true;
        }
        //stop here if no matching name
        if (!check) return;

        ParentSystem.AddAchievement(
            title: $"Played {buildName}",
            description: "A new, shiny blueprint!"
        );
    }

    private void RareDisaster(DisasterState disaster)
    {
        if (disaster.name != "50 Chompers") return;
        ParentSystem.AddAchievement(
            title: $"That's Alot Of Damage!",
            description: "If 50 horse-sized Fifth graders...."
        );
    }
}
