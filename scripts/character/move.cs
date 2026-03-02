using DG.Tweening;
using UnityEngine;


public class move : MonoBehaviour
{
    Tween MoveAnimation;
    [SerializeField] int _moveSpeed;


    void OnMove(Vector2 _newPosition)
    {
        MoveAnimation = transform.DOMove(_newPosition, _moveSpeed).From(transform.position);
        Debug.Log("I move");
    }

    public void TryMove()
    {
        Debug.Log("I try to move");
        RaycastHit2D hit = Physics2D.Raycast(Vector2.zero, Vector2.zero);
        if (hit.collider != null)
        {
            OnMove(Vector2.zero);
        }
    }
}
