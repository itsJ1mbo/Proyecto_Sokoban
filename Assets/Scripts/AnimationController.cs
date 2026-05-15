using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class AnimationController : MonoBehaviour
{
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;

    private int _movingParam;

    public void SetAnim(bool b)
    {
        _animator.SetBool(_movingParam, b);
    }

    public void SetDirection(Vector2 dir)
    {
        _spriteRenderer.flipX = dir.x switch
        {
            > 0 => false,
            < 0 => true,
            _ => _spriteRenderer.flipX
        };
    }

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _movingParam = Animator.StringToHash("moving");
    }
}