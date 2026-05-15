using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }

    [SerializeField] private InputActionReference _moveAction;
    [SerializeField] private GameObject _player;

    [SerializeField] private float _noInputTime;

    private AnimationController _anim;
    private ParticleEmitter _dust;
    private PlayerMove _playerMove;
    private PlayerState _playerState;
    private float _time;

    public void GotInput()
    {
        _anim.Sleep(false);
        _time = 0;
    }

    private void ProcessInput(Vector2 input)
    {
        GotInput();

        if (_playerMove.RequestMove(input, () => {_anim.Move(false);}))
        {
            UndoManager.Instance.SaveSnapshot(_playerState);
            _anim.Move(true);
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
        else
        {
            _time += Time.deltaTime;
            if (_time >= _noInputTime)
            {
                _anim.Sleep(true);
            }
        }
    }

    private void Awake()
    {
        if (!Instance)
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
        _playerMove = _player.GetComponent<PlayerMove>();
        _anim = _player.GetComponent<AnimationController>();
        _dust = _player.GetComponent<ParticleEmitter>();
        _playerState = _player.GetComponent<PlayerState>();
    }
}
