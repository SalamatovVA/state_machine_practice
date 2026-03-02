using GameControl.Damage;
using UnityEngine;

public class attackingState : baseState
{
    public attackingState(stateManager context, triangleStateFactory factory) : base(context, factory) {
        EnterState();
    }
    public override void EnterState() {
        Ctx.colorChange(Ctx.attckColor);
        Debug.Log("Attack Triangle");
    }
    public override void UpdateState() { }
    public override void Clicked() {
        SwitchState(Factory.Idle());
    }
    public override void Perform() {
        
    }
}
