using UnityEngine;

public class GoalComponent : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        LevelManager.Instance.NextLevel();
    }
}
