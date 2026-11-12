using UnityEngine;

[CreateAssetMenu(fileName = "StructureTable", menuName = "Scriptable Objects/StructureTable")]
public class StructureTable : LootTable
{
    [SerializeField] private structurePattern[] structureTable;

    public override GameObject dropItem()
    {
        int index = Random.Range(0, structureTable.Length);
        return structureTable[index].prefab;
    }
}
