using UnityEngine;

public class circleRunState : circleBaseState
{
    public circleRunState(circleStateMachine currentContext, circleStateFactory circleStateFactory) : base(currentContext, circleStateFactory)
    {
    }
    public override void EnterState(){}
    public override void UpdateState() {
        CheckSwitchState();
    }
    public override void Clicked(){}
    public override void InitializeSubState(){}
    public override void CheckSwitchState() {
        if (Ctx.IsRunPressed)
        {
            SwitchState(Factory.Walk());
        }
    }
    public override void ExitState() { }
}
