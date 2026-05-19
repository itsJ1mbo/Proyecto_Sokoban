using DG.Tweening;
using UnityEngine;

public class ChangeLayout : MonoBehaviour, ISnapshotable
{
    [SerializeField] private Transform _inverterObject;
    [SerializeField] private Transform _inverterObjectSprite;
    [SerializeField] private Vector3 _finalScale;
    
    [Header("Propiedades de la animacion")]
    [Space(7)]
    [SerializeField] private Vector3 _shakeForce;
    [SerializeField] private int _vibrato;
    [SerializeField] private float _randomness;
    [SerializeField] private float _duration = 1f;
    [SerializeField] private bool _fixed;

    private GameManager _gameManager;
    private ProximityDetector _detector;
    
    private bool _isScalingOut;

    private void Change(Vector3 targetScale)
    {
        _inverterObject.localScale = targetScale;
        _inverterObjectSprite.localScale = _inverterObject.localScale;

        _gameManager.GetCamera().transform.DOShakeRotation(_duration, _shakeForce, _vibrato, _randomness, false);
    }
    
    public UndoManager.ObjectState GetCurrentState() => new UndoManager.ObjectState 
    {
        Scale = _inverterObject.localScale,
        Enabled = enabled
    };

    public void RestoreState(UndoManager.ObjectState state, Sequence seq, float duration)
    {
        _isScalingOut = !_isScalingOut;
        
        _inverterObject.localScale = state.Scale;
        _inverterObjectSprite.localScale = _inverterObject.localScale;
        enabled = state.Enabled;
        
        seq.Join(_gameManager.GetCamera().transform.DOShakeRotation(duration, _shakeForce, _vibrato, _randomness, false));
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_gameManager.Undoing || other.TryGetComponent<ReactiveCaller>(out _)) return;

        _isScalingOut = !_isScalingOut;
        _detector.SetInverterState(_isScalingOut);
        Vector3 target = _isScalingOut ? _finalScale : Vector3.zero;

        Change(target);
    }

    private void Start()
    {
        _gameManager = GameManager.Instance;

        _detector = GetComponentInChildren<ProximityDetector>();
    }
}