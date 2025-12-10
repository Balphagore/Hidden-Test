using System;
using UnityEngine;

[Serializable]
public struct ItemDataModel
{
    public string   Name;
    public Sprite   Sprite;
    public Sprite   Icon;
    public int      SpawnPointIndex;
    public bool     IsActive;
}
