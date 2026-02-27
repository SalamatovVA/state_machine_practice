using UnityEngine;

public class movingState : baseState
{
    public override void EnterState(stateManager triangle) {
        triangle.colorChange(triangle.moveColor);
        Debug.Log("Moveing Triangle");
    }
    public override void UpdateState(stateManager triangle) { }
    public override void Clicked(stateManager triangle) {
        triangle.switchState(triangle.attacking);
    }
}
