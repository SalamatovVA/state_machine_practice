using UnityEngine;

public class idleState : baseState
{
    public override void EnterState(stateManager triangle) {
        triangle.colorChange(triangle.idleColor);
        Debug.Log("Idle Triangle");
    }
    public override void UpdateState(stateManager triangle) { }

    public override void Clicked(stateManager triangle) {
        triangle.switchState(triangle.moving);
    }
}
