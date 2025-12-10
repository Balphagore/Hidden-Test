using System;
using Zenject;

public class LoseState : IState<EGameStateResult>
{
    private readonly UIPanel _losePanel;

    public LoseState([Inject(Id = "LosePanel")] UIPanel winPanel)
    {
        _losePanel = winPanel;
    }

    public void Enter(Action<EGameStateResult> callback)
    {
        _losePanel.Show();
    }

    public void Exit()
    {

    }

    public void Update()
    {

    }
}
