using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Level : MonoBehaviour
{
    [SerializeField] private Transform _playerSpawn;
    [SerializeField] private List<PushableObject> _boxesInLevel;
    
    private List<ISnapshotable> _snapshotables = new List<ISnapshotable>();

    public Transform GetPlayerSpawn()
    {
        return _playerSpawn;
    }

    public List<PushableObject> GetBoxesInLevel()
    {
        return _boxesInLevel;
    }
    
    public List<ISnapshotable> GetSnapshotables()
    {
        return _snapshotables;
    }

    private void OnValidate()
    {
        _boxesInLevel = GetComponentsInChildren<PushableObject>().ToList();
    }

    private void Awake()
    {
        _snapshotables = GetComponentsInChildren<ISnapshotable>(true).ToList();
    }
}
