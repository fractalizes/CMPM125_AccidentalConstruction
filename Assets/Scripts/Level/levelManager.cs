using UnityEngine;

public class LevelManager : MonoBehaviour
{

    [Header("Structures")]
    [SerializeField] private structurePattern[] possibleStructures;
    [SerializeField] private Transform displayPoint;
    public structurePattern CurrentStructure {get; private set;}
    private GameObject currentDisplay;
    private void Start()
    {
        StartRound();
    }

    public void StartRound()
    {
        GameStateManager.Instance.state = GameStateManager.GameState.Play;
        if (possibleStructures == null)
        {
            Debug.LogError("missing struct", this);
            return; }

        // ava: pick rand. struct from array
        int numberOfStructures = possibleStructures.Length;
        int randomIndex = Random.Range(0, numberOfStructures);
        CurrentStructure = possibleStructures[randomIndex];

        ShowStructure(CurrentStructure);
        GameEvents.RaiseStructureChosen(CurrentStructure);
    }

    private void ShowStructure(structurePattern structure)
    {
        //destroy struct
        if (currentDisplay != null)
        {
            Destroy(currentDisplay); }

        Transform spawnParent;
        if (displayPoint != null)
        {
            spawnParent = displayPoint;
        } else {
            spawnParent = transform; }
        currentDisplay = Instantiate(structure.prefab, spawnParent.position, spawnParent.rotation, spawnParent); // this line is to spawn the prefab
    }
}