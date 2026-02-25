using DG.Tweening;
using UnityEngine;

public class ChangeLayout : MonoBehaviour, ISnapshotable
{
    [SerializeField] private Transform _inverterObject;
    [SerializeField] private Vector3 _finalScale;
    
    [Header("Propiedades de la animacion")]
    [Space(7)]
    [SerializeField] private Vector3 _shakeForce;
    [SerializeField] private int _vibrato;
    [SerializeField] private float _randomness;
    [SerializeField] private float _duration = 1f;
    [SerializeField] private bool _fixed;

    private PlayerMove _playerMove;
    private GameManager _gameManager;
    
    private bool _isScalingOut;

    private void Change(Vector3 targetScale)
    {
        _inverterObject.localScale = targetScale;

        _gameManager.GetCamera().transform.DOShakeRotation(_duration, _shakeForce, _vibrato, _randomness, false)
            .OnComplete(() =>
            {
                if (_fixed && _playerMove)
                    _playerMove.enabled = true;
            });
    }
    
    public GameManager.ObjectState GetCurrentState() => new GameManager.ObjectState 
    {
        Scale = _inverterObject.localScale,
        Enabled = enabled
    };

    public void RestoreState(GameManager.ObjectState state, float duration)
    {
        _isScalingOut = !_isScalingOut;
        
        _inverterObject.localScale = state.Scale;
        enabled = state.Enabled;
        
        _gameManager.GetCamera().transform.DOShakeRotation(duration, _shakeForce, _vibrato, _randomness, false)
            .OnComplete(() =>
            {
                if (_fixed && _playerMove)
                    _playerMove.enabled = true;
            
                _gameManager.ReportUndoFinished();
            });
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_gameManager.Undoing) return;
        
        _isScalingOut = !_isScalingOut;
        Vector3 target = _isScalingOut ? _finalScale : Vector3.zero;

        if (_fixed)
        {
            _playerMove = other.GetComponent<PlayerMove>();
            if (_playerMove) _playerMove.enabled = false;
        }

        Change(target);
    }

    private void Start()
    {
        _gameManager = GameManager.Instance;
    }
}