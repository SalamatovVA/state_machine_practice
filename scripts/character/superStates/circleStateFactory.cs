
public class circleStateFactory
{
    circleStateMachine _context;

    public circleStateFactory(circleStateMachine currentCOntext)
    {
        _context = currentCOntext;
    }

    public circleBaseState Idle() {
        return new circleIdleState(_context, this);
    }
    public circleBaseState Move() {
    return new circleMoveState(_context, this);
    }
    public circleBaseState Run() {
    return new circleRunState(_context, this);
    }
    public circleBaseState Walk() {
    return new circleWalkState(_context, this);
    }
}
