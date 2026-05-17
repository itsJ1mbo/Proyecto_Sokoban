using UnityEngine;

public class Wall : MonoBehaviour, IInverterReactive
{
    private bool _inverted;

    public bool IsWalling()
    {
        return !_inverted;
    }

    public void OnInversionChanged(bool isInverted)
    {
        _inverted = isInverted;
    }
}
