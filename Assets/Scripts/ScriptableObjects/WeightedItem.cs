using System;
using UnityEngine;

[Serializable]
public class WeightedItem
{
    [SerializeField] private GameObject obj;
    [SerializeField] private float weight;

    public WeightedItem(GameObject item, float rarity)
    {
        obj = item;
        weight = rarity;
    }

    public GameObject getItem()
    {
        return obj;
    }

    public float getWeight()
    {
        return weight;
    }
}
