using UnityEngine;

public class HP : MonoBehaviour
{
    [SerializeField] int maxHP;
    int curHP;

    private void Awake()
    {
        curHP = maxHP;
    }

    public void OnTakeDamage(int damage)
    {
        curHP -= damage;
        if (curHP <= 0)
        {
            OnDeath();
        }
    }

    public void OnDeath(){}
}
