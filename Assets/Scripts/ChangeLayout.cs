using System.Collections;
using UnityEngine;

public class ChangeLayout : MonoBehaviour
{
    [SerializeField] private Transform _inverterObject;
    [SerializeField] private Vector3 _finalScale;
    [SerializeField] private float _duration = 1f;
    [SerializeField] private bool _fixed;
    [SerializeField] private AnimationCurve _scalingCurve = AnimationCurve.Linear(0, 0, 1, 1);

    private PlayerMove _playerMove;
    private Transform _tr;
    private Coroutine _scaleCoroutine;
    
    private bool _locked;
    private bool _isScalingOut;

    private IEnumerator ScaleRoutine(Vector3 targetScale)
    {
        if (_duration <= 0)
        {
            _inverterObject.localScale = targetScale;
            if (_fixed && _playerMove) _playerMove.enabled = true;
            _scaleCoroutine = null;
            yield break;
        }
        
        float elapsed = 0;
        Vector3 startScale = _inverterObject.localScale;

        while (elapsed < _duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / _duration);

            float curveValue = _scalingCurve.Evaluate(t);
            
            _inverterObject.localScale = Vector3.Lerp(startScale, targetScale, curveValue);
            yield return null;
        }

        _inverterObject.localScale = targetScale;
        
        if (_fixed && _playerMove)
            _playerMove.enabled = true;

        _scaleCoroutine = null;
    }
    
    private void OnTriggerStay2D(Collider2D other)
    {
        if (_tr.position != other.transform.position || _locked) return;

        _locked = true;

        _isScalingOut = !_isScalingOut;
        Vector3 target = _isScalingOut ? _finalScale : Vector3.zero;

        if (_fixed)
        {
            _playerMove = other.GetComponent<PlayerMove>();
            if (_playerMove) _playerMove.enabled = false;
        }

        if (_scaleCoroutine != null) StopCoroutine(_scaleCoroutine);
        _scaleCoroutine = StartCoroutine(ScaleRoutine(target));
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (_scaleCoroutine != null)
        {
            StopCoroutine(_scaleCoroutine);
            _scaleCoroutine = null;
        }
        
        _locked = false;
    }
    
    private void Awake()
    {
        _tr = transform;
    }
}