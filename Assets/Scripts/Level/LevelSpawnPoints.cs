using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LevelSpawnPoints : MonoBehaviour
{
    [SerializeField]
    private SpawnPointDataModel[]      _spawnPoints;

    private Dictionary<int, Transform> _spawnPointsDictionary;

    public void Initialize()
    {
        _spawnPointsDictionary = _spawnPoints.ToDictionary(point => point.SpawnPointIndex, point => point.SpawnPointTransform);
    }

    public Transform GetSpawnPoint(int index)
    {
        return _spawnPointsDictionary[index];
    }
}
