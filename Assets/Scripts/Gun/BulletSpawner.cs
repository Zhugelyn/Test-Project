namespace Gun
{
    public class BulletSpawner : UniversalObjectPool<Bullet>
    {
        public Bullet Create(ProjectileGun gun)
        {
            if (Prefab == null)
                Prefab = gun.BulletPrefab;
            
            var bullet = Pool.Get();
            bullet.Initialize(gun.Muzzle.position, gun.Damage, gun.Force);
            bullet.OnCollision  += ReturnToPool;
            
            return bullet;
        }

        private void ReturnToPool(Bullet bullet)
        {
            bullet.OnCollision -= ReturnToPool;
            Pool.Release(bullet);
        }
    }
}