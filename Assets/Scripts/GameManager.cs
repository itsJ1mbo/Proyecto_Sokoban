using System;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Pool;

public class GameManager : MonoBehaviour
{
    #region structs
    public struct ObjectState : IEquatable<ObjectState>
    {
        public Vector3 Position;
        public Vector3 Scale;
        public bool Enabled;

        public bool Equals(ObjectState other)
        {
            return Position == other.Position && 
                   Scale == other.Scale && 
                   Enabled == other.Enabled;
        }

        public static bool operator ==(ObjectState left, ObjectState right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(ObjectState left, ObjectState right)
        {
            return !left.Equals(right);
        }

        public override bool Equals(object obj) => obj is ObjectState other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(Position, Scale, Enabled);
    }
    
    private struct SnapshotEntry
    {
        public ISnapshotable Entity;
        public ObjectState State;

        public SnapshotEntry(ISnapshotable entity, ObjectState state)
        {
            Entity = entity;
            State = state;
        }
    }
    #endregion
    
    public static GameManager Instance { get; private set; }
    public bool Undoing { get; private set; }

    [SerializeField] private GameObject _player;
    [SerializeField] private float _undoDuration;
    
    private Dictionary<GameObject, PushableObject> _pushableCache = new Dictionary<GameObject, PushableObject>();
    private Stack<List<SnapshotEntry>> _history = new Stack<List<SnapshotEntry>>();
    private List<ISnapshotable> _currentLevelSnapshotables = new List<ISnapshotable>();
    private CinemachineCamera _camera;
    private LevelManager _levelManager;
    private PlayerMove _playerMove;

    private int _pendingUndoObjs;

    public void NextLevel()
    {
        _player.GetComponent<PlayerMove>().enabled = false;
        _levelManager.NextLevel();
    }

    public void SetLevelById(int id)
    {
        _player.GetComponent<PlayerMove>().enabled = false;
        _levelManager.SetLevelById(id);
    }

    public void InitializeLevel(LevelManager.LevelInfo info)
    {
        ClearSnapshot();
        
        RefreshCache(info.PushableObjects);
        
        _currentLevelSnapshotables.Clear();
        _currentLevelSnapshotables = info.SnapshotableObjects;
        
        _camera = info.LevelCamera;
        
        _player.GetComponent<PlayerMove>().enabled = true;
    }

    public PushableObject GetPushableByObj(GameObject obj)
    {
        return _pushableCache.GetValueOrDefault(obj);
    }

    public CinemachineCamera GetCamera()
    {
        return _camera;
    }

    public void SaveSnapshot()
    {
        List<SnapshotEntry> currentTurn = ListPool<SnapshotEntry>.Get();
        
        foreach (var entity in _currentLevelSnapshotables)
        {
            currentTurn.Add(new SnapshotEntry(entity, entity.GetCurrentState()));
        }
        if (_playerMove)
        {
            currentTurn.Add(new SnapshotEntry(_playerMove, _playerMove.GetCurrentState()));
        }

        _history.Push(currentTurn);
    }

    public void Undo(InputAction.CallbackContext context)
    {
        if (_history.Count == 0 || !context.performed || Undoing) return;
        
        Undoing = true;
        
        List<SnapshotEntry> lastTurn = _history.Pop();
        
        foreach (var entry in lastTurn)
        {
            if (entry.Entity.GetCurrentState() == entry.State) continue;
            
            _pendingUndoObjs++;
            entry.Entity.RestoreState(entry.State, _undoDuration);
        }

        ListPool<SnapshotEntry>.Release(lastTurn);
    }

    public void ReportUndoFinished()
    {
        _pendingUndoObjs--;

        if (_pendingUndoObjs > 0) return;
        
        Undoing = false;
        _pendingUndoObjs = 0;
    }

    private void ClearSnapshot()
    {
        foreach (var list in _history)
        {
            ListPool<SnapshotEntry>.Release(list);
        }

        _history.Clear();
    }
    
    private void RefreshCache(List<PushableObject> boxesInLevel)
    {
        _pushableCache.Clear();
        
        foreach (var box in boxesInLevel)
        {
            _pushableCache.Add(box.gameObject, box);
        }
    }
    
    private void Awake()
    {
        if (!Instance)
        {
            Instance = this;
            _playerMove = _player.GetComponent<PlayerMove>();
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        _levelManager = LevelManager.Instance;
        _levelManager.NextLevel();
    }
}