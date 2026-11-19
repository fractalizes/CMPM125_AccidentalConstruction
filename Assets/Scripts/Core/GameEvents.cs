using System;
public static class GameEvents
{
    public static event Action<structurePattern> StructureChosen;
    public static event Action onRoundStart;
    public static event Action onRoundEnd;
    public static event Action<float> onRoundIntermission;
    public static void RaiseStructureChosen(structurePattern structure) => StructureChosen?.Invoke(structure);
    public static void StartRound() => onRoundStart?.Invoke(); 
    public static void EndRound() => onRoundEnd?.Invoke();
    public static void RoundIntermission(float seconds) => onRoundIntermission?.Invoke(seconds);
}