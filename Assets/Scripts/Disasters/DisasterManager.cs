using UnityEngine;

public class DisasterManager : MonoBehaviour
{
    private DisasterState disaster;
    [SerializeField] private DisasterTable disasterTable;
    public GameObject[] disasterMobs; //{ Chomper, Constrainer }
    public Material[] disasterMaterials; // { GridZone, Ice }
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

    //add new disasters here
    private void AddDisastersToTable()
    {
        disasterTable.AddDisaster(new IceyFloor(), Item.Rarity.Common);
        disasterTable.AddDisaster(new Chompers(), Item.Rarity.Common);
        disasterTable.AddDisaster(new ConstrainerDisaster(), Item.Rarity.Common);
        disasterTable.AddDisaster(new ChomperAndConstrainer(), Item.Rarity.Uncommon);
        disasterTable.AddDisaster(new FiftyChompers(), Item.Rarity.Legendary);
    }

    private void SetupDisaster(bool newDisaster)
    {
        if (newDisaster)
            RollDisaster();
        disaster.OnAwake();
        GameEvents.SummonDisaster(disaster);
    }

    private void RemoveDisaster()
    {
        disaster.EndDisaster();
    }
}
