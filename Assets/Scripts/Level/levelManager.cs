using System.Collections;
using UnityEngine;

public class LevelManager : MonoBehaviour
{

    [Header("Structures")]
    [SerializeField] private structurePattern[] possibleStructures; // ava added 11/21 to hold all the possible structures for the round
    [SerializeField] private Transform pointShow; // hold point where struct displayed
    public BlockSpawn blockSpawn;
    public structurePattern CurrentStructure {get; private set;}
    private GameObject currentDisplay;

    void Awake()
    {
        GameStateManager.Instance.levelManager = this;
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
        // Kevin. added play music
        MusicManager.Instance.PlayMain();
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
        if (pointShow != null)
        {
            spawnParent = pointShow;
        } else {
            spawnParent = transform; }
        currentDisplay = Instantiate(structure.prefab, spawnParent.position, spawnParent.rotation, spawnParent); // this line is to spawn the prefab
        
    }

    public string[] ListStructures()
    {
        string[] structList = new string[possibleStructures.Length];
        for (int i = 0; i < possibleStructures.Length; i++)
            structList[i] = possibleStructures[i].name;

        return structList;
    }
}