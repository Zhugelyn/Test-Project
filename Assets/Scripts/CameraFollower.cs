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
        var t = _player.transform;
        _camera.transform.position = t.position + t.rotation * _offset;
        _camera.transform.rotation = t.rotation;
    }
}
