using DG.Tweening;
using UnityEngine;

public class PlayerState : MonoBehaviour, ISnapshotable
{
    private PlayerMove _playerMove;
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
        Enabled = _playerMove.enabled
    };

    public void RestoreState(UndoManager.ObjectState state, Sequence seq, float duration)
    {
        _playerMove.RestoreState(state, seq, duration);
    }

    private void Awake()
    {  
        _transform = transform;
        _playerMove = GetComponent<PlayerMove>();
    }
}
