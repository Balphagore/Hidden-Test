public class GameStateMachine : BaseStateMachine<EGameState, EGameStateResult>
{
    protected override IState<EGameStateResult> CreateState(EGameState stateType)
    {
        return stateType switch
        {
            EGameState.Initialization => _container.Resolve<InitializationState>(),
            EGameState.Activation => _container.Resolve<ActivationState>(),
            EGameState.Gameplay => _container.Resolve<GameplayState>(),
            EGameState.Win => _container.Resolve<WinState>(),
            EGameState.Lose => _container.Resolve<LoseState>(),
            _ => throw new System.NotImplementedException($"State {stateType} not implemented")
        };
    }
}
