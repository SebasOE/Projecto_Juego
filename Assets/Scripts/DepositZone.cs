using UnityEngine;

[RequireComponent(typeof(Collider))]
public class DepositZone : MonoBehaviour
{
    private Collider zona;

    void Awake()
    {
        zona = GetComponent<Collider>();
    }

    internal bool Contiene(Collider jugador)
    {
        return isActiveAndEnabled && zona != null && zona.enabled && jugador != null && jugador.enabled &&
            Physics.ComputePenetration(zona, zona.transform.position, zona.transform.rotation,
                jugador, jugador.transform.position, jugador.transform.rotation, out _, out _);
    }
}
