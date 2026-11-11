using NUnit.Framework;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

[CreateAssetMenu(fileName = "LootTable", menuName = "Scriptable Objects/LootTable")]
public class LootTable : ScriptableObject
{
    //https://youtu.be/PVOVIxNxxeQ?si=MebGyyO7IILOteM6 for info on ScriptableObject use & https://on.unity.com/33PzcJR
    [SerializeField] private WeightedItem[] table;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        
    }

    // Update is called once per frame
    void OnEnable()
    {
        
    }

    void OnDisable()
    {

    }

    public GameObject dropItem()
    {
        GameObject drop = null;
        int index = 0;
        float slot = table[0].getWeight();
        float diceRoll = Random.Range(0.0f, 1.0f);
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
        return drop;
    }
}
