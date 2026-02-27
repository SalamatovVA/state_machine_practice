using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.LowLevel;

public class stateManager : MonoBehaviour, IPointerClickHandler
{
    SpriteRenderer renderer;
    [field: SerializeField] public Color idleColor  { get; private set; }
    [field: SerializeField] public Color moveColor { get; private set; }
    [field: SerializeField] public Color attckColor { get; private set; }

    baseState currentState;
    baseState previousState;
    public idleState idle = new idleState();
    public movingState moving = new movingState();
    public attackingState attacking = new attackingState();
    private void Start()
    {
        renderer = GetComponent<SpriteRenderer>();
        currentState = idle;
        currentState.EnterState(this);
    }

    private void Update()
    {
        currentState.UpdateState(this);
    }

    public void OnPointerClick(PointerEventData eventData) {
        currentState.Clicked(this);
    }

    public void switchState(baseState newState)
    {
        previousState = currentState;
        currentState = newState;
        currentState.EnterState(this);
    }

    public void colorChange(Color newColor)
    {
        renderer.color = newColor;
    }
}
