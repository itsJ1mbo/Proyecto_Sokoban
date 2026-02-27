using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour, ISnapshotable
{
    [SerializeField] private InputActionReference _moveAction;
    [SerializeField] private LayerMask _wallMask;
    [SerializeField] private LayerMask _boxMask;
     
    [Header("Propiedades de la animacion")]
    [Space(7)]
    [SerializeField] private int _squaresPerMove = 1;
    [SerializeField] private float _moveDuration = 0.2f;
    [SerializeField] private float _stepCooldown = 0.2f;
    
    private Transform _tr;
    private ParticleEmitter _dust;
    private GameManager _gameManager;
    
    private float _lastMove;
    private Vector3 _targetPos;
    private Vector3 _dir;
    private float _halfSquares;
    private bool _moving;

    private void Move()
    {
        _moving = true;
        
		_dust.Emit();

        _tr.DOMove(_targetPos, _moveDuration)
            .SetEase(Ease.OutQuart)
            .OnComplete(() =>
            {
                _moving = false;
                _lastMove = Time.time;
            });
    }

    private void ProcessInput(Vector2 input)
    {
        _dir = GetDirection(input).normalized;
        _targetPos = _tr.position + _dir * _squaresPerMove;
        
        if (Physics2D.Raycast(_tr.position, _dir, _halfSquares, _wallMask))
        {
            _moving = false;
            return;
        }

        RaycastHit2D hit = Physics2D.Raycast(_tr.position, _dir, _halfSquares, _boxMask);
        if (hit.collider)
        {
            if (!_gameManager.GetPushableByObj(hit.collider.gameObject).Push(_dir, _squaresPerMove, _targetPos, _moveDuration))
            {
                _moving = false;
                return;
            }
        }
        
        GameManager.Instance.SaveSnapshot();
        
        Move();
    }

    private static Vector3 GetDirection(Vector2 input)
    {
        if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
            return new Vector3(input.x > 0 ? 1 : -1, 0, 0);
        if (Mathf.Abs(input.y) > Mathf.Abs(input.x))
            return new Vector3(0, input.y > 0 ? 1 : -1, 0);
        
        return Vector3.zero;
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
                Debug.Log("MOVE RESTORED");
            });

        enabled = state.Enabled;
    }
    
    private void Awake()
    {
        _tr = transform;
        _dust = GetComponent<ParticleEmitter>();
        _halfSquares = _squaresPerMove * 0.5f;
    }

    private void Start()
    {
        _gameManager = GameManager.Instance;
    }

    private void Update()
    {
        if (_moving) return;
        
        Vector2 input = _moveAction.action.ReadValue<Vector2>();
        
        if (Time.time - _lastMove >= _stepCooldown && input != Vector2.zero && !_gameManager.Undoing)
        {
            ProcessInput(input);
        }
    }
}