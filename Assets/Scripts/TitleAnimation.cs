using UnityEngine;

public class TitleAnimation : MonoBehaviour
{
    public void AnimationEnd()
    {
        transform.GetChild(0).gameObject.SetActive(true);
    }
}
