using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class AnimationController : MonoBehaviour
{
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;

    private int _movingParam;
    private int _deathParam;
    private int _sleepParam;

    public void Move(bool b)
    {
        _animator.SetBool(_movingParam, b);
    }

    public void Die(bool b)
    {
        _animator.SetBool(_deathParam, b);
    }

    public void Sleep(bool b)
    {
        _animator.SetBool(_sleepParam, b);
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
        _deathParam = Animator.StringToHash("death");
        _sleepParam = Animator.StringToHash("skeeping");
    }
}