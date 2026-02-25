using DG.Tweening;
using UnityEngine;

public class ChangeLayout : MonoBehaviour, ISnapshotable
{
    [SerializeField] private Transform _inverterObject;
    [SerializeField] private Vector3 _finalScale;
    [SerializeField] private float _duration = 1f;
    [SerializeField] private bool _fixed;
    [SerializeField] private Ease _ease = Ease.InOutQuad;

    private PlayerMove _playerMove;
    private Transform _tr;
    private Tween _scaleTween;
    private GameManager _gameManager;
    
    private bool _locked;
    private bool _isScalingOut;

    private void Change(Vector3 targetScale)
    {
        _scaleTween = _inverterObject.DOScale(targetScale, _duration)
            .SetEase(_ease)
            .OnComplete(() =>
            {
                if (_fixed && _playerMove)
                    _playerMove.enabled = true;
                
                _scaleTween = null;
                
                if (_gameManager.Undoing) _gameManager.ReportUndoFinished();
            });
    }
    
    public GameManager.ObjectState GetCurrentState() => new GameManager.ObjectState 
    {
        Scale = _inverterObject.localScale,
        Enabled = enabled
    };

    public void RestoreState(GameManager.ObjectState state, float duration)
    {
        _scaleTween?.Kill();
        _scaleTween = null;

        _isScalingOut = !_isScalingOut;
        _locked = false;

        _inverterObject.DOScale(state.Scale, duration)
            .SetEase(_ease)
            .OnComplete(() =>
            {
                if (_fixed && _playerMove)
                    _playerMove.enabled = true;
                
                _gameManager.ReportUndoFinished();
            });
        
        enabled = state.Enabled;
    }
    
    private void OnTriggerStay2D(Collider2D other)
    {
        if (_tr.position != other.transform.position || _locked || _gameManager.Undoing) return;

        _locked = true;
        
        if (_scaleTween == null)
        {
            _isScalingOut = !_isScalingOut;
            Vector3 target = _isScalingOut ? _finalScale : Vector3.zero;

            if (_fixed)
            {
                _playerMove = other.GetComponent<PlayerMove>();
                if (_playerMove) _playerMove.enabled = false;
            }

            Change(target);
        }
        else
        {
            _scaleTween?.Play();
        }
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
        if (_gameManager.Undoing) return;
        
        _scaleTween?.Pause();
        _locked = false;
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