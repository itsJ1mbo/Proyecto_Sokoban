using UnityEngine;

public class Killer : MonoBehaviour, ISnapshotable
{
    [SerializeField] private LayerMask _killables;

    private GameObject _objectKilled;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (GameManager.Instance.Undoing || ((_killables.value & (1 << collision.gameObject.layer)) == 0)) return;
        
        _objectKilled = collision.gameObject;
        _objectKilled.SetActive(false);
    }
    
    public GameManager.ObjectState GetCurrentState() => new GameManager.ObjectState 
    {
        Enabled = !_objectKilled || _objectKilled.activeInHierarchy
    };

    public void RestoreState(GameManager.ObjectState state, float duration)
    {
        if (_objectKilled)
        {
            _objectKilled.SetActive(state.Enabled);
        }
        
        GameManager.Instance.ReportUndoFinished();
    }
}
