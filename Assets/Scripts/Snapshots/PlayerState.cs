using System;
using DG.Tweening;
using UnityEngine;

public class PlayerState : MonoBehaviour, ISnapshotable
{
    private PlayerMove _playerMove;
    private SpriteRenderer _spriteRenderer;
    private Transform _transform;

    public void Kill()
    {
        GameManager.Instance.OnStateChange(GameManager.GameState.Dead);
    }

    public void Revive()
    {
        GameManager.Instance.OnStateChange(GameManager.GameState.Alive);
    }

    public UndoManager.ObjectState GetCurrentState() => new UndoManager.ObjectState
    {
        Position = _transform.position,
        Enabled = _playerMove.enabled,
        Flipped = _spriteRenderer.flipX
    };

    public void RestoreState(UndoManager.ObjectState state, Sequence seq, float duration)
    {
        _spriteRenderer.flipX = state.Flipped;
        _playerMove.RestoreState(state, seq, duration);
    }

    private void Awake()
    {  
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _transform = transform;
        _playerMove = GetComponent<PlayerMove>();
    }
}
