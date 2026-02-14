using System;
using Gun.FireStrategy;
using UnityEngine;

namespace Gun
{
    public class MachineGun : ProjectileGun
    {
        [SerializeField] 
        private float _fireRate = 5f;

        private void Awake()
        {
            Damage = 5f;
            FireStrategy = new AutoFireStrategy(this, _fireRate);
        }
    }
}