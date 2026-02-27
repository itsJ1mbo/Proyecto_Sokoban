using UnityEngine;

public class ParticleEmitter : MonoBehaviour
{
    [SerializeField] private ParticleSystem _system;

    public void Emit()
    {
        _system.Play();
    }
}
