using System;
using DG.Tweening;
using UnityEngine;

public class TransitionManager : MonoBehaviour
{
    public static TransitionManager Instance;

    [SerializeField] private float _transitionDuration = 2f;

    private int _progress = Shader.PropertyToID("_progress");

    public void Transition(Action action)
    {
        Cover()
        .OnComplete(() =>
        {
            action?.Invoke();
            OnScreenCovered();
        });
    }

    public void Transition(Func<AsyncOperation> asyncAction)
    {
        Cover()
        .OnComplete(() =>
        {
            AsyncOperation op = asyncAction?.Invoke();
            if (op != null)
            {
                op.completed += (operation) => OnScreenCovered();
            }
        });
    }

    private Tween Cover()
    {
        return DOTween.To(
                    () => Shader.GetGlobalFloat(_progress),
                    x => Shader.SetGlobalFloat(_progress, x),
                    1f,
                    _transitionDuration
                )
                .SetEase(Ease.InOutSine);
    }

    private void OnScreenCovered()
    {
        DOTween.To(
                () => Shader.GetGlobalFloat(_progress),
                x => Shader.SetGlobalFloat(_progress, x),
                0f,
                _transitionDuration
            )
            .SetEase(Ease.InOutSine);
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        Shader.SetGlobalFloat(_progress, 0f);
    }
}
