using DG.Tweening;
using UnityEngine;

public class FloatEffect : MonoBehaviour
{
    [Header("Configuración de flotación")]
    [SerializeField] private float _distance = 0.1f;
    [SerializeField] private float _speed = 1.5f;

    private float _startLocalY;

    private void Awake()
    {
        _startLocalY = transform.localPosition.y;
    }

    private void Update()
    {
        float newY = _startLocalY + (Mathf.Sin(Time.time * _speed) * _distance);

        transform.localPosition = new Vector3(transform.localPosition.x, newY, transform.localPosition.z);
    }

    private void OnDestroy()
    {
        transform.DOKill();
    }
}
