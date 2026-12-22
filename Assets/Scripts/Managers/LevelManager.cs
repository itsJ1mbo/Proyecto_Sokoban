using System.Collections.Generic;
using Objects;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Events;

public class LevelManager : MonoBehaviour
{
    public struct LevelInfo
    {
        public int Id;
        public List<PushableObject> PushableObjects;
        public List<ISnapshotable> SnapshotableObjects;
        public CinemachineCamera LevelCamera;
    }
    
    public static LevelManager Instance { get; private set; }

    [SerializeField] private Levels _levels;
    [SerializeField] private UnityEvent<LevelInfo> _onLevelLoaded;

    private GameObject _currentLevelObj;
    private Level _currentLevel;
    
    private int _currentLevelId = -1;

    public void NextLevel(GameObject player)
    {
        if(_currentLevelObj)
        {
            Destroy(_currentLevelObj);
        }
        
        _currentLevelId = ++_currentLevelId % _levels.GetLevelCount();
        _currentLevelObj = InstantiateLevel(player);
    }

    public void SetLevelById(int id, GameObject player)
    {
        if(_currentLevelObj) 
            Destroy(_currentLevelObj);
        
        _currentLevelId = id;
        _currentLevelObj = InstantiateLevel(player);
    }

    private GameObject InstantiateLevel(GameObject player)
    {
        GameObject levelObj = Instantiate(_levels.GetLevelById(_currentLevelId), Vector3.zero, Quaternion.identity);
        _currentLevel = levelObj.GetComponent<Level>();
        
        player.transform.position = _currentLevel.GetPlayerSpawn().position;

        LevelInfo info = new LevelInfo()
        {
            Id = _currentLevelId,
            PushableObjects = _currentLevel.GetBoxesInLevel(),
            SnapshotableObjects = _currentLevel.GetSnapshotables(),
            LevelCamera = _currentLevel.GetLevelCamera()
        };
        
        _onLevelLoaded?.Invoke(info);
        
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
}
