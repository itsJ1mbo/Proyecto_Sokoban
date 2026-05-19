using UnityEngine;

public class GoalComponent : MonoBehaviour, IInverterReactive
{
    [SerializeField] private bool _canWin;

    private Transform _tr;
    
    private void OnTriggerStay2D(Collider2D other)
    {
        if (_canWin && other.transform.position == _tr.position)
            GameManager.Instance.NextLevel();
    }

    private void Awake()
    {
        _tr = transform;
    }

    public void OnInversionChanged(bool isInverted)
    {
        _canWin = isInverted;
    }
}
