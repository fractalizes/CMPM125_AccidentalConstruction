using System;
using UnityEngine;

//base class; holds an item GameObject, its getter/setters, and a rarity enum reference
public class Item
{
    [SerializeField] protected GameObject obj;
    public ItemData data;

    public enum Rarity
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary
    }

    public Item()
    {
        data = new ItemData();
        data.common = 0.6f;
        data.uncommon = 0.25f;
        data.rare = 0.1f;
        data.epic = 0.04f;
        data.legendary = 0.01f;
    }

    public GameObject getItem()
    {
        return obj;
    }

    public void setItem(GameObject item)
    {
        obj = item;
    }

    public class ItemData
    {
        public float common { get; set; }
        public float uncommon { get; set; }
        public float rare { get; set; }
        public float epic { get; set; }
        public float legendary { get; set; }
    }
}

//item with weighted chances
[Serializable]
public class WeightedItem : Item
{
    [SerializeField] private float weight;

    public WeightedItem(GameObject item, float rarity)
    {
        obj = item;
        weight = rarity;
    }

    public float getWeight()
    {
        return weight;
    }
}

//item, but uses the rarity system for weighting
[Serializable]
public class RareItem : Item
{
    [SerializeField] private Rarity rarity;

    public RareItem(GameObject item, Rarity tier) : base()
    {
        obj = item;
        rarity = tier;
    }

    public Rarity getRarity()
    {
        return rarity;
    }
}

//item that holds disaster instances rather than gameobjects
[Serializable]
public class DisasterSlot : Item
{
    [SerializeField] private DisasterState disaster;

    public DisasterSlot(GameObject item, DisasterState disaster)
    {
        obj = item;
        this.disaster = disaster;
    }

    public DisasterState getDisaster()
    {
        return disaster;
    }
}

//so you can set rareitem tables in the unity editor
[Serializable]
public class SerializableTable
{
    [SerializeField] public RareItem[] array;
    public SerializableTable()
    {
        array = new RareItem[0];
    }
}
