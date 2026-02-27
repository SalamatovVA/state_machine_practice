using UnityEngine;

public abstract class baseState
{
    public abstract void EnterState(stateManager triangle);
    public abstract void UpdateState(stateManager triangle);

    public abstract void Clicked(stateManager triangle);
}
