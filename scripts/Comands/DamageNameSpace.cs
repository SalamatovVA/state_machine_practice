using UnityEngine;

namespace GameControl.Damage
{ 
    public enum DamageType{
        Phis,
        Fire
    }

    public class Hit
    {
        public int _damage;
        public MonoBehaviour attacker;
        public DamageType type;
        public Hit()
        {
            _damage = 1;
            attacker = null;
            type = DamageType.Phis;
        }
    }

    public interface IDamagable
    {
        void OnHit(Hit _hit);
    }

    public interface IAttacker
    {

    }
}
