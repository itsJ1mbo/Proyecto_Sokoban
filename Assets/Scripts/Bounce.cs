using DG.Tweening;
using UnityEngine;

public class Bounce : MonoBehaviour
{
    [SerializeField] private float _scaleMultiply;
    [SerializeField] private float _duration;

    private Vector3 _ogScale;

    public void SetOgScale()
    {
        transform.localScale = _ogScale;
    }

    private void OnEnable()
    {
        transform.DOScale(_ogScale * _scaleMultiply, _duration)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine);
    }

    private void Awake()
    {
        _ogScale = transform.localScale;
    }

    private void OnDisable()
    {
        transform.DOKill();
    }
}
