using System.Collections.Generic;
using System.Linq;
using Unity.Cinemachine;
using UnityEngine;

public class Level : MonoBehaviour
{
    [SerializeField] private Transform _playerSpawn;
    [SerializeField] private List<PushableObject> _boxesInLevel;
    [SerializeField] private CinemachineCamera _levelCamera;
    
    private List<ISnapshotable> _snapshotables = new List<ISnapshotable>();

    public CinemachineCamera GetLevelCamera()
    {
        return _levelCamera;
    }
    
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
        _levelCamera = GetComponentInChildren<CinemachineCamera>();
    }

    private void Awake()
    {
        _snapshotables = GetComponentsInChildren<ISnapshotable>(true).ToList();
    }
}
