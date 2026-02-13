using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Character
{
    public class CharacterMover : IDisposable
    {
        private CharacterController _controller;
        private PlayerInput _playerInput;
        private Vector2 _moveInput;
        
        private bool _boostActive;
        private float _baseMoveSpeed = 5f;
        private float _boostSpeed  = 10f;

        public CharacterMover(CharacterController controller, PlayerInput playerInput)
        {
            _controller = controller;
            _playerInput = playerInput;

            Setup();
        }

        private void Setup()
        {
            _playerInput.Player.Enable();

            _playerInput.Player.Move.performed += OnMove;
            _playerInput.Player.Move.canceled += OnMove;
            
            _playerInput.Player.Boost.performed += OnBoostActive;
            _playerInput.Player.Boost.canceled += OnBoostActive;
        }

        public void Dispose()
        {
            _playerInput.Player.Disable();

            _playerInput.Player.Move.performed -= OnMove;
            _playerInput.Player.Move.canceled -= OnMove;
            
            _playerInput.Player.Boost.performed -= OnBoostActive;
            _playerInput.Player.Boost.canceled -= OnBoostActive;
        }

        private void OnMove(InputAction.CallbackContext context)
        {
            _moveInput = context.ReadValue<Vector2>();
        }

        private void OnBoostActive(InputAction.CallbackContext context)
        {
            _boostActive = context.performed;
        }

        public void Move(Transform transform)
        {
            Vector3 move = transform.right * _moveInput.x + transform.forward * _moveInput.y;
            float speed = _boostActive ? _boostSpeed : _baseMoveSpeed;
            _controller.Move(move * (speed * Time.deltaTime));
        }
    }
}
