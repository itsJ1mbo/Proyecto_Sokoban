using UnityEngine;

public class GoalComponent : MonoBehaviour
{
    private Transform _tr;
    
    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.transform.position == _tr.position)
            LevelManager.Instance.NextLevel();
    }

    private void Start()
    {
        _tr = transform;
    }
}
