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
        private Vector2 _lookInput;

        private bool _boostActive;
        private float _baseMoveSpeed = 5f;
        private float _boostSpeed = 10f;
        private float _lookSensitivity = 0.15f;
        private float _pitch;
        private float _yaw;

        public CharacterMover(CharacterController controller, PlayerInput playerInput)
        {
            _controller = controller;
            _playerInput = playerInput;

            var euler = controller.transform.eulerAngles;
            _pitch = euler.x;
            _yaw = euler.y;

            Setup();
        }

        private void Setup()
        {
            _playerInput.Player.Enable();

            _playerInput.Player.Move.performed += OnMove;
            _playerInput.Player.Move.canceled += OnMove;

            _playerInput.Player.Boost.performed += OnBoostActive;
            _playerInput.Player.Boost.canceled += OnBoostActive;

            _playerInput.Player.Look.performed += OnLook;
            _playerInput.Player.Look.canceled += OnLook;
        }

        public void Dispose()
        {
            _playerInput.Player.Disable();

            _playerInput.Player.Move.performed -= OnMove;
            _playerInput.Player.Move.canceled -= OnMove;

            _playerInput.Player.Boost.performed -= OnBoostActive;
            _playerInput.Player.Boost.canceled -= OnBoostActive;

            _playerInput.Player.Look.performed -= OnLook;
            _playerInput.Player.Look.canceled -= OnLook;
        }

        private void OnMove(InputAction.CallbackContext context)
        {
            _moveInput = context.ReadValue<Vector2>();
        }

        private void OnBoostActive(InputAction.CallbackContext context)
        {
            _boostActive = context.performed;
        }

        private void OnLook(InputAction.CallbackContext context)
        {
            _lookInput = context.ReadValue<Vector2>();
        }

        public void Look(Transform transform)
        {
            if (_lookInput.sqrMagnitude < 0.01f)
                return;

            _yaw += _lookInput.x * _lookSensitivity;
            _pitch -= _lookInput.y * _lookSensitivity;
            _pitch = Mathf.Clamp(_pitch, -89f, 89f);

            transform.rotation = Quaternion.Euler(_pitch, _yaw, 0);
        }

        public void Move(Transform lookTransform)
        {
            var forward = lookTransform.forward;
            forward.y = 0;
            forward.Normalize();
            var right = lookTransform.right;
            right.y = 0;
            right.Normalize();

            Vector3 move = right * _moveInput.x + forward * _moveInput.y;
            float speed = _boostActive ? _boostSpeed : _baseMoveSpeed;
            _controller.Move(move * (speed * Time.deltaTime));
        }
    }
}
