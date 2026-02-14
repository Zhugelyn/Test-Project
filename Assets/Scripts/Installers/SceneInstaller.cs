using Gun;
using UnityEngine;
using Zenject;
using Character;

namespace Installers
{
    public class SceneInstaller : MonoInstaller
    {
        [SerializeField]
        private SimpleBullet _bulletPrefab;

        [SerializeField]
        private Player _player;
        
        [SerializeField]
        private Camera _camera;
        
        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<Player>()
                .FromComponentOn(_player.gameObject)
                .AsSingle();

            this.Container
                .Bind<CharacterController>()
                .FromComponentOn(_player.gameObject)
                .AsSingle();
            
            this.Container
                .Bind<PlayerInput>()
                .FromInstance(new PlayerInput())
                .AsSingle();

            this.Container
                .Bind<CharacterMover>()
                .AsSingle();

            this.Container
                .Bind<Shooter>()
                .AsSingle();
            
            this.Container
                .Bind<BulletSpawner>()
                .FromComponentInHierarchy()
                .AsSingle();
            
            Container.Bind<IGun>()
                .To<MachineGun>()
                .FromComponentInHierarchy()
                .AsSingle();
            
            Container.Bind<IGun>()
                .To<Pistol>()
                .FromComponentInHierarchy()
                .AsSingle();

            Container.Bind<Camera>().FromInstance(_camera).AsSingle();

            Container.BindInterfacesTo<GameBootstrap>().AsSingle();
        }
    }

    internal class GameBootstrap : IInitializable
    {
        public GameBootstrap(Player _) { }

        void IInitializable.Initialize() { }
    }
}