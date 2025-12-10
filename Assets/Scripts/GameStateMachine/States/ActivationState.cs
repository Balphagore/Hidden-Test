using System;

public class ActivationState : IState<EGameStateResult>
{
    private readonly LevelItems     _levelItems;
    private readonly LevelTimer     _levelTimer;
    private readonly PlayerInput    _playerInput;

    public ActivationState(LevelItems levelItems, LevelTimer levelTimer, PlayerInput playerInput)
    {
        _levelItems = levelItems;
        _levelTimer = levelTimer;
        _playerInput = playerInput;
    }

    public void Enter(Action<EGameStateResult> callback)
    {
        _levelItems.Activate();
        _levelTimer.Activate();
        _playerInput.Activate();

        callback?.Invoke(EGameStateResult.Successfull);
    }

    public void Exit()
    {

    }

    public void Update()
    {

    }
}
