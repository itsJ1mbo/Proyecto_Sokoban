using System.Collections.Generic;
using Objects;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [SerializeField] private Levels _levels;
    [SerializeField] private GameObject _player;

    private Dictionary<GameObject, PushableObject> _pushableCache = new Dictionary<GameObject, PushableObject>();
    private PlayerMove _move;
    private GameObject _currentLevelObj;
    private Level _currentLevel;
    
    private int _currentLevelId = 0;

    public PushableObject GetPushableByObj(GameObject obj)
    {
        return _pushableCache.GetValueOrDefault(obj);
    }
    
    public List<ISnapshotable> GetSnapshotables()
    {
        return _currentLevel.GetSnapshotables();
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
        if(_currentLevelObj)
            Destroy(_currentLevelObj);
        
        _currentLevelId++;
        _currentLevelObj = InstantiateLevel();
    }

    public void SetLevelById(int id)
    {
        if(_currentLevelObj) 
            Destroy(_currentLevelObj);
        
        _currentLevelId = id;
        _currentLevelObj = InstantiateLevel();
    }

    private GameObject InstantiateLevel()
    {
        GameObject levelObj = Instantiate(_levels.GetLevelById(_currentLevelId), Vector3.zero, Quaternion.identity);
        _currentLevel = levelObj.GetComponent<Level>();
        
        RefreshCache(_currentLevel.GetBoxesInLevel());
        _move.Teleport(_currentLevel.GetPlayerSpawn().position);
        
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

    private void Start()
    {
        _move = _player.GetComponent<PlayerMove>();
        _currentLevelObj = InstantiateLevel();
    }
}
