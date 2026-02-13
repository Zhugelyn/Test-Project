using System;
using System.Collections.Generic;
using Enemy;
using UnityEngine;
using Zenject;

namespace Gun
{
    [RequireComponent(typeof(Rigidbody))]
    public abstract class Bullet : MonoBehaviour
    {
        protected float Damage;
        protected float Force;

        public abstract event Action<Bullet> OnCollision;
        
        public abstract void Initialize(Vector3 spawnPoint, float damage, float force);
        public abstract List<IDamageable> OnHit(Collision collision);
    }
}
