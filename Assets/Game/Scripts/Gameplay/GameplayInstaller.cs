using Game.Scripts.Gameplay;
using Game.Scripts.Gameplay.Views;
using UnityEngine;
using Zenject;

public class GameplayInstaller : MonoInstaller<GameplayInstaller>
{
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private CharacterView _characterPrefab;

    public override void InstallBindings()
    {
        BindCharacterView();
        BindCharacterMover();
        BindCharacterCarryLog(); // Добавляем регистрацию переноса бревен
        BindCharacterAxeUse();
        BindCharacterHandSway();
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

    private void BindCharacterMover()
    {
        Container
            .BindInterfacesAndSelfTo<CharacterMover>()
            .AsSingle()
            .NonLazy();
    }

    private void BindCharacterCarryLog()
    {
        Container
            .BindInterfacesAndSelfTo<CharacterCarryLog>()
            .AsSingle()
            .NonLazy();
    }

    private void BindCharacterAxeUse()
    {
        Container
            .BindInterfacesAndSelfTo<CharacterAxeUse>()
            .AsSingle()
            .NonLazy();
    }
    

    private void BindCharacterHandSway()
    {
        Container
            .BindInterfacesAndSelfTo<CharacterHandSway>()
            .AsSingle()
            .NonLazy();
    }

    
}