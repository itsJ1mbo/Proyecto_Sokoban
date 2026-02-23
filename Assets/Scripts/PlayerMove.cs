using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] private InputActionReference _moveAction;
    [SerializeField] private LayerMask _wallMask;
    [SerializeField] private LayerMask _boxMask;
    
    [SerializeField] private int _squaresPerMove = 1;
    [SerializeField] private float _speed = 10;
    [SerializeField] private float _stepCooldown = 0.2f;
    
    private Transform _tr;
    private LevelManager _levelManager;
    
    private float _lastMove;
    private Vector3 _targetPos;
    private Vector3 _dir;
    private float _halfSquares;
    private bool _moving;

    private void Move()
    {
        _tr.position = Vector3.MoveTowards(_tr.position, _targetPos, _speed * Time.deltaTime);
        
        if (Vector3.Distance(_tr.position, _targetPos) > 0.001f)
            return;
        
        _lastMove = Time.time;
        _moving = false;
        _tr.position = _targetPos;
    }

    private void ProcessInput()
    {
        Vector2 input = _moveAction.action.ReadValue<Vector2>();
        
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
            if (!_levelManager.GetPushableByObj(hit.collider.gameObject).Push(_dir, _squaresPerMove, _targetPos, _speed))
            {
                _moving = false;
                return;
            }
        }
        
        _moving = true;
    }
    
    public void Teleport(Vector3 newPos)
    {
        _tr.position = newPos;
        _targetPos = newPos;
        _moving = false;
    }

    private static Vector3 GetDirection(Vector2 input)
    {
        if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
            return new Vector3(input.x > 0 ? 1 : -1, 0, 0);
        if (Mathf.Abs(input.y) > Mathf.Abs(input.x))
            return new Vector3(0, input.y > 0 ? 1 : -1, 0);
        
        return Vector3.zero;
    }
    
    private void Awake()
    {
        _tr = transform;
    }

    private void Start()
    {
        _halfSquares = _squaresPerMove * 0.5f;
        _levelManager = LevelManager.Instance;
    }

    private void Update()
    {
        if (Time.time - _lastMove >= _stepCooldown && !_moving)
        {
            ProcessInput();
        }

        if (_moving)
        {
            Move();
        }

        if (_moveAction.action.WasReleasedThisFrame())
        {
            _lastMove = Time.time;
        }
    }
}