using UnityEngine;

public class ProximityDetector : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _warningRenderer;
    [SerializeField] private Sprite _activeSprite;
    [SerializeField] private Sprite _defaultSprite;

    private Bounce _bounce;

    private bool _inverterActive;
    private bool _playerInZone;
    private float _timeOfExit;

    public void SetInverterState(bool active)
    {
        _inverterActive = active;

        if (_inverterActive)
        {
            _warningRenderer.sprite = _activeSprite;
            _bounce.SetOgScale();
            _bounce.enabled = false;
            enabled = true;
            _timeOfExit = 0f;
        }
        else
        {
            _bounce.enabled = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent<PlayerState>(out var player)) return;

        _playerInZone = true;
        enabled = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.TryGetComponent<PlayerState>(out var player)) return;

        _playerInZone = false;
        _timeOfExit = Time.time;
    }

    private void LateUpdate()
    {
        bool visible = _playerInZone || _inverterActive;

        if (visible)
        {
            if (_warningRenderer.gameObject.activeSelf) return;

            _warningRenderer.gameObject.SetActive(true);
        }
        else
        {
            if (!(Time.time > _timeOfExit + 0.1f)) return;

            if (_warningRenderer.gameObject.activeSelf)
            {
                _bounce.SetOgScale();
                _warningRenderer.sprite = _defaultSprite;
                _warningRenderer.gameObject.SetActive(false);
            }
            enabled = false;
        }
    }

    private void Awake()
    {
        _bounce = _warningRenderer.GetComponent<Bounce>();
        enabled = false;

        if (_warningRenderer) _warningRenderer.gameObject.SetActive(false);
    }
}
