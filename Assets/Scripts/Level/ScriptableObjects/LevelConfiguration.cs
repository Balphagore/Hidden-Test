using UnityEngine;

[CreateAssetMenu]
public class LevelConfiguration : ScriptableObject
{
    public GameObject       LevelPrefab;

    public ItemDataModel[]  Items;

    public int              SimultaneouslyActiveItems   = 3;
    public bool             IsTimerActive               = true;
    public float            LevelDuration               = 120f;
    public bool             IsUsingIcons;
}
