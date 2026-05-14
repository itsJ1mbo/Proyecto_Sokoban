using System;
using System.Collections.Generic;
using DG.Tweening;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Pool;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public bool Undoing { get; private set; }

    [SerializeField] private GameObject _player;
    
    private Dictionary<GameObject, PushableObject> _pushableCache = new Dictionary<GameObject, PushableObject>();
    
    private CinemachineCamera _camera;
    private PlayerMove _playerMove;

    private LevelManager _levelManager;
    private UndoManager _undoManager;

    public void NextLevel()
    {
        _playerMove.enabled = false;
        _levelManager.NextLevel(_player);
    }

    public void SetLevelById(int id)
    {
        _playerMove.enabled = false;
        _levelManager.SetLevelById(id, _player);
    }

    public void InitializeLevel(LevelManager.LevelInfo info)
    {
        RefreshCache(info.PushableObjects);
        
        _camera = info.LevelCamera;
        
        _playerMove.enabled = true;
    }

    public void RequestUndo(InputAction.CallbackContext context)
    {
        if (Undoing || !context.performed) return;

        Undoing = true;
        _undoManager.Undo(() => Undoing = false);
    }

    public PushableObject GetPushableByObj(GameObject obj)
    {
        return _pushableCache.GetValueOrDefault(obj);
    }

    public CinemachineCamera GetCamera()
    {
        return _camera;
    }
    
    private void RefreshCache(List<PushableObject> boxesInLevel)
    {
        _pushableCache.Clear();
        
        foreach (var box in boxesInLevel)
        {
            _pushableCache.Add(box.gameObject, box);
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
        _levelManager = LevelManager.Instance;
        _undoManager = UndoManager.Instance;

        _playerMove = _player.GetComponent<PlayerMove>();
        
        _levelManager.NextLevel(_player);
    }
}