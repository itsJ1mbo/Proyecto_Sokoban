using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Level : MonoBehaviour
{
    [SerializeField] private Transform _playerSpawn;
    [SerializeField] private PushableObject[] _boxesInLevel;
    
    private List<ISnapshotable> _snapshotables = new List<ISnapshotable>();

    public Transform GetPlayerSpawn()
    {
        return _playerSpawn;
    }

    public PushableObject[] GetBoxesInLevel()
    {
        return _boxesInLevel;
    }
    
    public List<ISnapshotable> GetSnapshotables()
    {
        return _snapshotables;
    }

    private void OnValidate()
    {
        _boxesInLevel = GetComponentsInChildren<PushableObject>();
    }

    private void Awake()
    {
        _snapshotables = GetComponentsInChildren<ISnapshotable>(true).ToList();
    }
}
