using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class move : MonoBehaviour
{
    public InputActionReference moveControl;

    private void OnEnable()
    {
        moveControl.action.performed += OnMove;
    }



    private void OnMove(InputAction.CallbackContext context)
    {
        Debug.Log("move");
        
    }

    private void OnDisable()
    {
        moveControl.action.performed -= OnMove;
    }
}
