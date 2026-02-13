using System;
using Gun;
using UnityEngine;
using Zenject;

namespace Character 
{
    public class Player : MonoBehaviour, IGunHolder
    {
        private IGun _gun;
        private CharacterMover _mover;
        private Shooter _shooter;
        
        public IGun CurrentWeapon { get; private set; }

        [Inject]
        public void Construct(IGun gun, CharacterMover mover, Shooter shooter)
        {
            _gun = gun;
            _mover = mover;
            _shooter = shooter;

            CurrentWeapon = _gun;
        }
        
        private void Update()
        {
            _mover.Move(transform);
        }

        private void OnDestroy()
        {
            _mover.Dispose();
            _shooter.Dispose();
        }
        
        public Vector3 GetPosition() => 
            transform.position; 
    }
}