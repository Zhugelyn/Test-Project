using UnityEngine;

namespace Gun
{
    public abstract class GunBase : MonoBehaviour, IGun
    {
        [field: SerializeField] 
        public float Damage { get; protected set; } = 10f;

        public abstract void Shoot();
    }
}
