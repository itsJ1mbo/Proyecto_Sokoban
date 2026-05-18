using System;
using DG.Tweening;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    [Header("Tutorial")]
    [Space(7)]
    [SerializeField] private Transform _wasd;
    [SerializeField] private Transform _arrows;
    
    [SerializeField] private float _endPosition = -98f;
    [SerializeField] private float _duration = 0.2f;
    [SerializeField] private float _delay = 1f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _wasd.DOMoveY(_endPosition, _duration)
            .SetDelay(_delay)
            .SetEase(Ease.InCirc).OnComplete(() =>
            {
                _wasd.GetComponent<ParticleEmitter>().Emit();
            });
        
        _arrows.DOMoveY(_endPosition, _duration)
            .SetDelay(_delay)
            .SetEase(Ease.InCirc).
            OnComplete(() =>
            {
                _arrows.GetComponent<ParticleEmitter>().Emit();
            });
    }

    private void OnDestroy()
    {
        _wasd.DOKill();
        _arrows.DOKill();
    }
}
