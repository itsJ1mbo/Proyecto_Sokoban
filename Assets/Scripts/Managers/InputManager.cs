using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    [SerializeField] private InputActionReference _moveAction;
    [SerializeField] private GameObject _player;

    private AnimationController _anim;
    private ParticleEmitter _dust;
    private PlayerMove _playerMove;
    private PlayerState _playerState;

    private void ProcessInput(Vector2 input)
    {
        if (_playerMove.RequestMove(input, () => {_anim.SetAnim(false);}))
        {
            UndoManager.Instance.SaveSnapshot(_playerState);
            _anim.SetAnim(true);
            _anim.SetDirection(input);
            _dust.Emit(input);
        }
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 input = _moveAction.action.ReadValue<Vector2>();
        if (input != Vector2.zero)
        {
            ProcessInput(input);
        }
    }

    private void Start()
    {
        _playerMove = _player.GetComponent<PlayerMove>();
        _anim = _player.GetComponent<AnimationController>();
        _dust = _player.GetComponent<ParticleEmitter>();
        _playerState = _player.GetComponent<PlayerState>();
    }
}
