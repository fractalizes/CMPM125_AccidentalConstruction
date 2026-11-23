using System.Collections;
using UnityEngine;

public class LevelManager : MonoBehaviour
{

    [Header("Structures")]
    [SerializeField] private structurePattern[] possibleStructures;
    [SerializeField] private Transform displayPoint;
    public BlockSpawn blockSpawn;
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
        GameEvents.StartRound(true);
    }

    public void StartRound(bool useNewStructure)
    {
        GameStateManager.Instance.state = GameStateManager.GameState.Play;
        //Clear any existing blocks
        BlockStats.Instance.blockArray.Clear();
        if (possibleStructures == null)
        {
            Debug.LogError("missing struct", this);
            return; }

        // ava: pick rand. struct from array
        //Branson 11/21 added conditional
        if (useNewStructure)
        {
            int numberOfStructures = possibleStructures.Length;
            int randomIndex = Random.Range(0, numberOfStructures);
            CurrentStructure = possibleStructures[randomIndex]; // ava added - always replace the structure with the new random pick
        }
        Debug.Log("round started with structure " + CurrentStructure.displayName); // ava added - prints the chosen structure in the console so you can check it changes
        GameEvents.RaiseStructureChosen(CurrentStructure);
    }

    public void EndRound()
    {
        GameStateManager.Instance.state = GameStateManager.GameState.RoundOver;
    }

    private void RestartRound(float seconds) //assumed automatic restart sequence, probably no longer the case -B
    {
        if(seconds >= 0) //Branson: conditional so Intermission period can be indefinite
            StartCoroutine(IRestartRound(seconds));
    }
    private IEnumerator IRestartRound(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        GameEvents.StartRound(true);
    }

    private void ShowStructure(structurePattern structure)
    {
        //destroy struct
        if (currentDisplay != null)
        {
            Destroy(currentDisplay);
        }

        Transform spawnParent;
        if (displayPoint != null)
        {
            spawnParent = displayPoint;
        } else {
            spawnParent = transform; }
        currentDisplay = Instantiate(structure.prefab, spawnParent.position, spawnParent.rotation, spawnParent); // this line is to spawn the prefab
        
    }
}