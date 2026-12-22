using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class UndoManager : MonoBehaviour
{
    #region structs
    public struct ObjectState : IEquatable<ObjectState>
    {
        public Vector3 Position;
        public Vector3 Scale;
        public bool Enabled;
        public bool Flipped;
        public bool ActiveSelf;
        public bool SpriteActiveSelf;
        public bool InverterActive;

        public bool Equals(ObjectState other)
        {
            return Position == other.Position &&
                   Scale == other.Scale &&
                   Enabled == other.Enabled &&
                   ActiveSelf == other.ActiveSelf &&
                   SpriteActiveSelf == other.SpriteActiveSelf &&
                   InverterActive == other.InverterActive;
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
        public override int GetHashCode() => HashCode.Combine(
            Position, Scale, Enabled, ActiveSelf, SpriteActiveSelf, InverterActive);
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

    public static UndoManager Instance { get; private set; }

    [SerializeField] private float _undoDuration;

    private Stack<List<SnapshotEntry>> _history = new Stack<List<SnapshotEntry>>();
    private List<ISnapshotable> _currentLevelSnapshotables = new List<ISnapshotable>();

    public void SaveSnapshot(GameObject player)
    {
        List<SnapshotEntry> currentTurn = ListPool<SnapshotEntry>.Get();

        if (player.TryGetComponent<PlayerState>(out var playerState))
        {
            currentTurn.Add(new SnapshotEntry(playerState, playerState.GetCurrentState()));
        }
        if (player.transform.GetChild(0).TryGetComponent<AnimationController>(out var animationController))
        {
            currentTurn.Add(new SnapshotEntry(animationController, animationController.GetCurrentState()));
        }
        foreach (var entity in _currentLevelSnapshotables)
        {
            currentTurn.Add(new SnapshotEntry(entity, entity.GetCurrentState()));
        }

        _history.Push(currentTurn);
    }

    public void Undo(Action onUndoComplete)
    {
        if (_history.Count == 0)
        {
            onUndoComplete?.Invoke();
            return;
        }

        List<SnapshotEntry> lastTurn = _history.Pop();

        Sequence undoSequence = DOTween.Sequence();

        foreach (var entry in lastTurn)
        {
            if (entry.Entity.GetCurrentState() == entry.State) continue;

            entry.Entity.RestoreState(entry.State, undoSequence, _undoDuration);
        }

        undoSequence.OnComplete(() =>
        {
            onUndoComplete?.Invoke();
            ListPool<SnapshotEntry>.Release(lastTurn);
        }); 
    }

    public void RefreshSnapshot(LevelManager.LevelInfo info)
    {
        foreach (var list in _history)
        {
            ListPool<SnapshotEntry>.Release(list);
        }
        _history.Clear();

        _currentLevelSnapshotables.Clear();
        _currentLevelSnapshotables = info.SnapshotableObjects;
    }

    private void Awake()
    {
        if (!Instance)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
