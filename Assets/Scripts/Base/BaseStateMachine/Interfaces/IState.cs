using System;

public interface IState<TStateResult> where TStateResult : Enum
{
    void Enter(Action<TStateResult> callback);
    void Update();
    void Exit();
}
