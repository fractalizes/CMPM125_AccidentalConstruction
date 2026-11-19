using System;
using System.Collections;
using UnityEngine;

public class LevelManager : MonoBehaviour
{

    [Header("Structures")]
    [SerializeField] private structurePattern[] possibleStructures;
    [SerializeField] private Transform displayPoint;
    [SerializeField] private float intermissionTime = 10f;
    public structurePattern CurrentStructure {get; private set;}
    private GameObject currentDisplay;

    void Awake()
    {
        GameEvents.StructureChosen += ShowStructure;
        GameEvents.onRoundStart += StartRound;
        GameEvents.onRoundEnd += EndRound;
        GameEvents.onRoundIntermission += RestartRound;
    }

    void OnDestroy()
    {
        GameEvents.StructureChosen -= ShowStructure;
        GameEvents.onRoundStart -= StartRound;
        GameEvents.onRoundEnd -= EndRound;
        GameEvents.onRoundIntermission -= RestartRound;
    }
    private void Start()
    {
        GameStateManager.Instance.intermissionTime = intermissionTime;
        GameEvents.StartRound();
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
        int randomIndex = UnityEngine.Random.Range(0, numberOfStructures);
        CurrentStructure ??= possibleStructures[randomIndex];

        GameEvents.RaiseStructureChosen(CurrentStructure);
    }

    public void EndRound()
    {
        GameStateManager.Instance.state = GameStateManager.GameState.RoundOver;
    }

    private void RestartRound(float seconds)
    {
        StartCoroutine(IRestartRound(seconds));
    }
    private IEnumerator IRestartRound(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        GameEvents.StartRound();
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