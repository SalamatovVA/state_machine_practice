
using UnityEngine;

public abstract class baseState
{
    private stateManager _ctx;
    private triangleStateFactory _factory;
    protected stateManager Ctx { get { return _ctx; } }
    protected triangleStateFactory Factory { get { return _factory; } }
    public baseState(stateManager context, triangleStateFactory factory) {
        _ctx = context;
        _factory = factory;
    }
    public abstract void EnterState();
    public abstract void UpdateState();

    public abstract void Clicked();
    public abstract void Perform();

    protected void SwitchState(baseState newState)
    {
        Ctx.currentState = newState;
    }
}
