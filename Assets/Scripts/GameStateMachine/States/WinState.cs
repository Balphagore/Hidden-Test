using System;
using Zenject;

public class WinState : IState<EGameStateResult>
{
    private readonly UIPanel _winPanel;

    public WinState([Inject(Id = "WinPanel")] UIPanel winPanel)
    {
        _winPanel = winPanel;
    }

    public void Enter(Action<EGameStateResult> callback)
    {
        _winPanel.Show();
    }

    public void Exit()
    {

    }

    public void Update()
    {

    }
}
