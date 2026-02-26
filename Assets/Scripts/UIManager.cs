using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("Tutorial")]
    [Space(7)]
    [SerializeField] private Image _wasd;
    [SerializeField] private Image _arrows;
    
    [SerializeField] private float _endPosition = -98f;
    [SerializeField] private float _duration = 0.2f;
    [SerializeField] private float _delay = 1f;

    private bool _tutorial;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _wasd.rectTransform.DOAnchorPosY(_endPosition, _duration)
            .SetDelay(_delay)
            .SetEase(Ease.InCirc);
        
        _arrows.rectTransform.DOAnchorPosY(_endPosition, _duration)
            .SetDelay(_delay)
            .SetEase(Ease.InCirc);
    }

    public void EndTutorial(LevelManager.LevelInfo info)
    {
        if (info.Id != 1) return;
        
        _wasd.gameObject.SetActive(false);
        _arrows.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
