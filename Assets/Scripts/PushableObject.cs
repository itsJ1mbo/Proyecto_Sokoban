using UnityEngine;

public class PushableObject : MonoBehaviour
{
    [SerializeField] private LayerMask _wallMask;
    [SerializeField] private LayerMask _boxMask;
    
    private Transform _tr;
    private LevelManager _levelManager;
    
    private Vector3 _targetPos;
    private float _speed;
    private bool _moving;
    
    public bool Push(Vector3 dir, float squares, Vector3 callerTarget, float speed)
    {
        Vector3 target = callerTarget + (dir.normalized * squares);
        
        if (Physics2D.Raycast(_tr.position, dir, squares * 0.5f, _wallMask)) 
            return false;
        
        RaycastHit2D hit = Physics2D.Raycast(_tr.position, dir, squares * 0.5f, _boxMask);
        if (hit.collider)
        {
            if(!_levelManager.GetPushableByObj(hit.collider.gameObject).Push(dir, squares, target, speed))
                return false;
        }
        
        _moving = true;
        _targetPos = target;
        _speed = speed;
        
        return true;
    }

    private void Move()
    {
        _tr.position = Vector3.MoveTowards(_tr.position, _targetPos, _speed * Time.deltaTime);

        if (Vector3.Distance(_tr.position, _targetPos) > 0.001f)
            return;
        
        _tr.position = _targetPos;
        _moving = false;
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        _tr = transform;
        _levelManager = LevelManager.Instance;
    }

    private void Update()
    {
        if (_moving)
        {
            Move();
        }
    }
}
