using UnityEngine;
using UnityEngine.Windows;

public class ParticleEmitter : MonoBehaviour
{
    [SerializeField] private ParticleSystem[] _system;

    public void Emit(Vector2 dir = default)
    {
        if(dir.x >= 0)
        {
            _system[0].Play();
        }
        else
        {
            _system[1].Play();
        }
    }
}
