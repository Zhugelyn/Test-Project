using System;
using Character;
using UnityEngine;
using Zenject;

public class CameraFollower : MonoBehaviour
{
    [SerializeField]
    private Vector3 _offset;
    
    private Camera _camera;
    private Player _player;

    [Inject]
    public void Construct(Player player, Camera camera)
    {
        _player = player;
        _camera = camera;
    }

    private void LateUpdate()
    {
        var cameraPosition = _player.GetPosition() + _offset;
        _camera.transform.position = cameraPosition;
    }
}
