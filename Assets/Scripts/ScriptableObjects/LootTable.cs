//using NUnit.Framework;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;

//using UnityEditor;
//using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

[CreateAssetMenu(fileName = "LootTable", menuName = "Scriptable Objects/LootTable")]
public class LootTable : ScriptableObject
{
    //https://youtu.be/PVOVIxNxxeQ?si=MebGyyO7IILOteM6 for info on ScriptableObject use & https://on.unity.com/33PzcJR
    public WeightedItem[] table;
    private SerializableTable[] rareTable = new SerializableTable[5];
    private Item reference = new Item();
    [SerializeField] private SerializableTable common = new SerializableTable();
    [SerializeField] private SerializableTable uncommon = new SerializableTable();
    [SerializeField] private SerializableTable rare = new SerializableTable();
    [SerializeField] private SerializableTable epic = new SerializableTable();
    [SerializeField] private SerializableTable legendary = new SerializableTable();

    void Awake()
    {      
        
    }

    void OnEnable()
    {
        rareTable[0] = common;
        rareTable[1] = uncommon;
        rareTable[2] = rare;
        rareTable[3] = epic;
        rareTable[4] = legendary;
    }

    void OnDisable()
    {

    }

    public void newTable(int size)
    {
        if(table != null)
            table = new WeightedItem[size];
        else
            Debug.LogWarning($"table already exists for {table}");
    }

    public virtual GameObject dropItem() //please keep one table empty when using this
    {
        GameObject drop = null;
        float diceRoll = UnityEngine.Random.Range(0.0f, 1.0f);
        if (table.Length > 0)
        {
            int index = 0;
            float slot = table[0].getWeight();
            while (index < table.Length)
            {
                if (diceRoll <= slot)
                {
                    drop = table[index].getItem();
                    break;
                }
                else
                {
                    slot += table[index].getWeight();
                    index++;
                }
            }
        } // ava: branson add some comments here to explain this code pls
        else
        {
            float total = 1.0f;
            for(int i = 0; i < rareTable.Length; i++)
            {
                if (rareTable[i].array.Length == 0)
                {
                    total -= getRarity(i);
                }
            }
            if (diceRoll <= (reference.data.common / total))
            {
                int pick = UnityEngine.Random.Range(0, rareTable[0].array.Length);
                drop = rareTable[0].array[pick].getItem();
            }
            else if (diceRoll >= ((reference.data.common + reference.data.uncommon) / total))
            {
                int pick = UnityEngine.Random.Range(0, rareTable[1].array.Length);
                drop = rareTable[1].array[pick].getItem();
            }
            else if (diceRoll >= ((reference.data.common + reference.data.uncommon + reference.data.rare) / total))
            {
                int pick = UnityEngine.Random.Range(0, rareTable[2].array.Length);
                drop = rareTable[2].array[pick].getItem();
            }
            else if (diceRoll >= ((reference.data.common + reference.data.uncommon + reference.data.rare + reference.data.epic) / total))
            {
                int pick = UnityEngine.Random.Range(0, rareTable[3].array.Length);
                drop = rareTable[3].array[pick].getItem();
            }
            else if (diceRoll >= ((reference.data.common + reference.data.uncommon + reference.data.rare + reference.data.epic + reference.data.legendary) / total))
            {
                int pick = UnityEngine.Random.Range(0, rareTable[4].array.Length);
                drop = rareTable[4].array[pick].getItem();
            }
        }
        return drop;
    }

    // interesting way of using switch, it's kinda like rust! https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/switch-expression
    private float getRarity(int rarity) => rarity switch {
        0 => reference.data.common,
        1 => reference.data.uncommon,
        2 => reference.data.rare,
        3 => reference.data.epic,
        4 => reference.data.legendary,
        _ => 0.0f
    };
}
