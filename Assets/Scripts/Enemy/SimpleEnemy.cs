using System;
using UnityEngine;

namespace Enemy
{
    public class SimpleEnemy : EnemyBase
    {
        private void OnEnable()
        {
            Health.OnFatalDamage += Die;
        }

        private void OnDisable()
        {
            Health.OnFatalDamage -= Die;
        }

        public override void TakeDamage(float damage)
        {
            Health.TakeDamage(damage);
        }

        private void Die()
        {
            gameObject.SetActive(false);
        }
    }
}