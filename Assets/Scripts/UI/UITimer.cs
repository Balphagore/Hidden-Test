using System;
using TMPro;
using UnityEngine;
using Zenject;

public class UITimer : BaseUIView
{
    [SerializeField]
    private TextMeshProUGUI _timerText;
    
    private LevelTimer      _levelTimer;

    [Inject]
    public void Construct(LevelTimer levelTimer)
    {
        _levelTimer = levelTimer;
    }

    private void OnEnable()
    {
        _levelTimer.TimerStartedEvent += OnTimerStartedEvent;
        _levelTimer.TimerTickEvent += OnTimerTickEvent;
    }

    private void OnDisable()
    {
        _levelTimer.TimerStartedEvent -= OnTimerStartedEvent;
        _levelTimer.TimerTickEvent -= OnTimerTickEvent;
    }

    private void OnTimerStartedEvent()
    {
        _timerText.gameObject.SetActive(true);
    }

    private void OnTimerTickEvent(float value)
    {
        TimeSpan timeSpan = TimeSpan.FromSeconds(value);
        _timerText.text = timeSpan.ToString(@"mm\:ss");
    }
}
