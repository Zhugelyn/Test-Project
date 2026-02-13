using System;
using UnityEngine;

namespace HealthComponent
{
    public class Health : MonoBehaviour, IDamageable
    {
        private const float MinValue = 0;
        private const float MaxValue = 1000;

        [SerializeField] private float _count = 100f;

        public event Action<float> OnHealthChange;
        public event Action OnFatalDamage;

        public float Count
        {
            get => _count;
            private set => _count = Mathf.Clamp(value, MinValue, MaxValue);
        }

        public void TakeDamage(float damage)
        {
            Count -= damage;

            if (Count == 0)
                OnFatalDamage?.Invoke();
            
            OnHealthChange?.Invoke(Count);
        }
    }
}