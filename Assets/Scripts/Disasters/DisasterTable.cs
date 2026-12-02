using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

[CreateAssetMenu(fileName = "DisasterTable", menuName = "Scriptable Objects/DisasterTable")]
public class DisasterTable : ScriptableObject
{
    //holds each rarity tier
    private List<DisasterSlot>[] disasterTable = new List<DisasterSlot>[5];
    private Item reference = new Item();
    //attempt to let each rarity be serializable in editor, though didn't work out
    [SerializeField] private List<DisasterSlot> common;
    [SerializeField] private List<DisasterSlot> uncommon;
    [SerializeField] private List<DisasterSlot> rare;
    [SerializeField] private List<DisasterSlot> epic;
    [SerializeField] private List<DisasterSlot> legendary;

    void OnEnable()
    {
        //initialize disasterTable
        disasterTable[0] = common;
        disasterTable[1] = uncommon;
        disasterTable[2] = rare;
        disasterTable[3] = epic;
        disasterTable[4] = legendary;
        #if UNITY_EDITOR
                EditorApplication.playModeStateChanged += ResetTable;
        #endif
    }

    void OnDisable()
    {
    #if UNITY_EDITOR
            EditorApplication.playModeStateChanged -= ResetTable;
    #endif
    }

    //chooses  disaster from the table using rarity weights; disasters of same rarity have equal chance amongst each other
    public DisasterState newDisaster()
    {
        DisasterState disasterEvent = null;
        float diceRoll = Random.Range(0.0f, 1.0f);
        float total = 1.0f;
        for (int i = 0; i < disasterTable.Length; i++)
        {
            if (disasterTable[i].Count == 0)
            {
                total -= getRarity(i);
            }
        }
        if (diceRoll <= (reference.data.common / total) && disasterTable[0].Count != 0)
        {
            int pick = Random.Range(0, disasterTable[0].Count);
            disasterEvent = disasterTable[0][pick].getDisaster();
        }
        else if (diceRoll <= ((reference.data.common + reference.data.uncommon) / total) && disasterTable[1].Count != 0)
        {
            int pick = Random.Range(0, disasterTable[1].Count);
            disasterEvent = disasterTable[1][pick].getDisaster();
        }
        else if (diceRoll <= ((reference.data.common + reference.data.uncommon + reference.data.rare) / total) && disasterTable[2].Count != 0)
        {
            int pick = Random.Range(0, disasterTable[2].Count);
            disasterEvent = disasterTable[2][pick].getDisaster();
        }
        else if (diceRoll <= ((reference.data.common + reference.data.uncommon + reference.data.rare + reference.data.epic) / total) && disasterTable[3].Count != 0)
        {
            int pick = Random.Range(0, disasterTable[3].Count);
            disasterEvent = disasterTable[3][pick].getDisaster();
        }
        else if (diceRoll <= ((reference.data.common + reference.data.uncommon + reference.data.rare + reference.data.epic + reference.data.legendary) / total) && disasterTable[4].Count != 0)
        {
            int pick = Random.Range(0, disasterTable[4].Count);
            disasterEvent = disasterTable[4][pick].getDisaster();
        }

        return disasterEvent;
    }

    // interesting way of using switch, it's kinda like rust! https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/switch-expression
    private float getRarity(int rarity) => rarity switch
    {
        0 => reference.data.common,
        1 => reference.data.uncommon,
        2 => reference.data.rare,
        3 => reference.data.epic,
        4 => reference.data.legendary,
        _ => 0.0f
    };

    //allow to add disaster via code
    public void AddDisaster(DisasterState state, Item.Rarity rarity)
    {
        switch(rarity) {
            case Item.Rarity.Common: disasterTable[0].Add(new DisasterSlot(null, state)); break;
            case Item.Rarity.Uncommon: disasterTable[1].Add(new DisasterSlot(null, state)); break;
            case Item.Rarity.Rare: disasterTable[2].Add(new DisasterSlot(null, state)); break;
            case Item.Rarity.Epic: disasterTable[3].Add(new DisasterSlot(null, state)); break;
            case Item.Rarity.Legendary: disasterTable[4].Add(new DisasterSlot(null, state)); break;
        }
    }

    //solution found to reset scriptableobject https://stackoverflow.com/questions/75511979/return-a-scriptableobjects-original-value-after-quit-playmode-in-unity
    #if UNITY_EDITOR
    private void ResetTable(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.ExitingPlayMode)
        {
            foreach (List<DisasterSlot> list in disasterTable)
                list.Clear();
        }
    }
    #endif 
}
