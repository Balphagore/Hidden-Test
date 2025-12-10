using System;

[Serializable]
public struct StateDataModel<TStateType, TStateResultType> 
    where TStateType : Enum
    where TStateResultType : Enum
{
    public TStateType                                               StateType;

    public StateTransitionDataModel<TStateType, TStateResultType>[] StateTransitions;
}
