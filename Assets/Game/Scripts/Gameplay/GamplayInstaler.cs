using UnityEngine;
using Zenject;

namespace Game.Scripts.Gameplay
{
    public class GamplayInstaler : MonoInstaller
    {
        [SerializeField] private Transform _spawnPoint;
        [SerializeField] private CharacterView _characterPrefab;
        
        
        public override void InstallBindings()
        {
            BindCharacterView();

            BindCharacterMover();
        }

        private void BindCharacterMover()
        {
            Container
                .BindInterfacesAndSelfTo<CharacterMover>()
                .AsSingle()
                .NonLazy();
        }

        private void BindCharacterView()
        {
            Container
                .Bind<CharacterView>()
                .FromComponentInNewPrefab(_characterPrefab)
                .UnderTransform(_spawnPoint)
                .AsSingle()
                .NonLazy();
        }
    }
}