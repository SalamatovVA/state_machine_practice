using UnityEngine;
using UnityEngine.EventSystems;

public class movingState : baseState
{
    public movingState(stateManager context, triangleStateFactory factory) : base(context, factory) {
        EnterState();
    }
    public override void EnterState() {
        Ctx.colorChange(Ctx.moveColor);
        Debug.Log("Moveing Triangle");
    }
    public override void UpdateState() { }
    public override void Clicked() {
        SwitchState(Factory.Attack());
    }
    public override void Perform()
    {
        Ctx.moveHandler.TryMove();
    }
}
