using System;
using UnityEngine.InputSystem;

namespace Character
{
    public class Shooter : IDisposable
    {
        private readonly PlayerInput _playerInput;
        private readonly IGunHolder _gunHolder;

        public Shooter(IGunHolder gunHolder, PlayerInput playerInput)
        {
            _gunHolder = gunHolder;
            _playerInput = playerInput;
            Setup();
        }
        
        private void Setup()
        {
            _playerInput.Player.Enable();
            _playerInput.Player.Shoot.performed += OnShoot;
        }

        public void Dispose()
        {
            _playerInput.Player.Shoot.performed -= OnShoot;
            _playerInput.Player.Disable();
        }
        
        private void OnShoot(InputAction.CallbackContext context)
        {
            _gunHolder.CurrentWeapon.Shoot();
        }
    }
}
