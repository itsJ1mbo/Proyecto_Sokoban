using System;
using DG.Tweening;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] private LayerMask _wallMask;
    [SerializeField] private LayerMask _boxMask;

    [Header("Propiedades de la animacion")]
    [Space(7)]
    [SerializeField] private int _squaresPerMove = 1;
    [SerializeField] private float _moveDuration = 0.2f;
    [SerializeField] private float _stepCooldown = 0.2f;
    
    private Transform _tr;
    private GameManager _gameManager;
    
    private float _lastMove;
    private Vector3 _targetPos;
    private Vector3 _dir;
    private float _halfSquares;
    private bool _moving; 

    public bool RequestMove(Vector2 input, Action onFinish)
    {
        if (_gameManager.Undoing || _moving || !(Time.time - _lastMove >= _stepCooldown)) return false;

        _dir = GetDirection(input).normalized;
        _targetPos = _tr.position + _dir * _squaresPerMove;

        RaycastHit2D hitWall = Physics2D.Raycast(_tr.position, _dir, _halfSquares, _wallMask);
        if (hitWall.collider)
        {
            if (hitWall.collider.TryGetComponent<Wall>(out var wall))
            {
                if(wall.IsWalling())
                {
                    _moving = false;
                    return false;
                }
            }
            else
            {
                _moving = false;
                return false;
            }
        }

        RaycastHit2D hit = Physics2D.Raycast(_tr.position, _dir, _halfSquares, _boxMask);
        if (hit.collider)
        {
            if (!_gameManager.GetPushableByObj(hit.collider.gameObject).Push(_dir, _squaresPerMove, _targetPos, _moveDuration))
            {
                _moving = false;
                return false;
            }
        }

        Move(onFinish);

        return true;
    }

    private void Move(Action onFinish)
    {
        _moving = true;

        _tr.DOMove(_targetPos, _moveDuration)
            .SetEase(Ease.OutQuart)
            .OnComplete(() =>
            {
                _moving = false;
                _lastMove = Time.time;
                onFinish?.Invoke();
            });
    }

    private static Vector3 GetDirection(Vector2 input)
    {
        if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
            return new Vector3(input.x > 0 ? 1 : -1, 0, 0);
        if (Mathf.Abs(input.y) > Mathf.Abs(input.x))
            return new Vector3(0, input.y > 0 ? 1 : -1, 0);
        
        return Vector3.zero;
    }

    public void RestoreState(UndoManager.ObjectState state, Sequence seq, float duration)
    {
        _tr.DOKill();
        _moving = true;

        seq.Join(_tr.DOMove(state.Position, duration)
            .SetEase(Ease.OutSine)
            .OnComplete(() =>
            {
                _moving = false;
                enabled = state.Enabled;
            })
        );
    }

    private void Awake()
    {
        _tr = transform;
        _halfSquares = _squaresPerMove * 0.5f;
    }

    private void Start()
    {
        _gameManager = GameManager.Instance;
    }

    private void OnDisable()
    {
        _tr.DOKill();

        _moving = false;
    }
}