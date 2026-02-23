using System.Collections.Generic;
using Objects;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [SerializeField] private Levels _levels;
    [SerializeField] private GameObject _player;

    private Dictionary<GameObject, PushableObject> _pushableCache;
    private PlayerMove _move;
    private GameObject _currentLevel;
    
    private int _currentLevelId = 0;

    public PushableObject GetPushableByObj(GameObject obj)
    {
        return _pushableCache.GetValueOrDefault(obj);
    }

    private void RefreshCache(PushableObject[] boxesInLevel)
    {
        _pushableCache.Clear();
        
        foreach (var box in boxesInLevel)
        {
            _pushableCache.Add(box.gameObject, box);
        }
    }

    public void NextLevel()
    {
        if(_currentLevel)
            Destroy(_currentLevel);
        
        _currentLevelId++;
        _currentLevel = InstantiateLevel();
    }

    public void SetLevelById(int id)
    {
        if(_currentLevel) 
            Destroy(_currentLevel);
        
        _currentLevelId = id;
        _currentLevel = InstantiateLevel();
    }

    private GameObject InstantiateLevel()
    {
        GameObject levelObj = Instantiate(_levels.GetLevelById(_currentLevelId), Vector3.zero, Quaternion.identity);
        Level levelCmp = levelObj.GetComponent<Level>();
        
        RefreshCache(levelCmp.GetBoxesInLevel());
        _move.Teleport(levelCmp.GetPlayerSpawn().position);
        
        return levelObj;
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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _move = _player.GetComponent<PlayerMove>();
        _pushableCache = new Dictionary<GameObject, PushableObject>();
        _currentLevel = InstantiateLevel();
    }
}
