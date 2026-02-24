using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Pool;

public class GameManager : MonoBehaviour
{
    public struct ObjectState
    {
        public Vector3 Position;
        public Vector3 Scale;
        public bool Enabled;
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
    
    public static GameManager Instance { get; private set; }

    [SerializeField] private GameObject _player;
    
    private Stack<List<SnapshotEntry>> _history = new Stack<List<SnapshotEntry>>();
    private LevelManager _levelManager;
    private PlayerMove _playerMove;

    public void SaveSnapshot()
    {
        List<SnapshotEntry> currentTurn = ListPool<SnapshotEntry>.Get();
        
        List<ISnapshotable> entities = _levelManager.GetSnapshotables();
        foreach (var entity in entities)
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
        if (_history.Count == 0 || !context.performed) return;
        
        List<SnapshotEntry> lastTurn = _history.Pop();
        foreach (var entry in lastTurn)
        {
            entry.Entity.RestoreState(entry.State);
        }

        ListPool<SnapshotEntry>.Release(lastTurn);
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
    }
}