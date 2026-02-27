using UnityEngine;

public class attackingState : baseState
{
    public override void EnterState(stateManager triangle) {
        triangle.colorChange(triangle.attckColor);
        Debug.Log("Idle Triangle");
    }
    public override void UpdateState(stateManager triangle) { }
    public override void Clicked(stateManager triangle) {
        triangle.switchState(triangle.idle);
    }
}
