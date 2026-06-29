using System.Collections;
using EasyTextEffects;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject _title;
    [SerializeField] private GameObject _subTitle;

    [SerializeField] private float _maxTime;

    private float _time = 0f;

    private IEnumerator TitleAppear(GameObject title, float time)
    {
        yield return new WaitForSeconds(time);

        title.SetActive(true);

        if (_title == title)
        {
            StartCoroutine(TitleAppear(_subTitle, time + 1));
        }
    }

    private void Awake()
    {
        StartCoroutine(TitleAppear(_title, 1));
    }

    // Update is called once per frame
    void Update()
    {
        _time += Time.deltaTime;
        if (_time >= _maxTime)
        {
            _title.GetComponent<TextEffect>().StartManualEffects();
            _time = 0f;
        }
    }
}
