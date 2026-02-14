using UnityEngine;
using Zenject;

namespace Gun
{
    public class ProjectileGun : GunBase
    {
        private BulletSpawner _bulletSpawner;
        
        [field: SerializeField] public float Force { get; private set; } = 30f;
        [field: SerializeField] public Transform Muzzle { get; private set; }
        [field: SerializeField] public Bullet BulletPrefab { get; private set; }

        [Inject]
        public void Construct(BulletSpawner bulletSpawner)
        {
            _bulletSpawner = bulletSpawner;
        }

        public override void Shoot()
        {
            var bullet = _bulletSpawner.Create(this);

            if (bullet.TryGetComponent(out Rigidbody rigidbody))
                rigidbody.AddForce(transform.forward * Force, ForceMode.Impulse);
            else
                throw new System.Exception($"Bullet ({typeof(Bullet)}) doesn't have a rigidbody component");
                
        }
    }
}
