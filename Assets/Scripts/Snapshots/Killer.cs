using DG.Tweening;
using UnityEngine;

public class Killer : MonoBehaviour, ISnapshotable
{
    [SerializeField] private LayerMask _killables;

    private PlayerState _objectKilled;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (GameManager.Instance.Undoing || ((_killables.value & (1 << collision.gameObject.layer)) == 0)) return;
        
        _objectKilled = collision.GetComponent<PlayerState>();
        _objectKilled.Kill();
    }
    
    public UndoManager.ObjectState GetCurrentState() => new UndoManager.ObjectState 
    {
        Enabled = !_objectKilled
    };

    public void RestoreState(UndoManager.ObjectState state, Sequence seq, float duration)
    {
        if (_objectKilled)
        {
            _objectKilled.Revive();
            _objectKilled = null;
        }
    }
}
