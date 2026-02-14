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
            _playerInput.Player.Swap.performed += OnSwap;
            _playerInput.Player.Shoot.performed += OnShootPerformed;
            _playerInput.Player.Shoot.canceled += OnShootCanceled;
        }

        public void Dispose()
        {
            _playerInput.Player.Swap.performed -= OnSwap;
            _playerInput.Player.Shoot.performed -= OnShootPerformed;
            _playerInput.Player.Shoot.canceled -= OnShootCanceled;
            _playerInput.Player.Disable();
        }
        private void OnShootPerformed(InputAction.CallbackContext _)
        {
            var gun = _gunHolder.CurrentWeapon;
            gun.FireStrategy.OnShootPerformed(gun);
        }
        private void OnShootCanceled(InputAction.CallbackContext _) =>
            _gunHolder.CurrentWeapon?.FireStrategy.OnShootCanceled(_gunHolder.CurrentWeapon);

        private void OnSwap(InputAction.CallbackContext _) =>
            _gunHolder.SwapGun();
    }
}
