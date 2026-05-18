using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        Alive,
        Dead
    }

    public static GameManager Instance { get; private set; }
    public bool Undoing { get; private set; }

    [SerializeField] private GameObject _playerPrefab;
    
    private Dictionary<GameObject, PushableObject> _pushableCache = new Dictionary<GameObject, PushableObject>();
    
    private GameObject _player;
    private CinemachineCamera _camera;

    private LevelManager _levelManager;
    private UndoManager _undoManager;
    private InputManager _inputManager;

    public PushableObject GetPushableByObj(GameObject obj)
    {
        return _pushableCache.GetValueOrDefault(obj);
    }

    public CinemachineCamera GetCamera()
    {
        return _camera;
    }

    public void NextLevel()
    {
        _inputManager.enabled = false;
        _player.GetComponentInChildren<AnimationController>().Move(false);
        _levelManager.NextLevel(_player);
    }

    public void SetLevelById(int id)
    {
        _inputManager.enabled = false;
        _levelManager.SetLevelById(id, _player);
    }

    public void InitializeLevel(LevelManager.LevelInfo info)
    {
        RefreshCache(info.PushableObjects);
        
        _camera = info.LevelCamera;
        
        _inputManager.enabled = true;
    }

    public void RequestUndo(InputAction.CallbackContext context)
    {
        if (Undoing || !context.performed) return;

        _inputManager.GotInput();

        Undoing = true;
        _undoManager.Undo(() =>
        {
            Undoing = false;
        });
    }
    
    private void RefreshCache(List<PushableObject> boxesInLevel)
    {
        _pushableCache.Clear();
        
        foreach (var box in boxesInLevel)
        {
            _pushableCache.Add(box.gameObject, box);
        }
    }

    public void OnStateChange(GameState newState)
    {
        switch (newState)
        {
            case GameState.Alive:
                _inputManager.enabled = true;
                _player.GetComponent<AnimationController>().Die(false);
                break;
            case GameState.Dead:
                _inputManager.enabled = false;
                _player.GetComponent<AnimationController>().Die(true);
                break;
            default:
                break;
        }
    }

    public void StartGame()
    {
        TransitionManager.Instance.Transition(() => SceneManager.LoadSceneAsync("Game"));
    }

    public void ExitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void OnGameStarted(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "Game") return;

        _player = Instantiate(_playerPrefab, Vector3.zero, Quaternion.identity);
        _inputManager.SetPlayer(_player);
        NextLevel();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnGameStarted;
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
        _levelManager = LevelManager.Instance;
        _undoManager = UndoManager.Instance;
        _inputManager = InputManager.Instance;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnGameStarted;
    }
}