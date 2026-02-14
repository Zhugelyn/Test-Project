using Gun;
using UnityEngine;
using Zenject;

namespace Character 
{
    public class Player : MonoBehaviour, IGunHolder
    {
        private IGun[] _gun;
        private CharacterMover _mover;
        private Shooter _shooter;
        private int _currentGunIndex;

        public IGun CurrentWeapon { get; private set; }

        [Inject]
        public void Construct(IGun[] gun, CharacterMover mover, Shooter shooter)
        {
            _gun = gun;
            _mover = mover;
            _shooter = shooter;

            SetupGun();
        }

        private void Update()
        {
            _mover.Look(transform);
            _mover.Move(transform);
        }
        
        private void OnDestroy()
        {
            _mover.Dispose();
            _shooter.Dispose();
        }

        public  void SwapGun()
        {
            if (_gun == null || _gun.Length < 2)
                return;
            
            _currentGunIndex++;
            
            if (_currentGunIndex == _gun.Length)
                _currentGunIndex = 0;
            
            UpdateGunVisibility(CurrentWeapon, false);
            CurrentWeapon = _gun[_currentGunIndex];
            UpdateGunVisibility(CurrentWeapon, true);
        }
        
        public Transform GetTransform() => 
            transform;

        private void SetupGun()
        {
            CurrentWeapon = _gun[0];
            _currentGunIndex = 0;
            UpdateGunVisibility(CurrentWeapon, true);

            for (int i = 1; i < _gun.Length; i++)
                UpdateGunVisibility(_gun[i], false);
        }

        private void UpdateGunVisibility(IGun gun, bool visible)
        {
            if (gun is MonoBehaviour mb)
                mb.gameObject.SetActive(visible);
        }
    }
}