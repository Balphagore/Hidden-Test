using Zenject;

public class GameStateMachineInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.Bind<InitializationState>().AsTransient();
        Container.Bind<ActivationState>().AsTransient();
        Container.Bind<GameplayState>().AsTransient();
        Container.Bind<WinState>().AsTransient();
        Container.Bind<LoseState>().AsTransient();

        Container.BindInterfacesAndSelfTo<GameStateMachine>()
            .FromComponentOn(gameObject)
            .AsSingle();
    }
}
