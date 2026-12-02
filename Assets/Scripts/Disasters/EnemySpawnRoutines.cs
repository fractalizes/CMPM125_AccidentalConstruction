using System.Collections;

public abstract class EnemySpawnRoutines
{
    //remember to subscribe SpawnNew to a GameEvent
    public virtual void SpawnNew(string name)
    {
        CoroutineManager.Instance.Run(ISpawnNew(name));
    }

    protected abstract IEnumerator ISpawnNew(string name);
}
