using System;

public class InitializationState : IState<EGameStateResult>
{
    private readonly LevelSpawnPoints   _levelSpawnPoints;
    private readonly PlayerInput        _playerInput;

    public InitializationState(LevelSpawnPoints levelSpawnPoints, PlayerInput playerInput)
    {
        _levelSpawnPoints = levelSpawnPoints;
        _playerInput = playerInput;
    }

    public void Enter(Action<EGameStateResult> callback)
    {
        _levelSpawnPoints.Initialize();
        _playerInput.Initialize();

        callback?.Invoke(EGameStateResult.Successfull);
    }

    public void Exit()
    {

    }

    public void Update()
    {

    }
}
