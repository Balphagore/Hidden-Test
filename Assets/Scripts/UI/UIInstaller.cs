using UnityEngine;
using Zenject;

public class UIInstaller : MonoInstaller
{
    [SerializeField]
    private UITimer _timer;
    [SerializeField]
    private UIPanel _winPanel;
    [SerializeField]
    private UIPanel _losePanel;

    public override void InstallBindings()
    {
        Container.BindInterfacesAndSelfTo<UITimer>()
            .FromInstance(_timer)
            .AsSingle();

        Container.Bind<UIPanel>()
            .WithId("WinPanel")
            .FromInstance(_winPanel)
            .AsCached();

        Container.Bind<UIPanel>()
            .WithId("LosePanel")
            .FromInstance(_losePanel)
            .AsCached();
    }
}
