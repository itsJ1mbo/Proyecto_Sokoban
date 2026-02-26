using DG.Tweening;
using UnityEngine;

public class PushableObject : MonoBehaviour, ISnapshotable
{
    [SerializeField] private LayerMask _wallMask;
    [SerializeField] private LayerMask _boxMask;
    
    private Transform _tr;
    private GameManager _gameManager;
    
    private Vector3 _targetPos;
    private float _duration;
    private bool _moving;
    
    public bool Push(Vector3 dir, float squares, Vector3 callerTarget, float moveDuration)
    {
        if (_moving) return false;
        
        Vector3 target = callerTarget + (dir.normalized * squares);
        
        if (Physics2D.Raycast(_tr.position, dir, squares * 0.5f, _wallMask)) 
            return false;
        
        RaycastHit2D hit = Physics2D.Raycast(_tr.position, dir, squares * 0.5f, _boxMask);
        if (hit.collider)
        {
            if(!_gameManager.GetPushableByObj(hit.collider.gameObject).Push(dir, squares, target, moveDuration))
                return false;
        }
        
        _moving = true;
        _targetPos = target;
        _duration = moveDuration;
        
        Move();
        
        return true;
    }

    private void Move()
    {
        _tr.DOMove(_targetPos, _duration)
            .SetEase(Ease.OutQuart)
            .OnComplete(() =>
            {
                _moving = false;
            });
    }
    
    public GameManager.ObjectState GetCurrentState() => new GameManager.ObjectState 
    {
        Position = transform.position,
        Enabled = enabled
    };

    public void RestoreState(GameManager.ObjectState state, float duration)
    {
        _tr.DOKill();
        _moving = true;

        _tr.DOMove(state.Position, duration)
            .SetEase(Ease.OutSine)
            .OnComplete(() =>
            {
                _moving = false;
                GameManager.Instance.ReportUndoFinished();
            });

        enabled = state.Enabled;
    }

    private void Awake()
    {
        _tr = transform;
    }

    private void Start()
    {
        _gameManager = GameManager.Instance;
    }
}
