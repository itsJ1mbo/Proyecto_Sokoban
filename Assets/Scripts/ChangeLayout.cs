using System;
using System.Collections;
using UnityEngine;

public class ChangeLayout : MonoBehaviour
{
    [SerializeField] private Transform _inverterObject;
    [SerializeField] private Vector3 _finalScale;
    
    [SerializeField] private float _speed;
    [SerializeField] private bool _fixed;
    
    private PlayerMove _go;
    private Transform _tr;
    
    private Vector3 _targetScale;
    private bool _locked;

    private enum STATE
    {
        STOP,
        OUT,
        IN
    }
    
    private STATE _state;
    private STATE _lastState;

    private void OnTriggerStay2D(Collider2D other)
    {
        if (_tr.position != other.transform.position || _locked) return;
        
        _locked = true;
        
        switch (_state)
        {
            case STATE.IN:
                _state = STATE.OUT;
                break;
            case STATE.OUT:
                _state = STATE.IN;
                break;
            case STATE.STOP:
                _state = _lastState == STATE.IN ? STATE.OUT : STATE.IN; 
                break;
            default:
                break;
        }
        
        if (_fixed)
        {
            _go = other.GetComponent<PlayerMove>();
            _go.enabled = false;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        _lastState = _state;
        _state = STATE.STOP;
        
        _locked = false;
    }

    private void Start()
    {
        _tr = transform;
        
        _state = STATE.STOP;
        _lastState = STATE.IN;
    }

    // Update is called once per frame
    void Update()
    {
        switch (_state)
        {
            case STATE.IN:
                _inverterObject.localScale = Vector3.MoveTowards(_inverterObject.localScale, new Vector3(0, 0, 0), _speed * Time.deltaTime);
                break;
            case STATE.OUT:
                _inverterObject.localScale = Vector3.MoveTowards(_inverterObject.localScale, _finalScale, _speed * Time.deltaTime);
                break;
            case STATE.STOP:
            default:
                break;
        }

        if (!_fixed) return;
        
        switch (_state)
        {
            case STATE.IN:
                if (_inverterObject.localScale.x <= 0) _go.enabled = true;
                break;
            case STATE.OUT:
                if (_inverterObject.localScale.x >= _finalScale.x) _go.enabled = true;
                break;
            case STATE.STOP:
            default:
                break;
        }
    }
}
