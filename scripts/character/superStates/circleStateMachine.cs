using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class circleStateMachine : MonoBehaviour
{
    PlayerInput input;

    circleBaseState _currentState;
    public circleBaseState CurrentState { get { return _currentState; } set { _currentState = value; } }

    bool _isRunPressed = false;
    public bool IsRunPressed { get { return _isRunPressed; } }
    [SerializeField] int _baseSpeed;
    [SerializeField] int _bonusSpeed;

    circleStateFactory _states;
    private void Awake()
    {
        input = GetComponent<PlayerInput>();

        _states = new circleStateFactory(this);
        _currentState = _states.Idle();
        _currentState.EnterState();
    }
    private void Update()
    {
        _currentState.UpdateStates();
    }
}
