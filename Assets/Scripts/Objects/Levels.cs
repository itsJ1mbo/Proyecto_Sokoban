using UnityEngine;

namespace Objects
{
    [CreateAssetMenu(fileName = "Levels", menuName = "Scriptable Objects/Levels")]
    public class Levels : ScriptableObject
    {
        [SerializeField] private GameObject[] _levels;

        public GameObject GetLevelById(int id)
        {
            return _levels[id];    
        }
        
        public int GetLevelCount() => _levels.Length;
    }
}
