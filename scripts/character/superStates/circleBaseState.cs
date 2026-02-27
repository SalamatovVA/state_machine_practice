
public abstract class circleBaseState {
    private bool _isRootState = false;
    private circleStateMachine _ctx;
    private circleStateFactory _factory;
    private circleBaseState _currentSubState;
    private circleBaseState _currentSuperState;

    protected bool IsRootState { set { _isRootState = value; } }
    protected circleStateMachine Ctx { get { return _ctx; } }
    protected circleStateFactory Factory { get { return _factory; } }
    public circleBaseState(circleStateMachine currentContext, circleStateFactory circleStateFactory) {
        _ctx = currentContext;
        _factory = circleStateFactory;
    }

    public abstract void EnterState();
    public abstract void UpdateState();
    public abstract void Clicked();
    public abstract void InitializeSubState();
    public abstract void CheckSwitchState();
    public abstract void ExitState();

    public void UpdateStates() {
        UpdateState();
        if(_currentSubState != null)
        {
            _currentSubState.UpdateStates();
        }
    }

    public void ExitStates()
    {
        ExitState();
        if( _currentSubState != null)
        {
            _currentSubState.ExitStates();
        }
    }
    protected void SwitchState(circleBaseState newState) {
        newState.EnterState();
        if (_isRootState)
        {
            _ctx.CurrentState = newState;
        } else if (_currentSuperState != null)
        {
            _currentSuperState.SetSubState(newState);
        }
    }

    protected void SetSubState(circleBaseState newSubState) {
        _currentSubState = newSubState;
        newSubState.SetSuperState(this);
    }
    protected void SetSuperState(circleBaseState newSuperState) {
        _currentSuperState = newSuperState;
    }

}
