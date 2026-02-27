using UnityEngine;

public class circleIdleState : circleBaseState
{
    public circleIdleState(circleStateMachine currentContext, circleStateFactory circleStateFactory) : base(currentContext, circleStateFactory)
    {
        IsRootState = true;
    }

    public override void EnterState() { }
    public override void UpdateState() {
        CheckSwitchState();
    }
    public override void Clicked() { }
    public override void InitializeSubState() { }
    public override void CheckSwitchState(){}
    public override void ExitState() { }
}
