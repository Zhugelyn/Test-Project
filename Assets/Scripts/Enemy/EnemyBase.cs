using System;
using HealthComponent;
using UnityEngine;

namespace Enemy
{
    public abstract class EnemyBase : MonoBehaviour, IDamageable
    {
        [SerializeField] 
        protected Health Health;
        
        public abstract void TakeDamage(float damage);
    }
}
