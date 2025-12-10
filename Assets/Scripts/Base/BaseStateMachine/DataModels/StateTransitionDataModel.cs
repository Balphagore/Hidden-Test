using System;

[Serializable]
public struct StateTransitionDataModel<TStateType, TStateResultType> 
    where TStateType : Enum
    where TStateResultType : Enum
{
    public TStateResultType Result;
    public TStateType       ToState;
}
