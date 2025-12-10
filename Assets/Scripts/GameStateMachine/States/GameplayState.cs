using System;

public class GameplayState : IState<EGameStateResult>
{
    private readonly LevelItems         _levelItems;
    private readonly LevelTimer         _levelTimer;

    private Action<EGameStateResult>    _callback;

    public GameplayState(LevelItems levelItems, LevelTimer levelTimer)
    {
        _levelItems = levelItems;
        _levelTimer = levelTimer;
    }

    public void Enter(Action<EGameStateResult> callback)
    {
        _callback = callback;

        _levelItems.AllItemsFoundEvent += OnAllItemsFound;

        _levelTimer.TimerExpiredEvent += OnTimerExpired;
    }

    public void Exit()
    {
        _levelItems.AllItemsFoundEvent -= OnAllItemsFound;

        _levelTimer.TimerExpiredEvent -= OnTimerExpired;

        _callback = null;
    }

    public void Update()
    {
        _levelTimer.UpdateTimer();
    }

    private void OnAllItemsFound()
    {
        _callback?.Invoke(EGameStateResult.Successfull);
    }

    private void OnTimerExpired()
    {
        _callback?.Invoke(EGameStateResult.Failed);
    }
}
