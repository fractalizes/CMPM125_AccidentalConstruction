using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Unity.Collections.AllocatorManager;

public class BlockArray
{
    public List<GameObject> list;
    public BlockArray() {
        list = new List<GameObject>();
        GameEvents.onBlockSpawn += Add;
        GameEvents.onBlockDespawn += Remove;
    }

    private void Add(GameObject obj)
    {
        list.Add(obj);
    }

    private void Remove(GameObject obj)
    {
        list.Remove(obj);
    }

    public void Clear()
    {
        for(int i = list.Count-1; i >= 0; i--)
        {
            GameEvents.BlockDepawned(list.ElementAt(i));
        }
    }
    public GameObject FindClosest(Vector3 position) // cool solution to this problem: https://stackoverflow.com/questions/2736236/how-to-use-linq-to-find-the-minimum
    {
        if(list.Count == 0) return null;
        return list.Aggregate((curBlock, nextBlock) =>
            Vector3.Distance(curBlock.transform.position, position) < Vector3.Distance(nextBlock.transform.position, position) ? curBlock : nextBlock);
    }
}
