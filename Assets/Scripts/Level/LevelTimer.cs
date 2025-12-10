using System;
using UnityEngine;
using Zenject;

public class LevelTimer : MonoBehaviour
{
    [Inject]
    private LevelConfiguration  _levelConfiguration;

    private float               _remainingTime;
    private bool                _isRunning;

    public event Action         TimerStartedEvent;
    public event Action<float>  TimerTickEvent;
    public event Action         TimerExpiredEvent;

    public void Activate()
    {
        if (_levelConfiguration.IsTimerActive)
        {
            StartTimer();
        }
    }

    public void StopTimer()
    {
        _isRunning = false;
    }

    public void UpdateTimer()
    {
        if (_isRunning)
        {
            _remainingTime -= Time.deltaTime;

            TimerTickEvent?.Invoke(_remainingTime);

            if (_remainingTime <= 0f)
            {
                _remainingTime = 0f;
                _isRunning = false;
                TimerExpiredEvent?.Invoke();
            }
        }
    }

    private void StartTimer()
    {
        _remainingTime = _levelConfiguration.LevelDuration;
        _isRunning = true;

        TimerStartedEvent?.Invoke();
        TimerTickEvent?.Invoke(_remainingTime);
    }
}
