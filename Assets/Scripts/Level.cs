using UnityEngine;

public class Level : MonoBehaviour
{
    [SerializeField] private Transform _playerSpawn;
    [SerializeField] private PushableObject[] _boxesInLevel;

    public Transform GetPlayerSpawn()
    {
        return _playerSpawn;
    }

    public PushableObject[] GetBoxesInLevel()
    {
        return _boxesInLevel;
    }

    private void OnValidate()
    {
        _boxesInLevel = GetComponentsInChildren<PushableObject>();
    }
}
