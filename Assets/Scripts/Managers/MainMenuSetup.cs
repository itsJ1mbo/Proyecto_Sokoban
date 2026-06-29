using DG.Tweening;
using UnityEngine;

public class MainMenuSetup : MonoBehaviour
{
    [Header("Background animation")]
    [Space(7)]
    [SerializeField] private float _endScale;
    [SerializeField] private float _duration;
    [SerializeField] private Ease _ease;

    private int _start = Animator.StringToHash("start");

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.DOScaleY(_endScale, _duration)
            .SetEase(_ease)
            .OnComplete(() => 
            {
                GetComponentInChildren<Animator>().SetTrigger(_start);
            });
    }
}
