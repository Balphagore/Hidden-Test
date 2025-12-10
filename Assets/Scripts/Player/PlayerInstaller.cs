using UnityEngine;
using Zenject;

[RequireComponent(typeof(PlayerInput))]
public class PlayerInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.BindInterfacesAndSelfTo<PlayerInput>()
            .FromComponentOn(gameObject)
            .AsSingle();
    }
}
