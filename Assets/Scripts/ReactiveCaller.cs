using UnityEngine;

public class ReactiveCaller : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<IInverterReactive>(out var reactive))
        {
            reactive.OnInversionChanged(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent<IInverterReactive>(out var reactive))
        {
            reactive.OnInversionChanged(false);
        }
    }
}
