using System;
public static class GameEvents
{
    public static event Action<structurePattern> StructureChosen;
    public static void RaiseStructureChosen(structurePattern structure) => StructureChosen?.Invoke(structure);
}