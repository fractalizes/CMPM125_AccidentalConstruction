using UnityEngine;

public interface DisasterState
{
    public abstract void OnAwake();
    public abstract void UpdateDisaster();
    public abstract void EndDisaster();
}
