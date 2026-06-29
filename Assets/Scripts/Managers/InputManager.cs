using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }

    [SerializeField] private InputActionReference _moveAction;

    [SerializeField] private float _noInputTime;

    private PlayerInput _playerInput;
    private GameObject _player;
    private AnimationController _anim;
    private ParticleEmitter _dust;
    private PlayerMove _playerMove;
    private float _time;

    public void SetPlayer(GameObject player)
    {
        _player = player;

        _playerMove = _player.GetComponent<PlayerMove>();
        _anim = _player.GetComponentInChildren<AnimationController>();
        _dust = _player.GetComponentInChildren<ParticleEmitter>();

        _playerInput.SwitchCurrentActionMap("Player");
    }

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
            UndoManager.Instance.SaveSnapshot(_player);
            _anim.Move(true);
            _anim.SetDirection(input);
            _dust.Emit(input);
        }
    }

    private void OnEnable()
    {
        if (_playerMove)
            _playerMove.enabled = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (!_player) return;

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

            _playerInput = GetComponent<PlayerInput>();
            _playerInput.actions.Disable();
            _playerInput.SwitchCurrentActionMap("UI");

            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDisable()
    {
        if (_playerMove)
            _playerMove.enabled = false;
    }
}
