using UnityEngine;
using Zenject;

[RequireComponent(typeof(LevelSpawnPoints))]
[RequireComponent(typeof(LevelItems))]
[RequireComponent(typeof(LevelTimer))]
public class LevelInstaller : MonoInstaller
{
    [SerializeField]
    private LevelConfiguration _levelConfiguration;

    public override void InstallBindings()
    {
        Container.Bind<LevelConfiguration>()
            .FromInstance(_levelConfiguration)
            .AsSingle();

        Container.BindInterfacesAndSelfTo<LevelSpawnPoints>()
            .FromComponentOn(gameObject)
            .AsSingle();

        Container.BindInterfacesAndSelfTo<LevelItems>()
            .FromComponentOn(gameObject)
            .AsSingle();

        Container.BindInterfacesAndSelfTo<LevelTimer>()
            .FromComponentOn(gameObject)
            .AsSingle();
    }
}
