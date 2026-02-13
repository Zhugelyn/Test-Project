using System;
using UnityEngine;

namespace HealthComponent 
{
    public class HealthPresenter : MonoBehaviour
    {
        [SerializeField] private Health _health;
        [SerializeField] private HealthView _healthView;
        
        private void OnEnable()
        {
            _health.OnHealthChange += UpdateHealthDisplay;
        }

        private void OnDisable()
        {
            _health.OnHealthChange -= UpdateHealthDisplay;
        }

        private void UpdateHealthDisplay(float count)
        {
            _healthView.FillAmount(count);
        }
    }
}
