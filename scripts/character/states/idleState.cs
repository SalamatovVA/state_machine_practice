using UnityEngine;

public class idleState : baseState
{
    public idleState(stateManager context, triangleStateFactory factory):base(context, factory){
        EnterState();
    }
    public override void EnterState() {
        Ctx.colorChange(Ctx.idleColor);
        Debug.Log("Idle Triangle");
        
    }
    public override void UpdateState() { }

    public override void Clicked() {
        SwitchState(Factory.Move());
    }

    public override void Perform() { }
}
