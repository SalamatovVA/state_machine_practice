using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class stateManager : MonoBehaviour, IPointerClickHandler
{
    SpriteRenderer renderer;
    [field: SerializeField] public Color idleColor  { get; private set; }
    [field: SerializeField] public Color moveColor { get; private set; }
    [field: SerializeField] public Color attckColor { get; private set; }

    public baseState currentState;
    public move moveHandler;
    triangleStateFactory _states;


    private void Start()
    {
        _states = new triangleStateFactory(this);
        renderer = GetComponent<SpriteRenderer>();
        currentState = _states.Idle();

    }

    private void Update()
    {
        currentState.UpdateState();
    }

    public void OnClicked()
    {
        currentState.Perform();
    }

    public void OnPointerClick(PointerEventData eventData) {
        currentState.Clicked();
    }

    public void switchState(baseState newState)
    {
        currentState = newState;
        currentState.EnterState();
    }

    public void colorChange(Color newColor)
    {
        renderer.color = newColor;
    }


}
