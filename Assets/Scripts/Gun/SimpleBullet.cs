using System;
using System.Collections.Generic;
using Enemy;
using UnityEngine;

namespace Gun
{
    public class SimpleBullet : Bullet
    {
        private Rigidbody _rigidbody;
        
        public override event Action<Bullet> OnCollision;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
        }

        private void OnCollisionEnter(Collision other)
        {
            List<IDamageable> enemies = OnHit(other);
            OnCollision?.Invoke(this);

            foreach (var enemy in enemies)
            {
                enemy.TakeDamage(Damage);
            }
        }

        public override void Initialize(Vector3 spawnPoint, float damage, float force)
        {
            Damage = damage;
            Force = force;
            transform.position = spawnPoint;
            transform.rotation = Quaternion.identity;
            _rigidbody.linearVelocity = Vector3.zero;
            _rigidbody.angularVelocity = Vector3.zero;
        }

        public override List<IDamageable> OnHit(Collision other)
        {
            List<IDamageable> enemies = new List<IDamageable>();
            
            if (other.gameObject.TryGetComponent(out IDamageable damageable))
                enemies.Add(damageable);
            
            return enemies;
        }
    }
}
