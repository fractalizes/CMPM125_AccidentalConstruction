using System;
using UnityEngine;
public static class GameEvents
{
    // =============================================================================================== //
    // =====                                                                                     ===== //
    // =====                                                                                     ===== //
    // =====                                     GAME EVENTS                                     ===== //
    // =====                                                                                     ===== //
    // =====                                                                                     ===== //
    // =============================================================================================== //

    // structure events
    public static event Action<structurePattern> StructureChosen;

    // disaster event
    public static event Action<DisasterState> DisasterChosen;
    public static event Action<string> OnMobKilled;

    // gamestate events
    public static event Action<bool> onRoundStart; // true if new structure, false if not
    public static event Action onRoundEnd;
    public static event Action<float> onRoundIntermission;

    // itempooling
    public static event Action<GameObject> onBlockSpawn;
    public static event Action<GameObject> onBlockDespawn;

    // scoring
    public static event Action<int> onCorrectScore;
    public static event Action<int> onIncorrectScore;
    public static event Action<float> onAccuracyScore;

    // achievement specific
    public static event Action onCorrectBlockLanded;

    // =============================================================================================== //
    // =====                                                                                     ===== //
    // =====                                                                                     ===== //
    // =====                                     INVOKATIONS                                     ===== //
    // =====                                                                                     ===== //
    // =====                                                                                     ===== //
    // =============================================================================================== //

    // structure call
    public static void RaiseStructureChosen(structurePattern structure) => StructureChosen?.Invoke(structure);

    // disaster call
    public static void SummonDisaster(DisasterState disaster) => DisasterChosen?.Invoke(disaster);
    public static void KilledMob(string name) => OnMobKilled?.Invoke(name);

    // gamestate calls
    public static void StartRound(bool newStructure) => onRoundStart?.Invoke(newStructure); 
    public static void EndRound() => onRoundEnd?.Invoke();
    public static void RoundIntermission(float seconds) => onRoundIntermission?.Invoke(seconds);

    // itempooling
    public static void BlockSpawned(GameObject obj) => onBlockSpawn?.Invoke(obj);
    public static void BlockDepawned(GameObject obj) => onBlockDespawn?.Invoke(obj);

    // scoring
    public static void CorrectScore(int score) => onCorrectScore?.Invoke(score);
    public static void IncorrectScore(int score) => onIncorrectScore?.Invoke(score);
    public static void PlayerScore(float score) => onAccuracyScore?.Invoke(score);

    // achievement specific
    public static void CorrectBlockLanded() => onCorrectBlockLanded?.Invoke();
}
