using UnityEngine;

public interface DisasterState
{
    public abstract string name { get; }
    public abstract void OnAwake();
    public abstract void UpdateDisaster();
    public abstract void EndDisaster();
}
