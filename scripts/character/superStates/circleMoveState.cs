using UnityEngine;

public class circleMoveState : circleBaseState
{
    public circleMoveState(circleStateMachine currentContext, circleStateFactory circleStateFactory) : base(currentContext, circleStateFactory)
    {
        IsRootState = true;
        InitializeSubState();
    }
    public override void EnterState() { }
    public override void UpdateState() {
        CheckSwitchState();
    }
    public override void Clicked() { }
    public override void InitializeSubState() {
        if (!Ctx.IsRunPressed)
        {
            SetSubState(Factory.Walk());
        }
        else
        {
            SetSubState(Factory.Run());
        }
    }
    public override void CheckSwitchState() { }
    public override void ExitState() { }
}
