using UnityEngine;

public class circleWalkState : circleBaseState
{
    public circleWalkState(circleStateMachine currentContext, circleStateFactory circleStateFactory) : base(currentContext, circleStateFactory)
    {
    }
    public override void EnterState() { }
    public override void UpdateState() {
        CheckSwitchState();
    }
    public override void Clicked() { }
    public override void InitializeSubState() { }
    public override void CheckSwitchState() {
        if (Ctx.IsRunPressed)
        {
            SwitchState(Factory.Run());
        }
    }
    public override void ExitState() { }
}
