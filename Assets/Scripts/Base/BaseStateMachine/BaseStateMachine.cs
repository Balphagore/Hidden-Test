using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public abstract class BaseStateMachine<TStateType, TStateResultType> : MonoBehaviour
    where TStateType : Enum
    where TStateResultType : Enum
{
    [SerializeField]
    protected TStateType                                                _initialState;
    [SerializeField] 
    protected List<StateDataModel<TStateType, TStateResultType>>        _statesConfig;

    protected Dictionary<(TStateType, TStateResultType), TStateType>    _transitions    = new();

    protected IState<TStateResultType>                                  _currentState;
    protected TStateType                                                _currentStateType;

    [Inject]
    protected DiContainer                                               _container;

    protected virtual void Start()
    {
        InitializeTransitions();
        ChangeState(_initialState);
    }

    protected virtual void Update()
    {
        _currentState?.Update();
    }

    protected virtual void OnDestroy()
    {
        _currentState?.Exit();
    }

    protected virtual void InitializeTransitions()
    {
        foreach (var stateData in _statesConfig)
        {
            var fromState = stateData.StateType;

            if (stateData.StateTransitions != null && stateData.StateTransitions.Length > 0)
            {
                foreach (var transition in stateData.StateTransitions)
                {
                    _transitions[(fromState, transition.Result)] = transition.ToState;
                }
            }
        }
    }

    public void ChangeState(TStateType newStateType)
    {
        _currentState?.Exit();

        _currentState = CreateState(newStateType);
        _currentStateType = newStateType;

        _currentState.Enter(OnStateCallback);
    }

    protected virtual void OnStateCallback(TStateResultType stateResult)
    {
        var key = (_currentStateType, stateResult);

        if (_transitions.TryGetValue(key, out var nextState))
        {
            ChangeState(nextState);
        }
    }

    protected abstract IState<TStateResultType> CreateState(TStateType stateType);
}
