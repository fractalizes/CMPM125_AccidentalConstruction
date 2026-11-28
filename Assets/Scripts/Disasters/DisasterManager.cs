using UnityEngine;

public class DisasterManager : MonoBehaviour
{
    private DisasterState disaster;
    [SerializeField] private DisasterTable disasterTable;
    [SerializeField] public GameObject[] disasterMobs;
    private static DisasterManager _instance;
    public static DisasterManager Instance {  get { return _instance; } }

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            _instance = this;
        }

        AddDisastersToTable();
        GameEvents.onRoundStart += SetupDisaster;
        GameEvents.onRoundEnd += RemoveDisaster;
    }

    private void OnDestroy()
    {
        GameEvents.onRoundStart -= SetupDisaster;
        GameEvents.onRoundEnd -= RemoveDisaster;
    }

    void Update()
    {
        disaster?.UpdateDisaster();
    }

    private void RollDisaster()
    {
        disaster = disasterTable.newDisaster();
    }

    //add new disasters here; if there is only 1, rarity has to be common or it'll break
    private void AddDisastersToTable()
    {
        disasterTable.AddDisaster(new Chompers(), Item.Rarity.Common);
    }

    private void SetupDisaster(bool NewStructure)
    {
        RollDisaster();
        disaster.OnAwake();
        GameEvents.SummonDisaster(disaster);
    }

    private void RemoveDisaster()
    {
        disaster.EndDisaster();
    }
}
