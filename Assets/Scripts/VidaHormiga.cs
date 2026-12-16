using UnityEngine;

public class VidaHormiga : MonoBehaviour
{
    [Header("Muerte")]
    public float alturaMuerte = -66f;

    public Collider zonaSegura;

    private Rigidbody rb;
    private bool estaMuerta = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (estaMuerta || transform.position.y > alturaMuerte)
            return;

        if (zonaSegura != null && zonaSegura.bounds.Contains(transform.position))
        return;

        foreach (ContactPoint contacto in collision.contacts)
        {
            if (contacto.normal.y > 0.5f)
            {
                Morir();
                return;
            }
        }
    }

    void Morir()
    {
        estaMuerta = true;

        Debug.Log("¡La hormiga ha muerto!");

        // Detener el movimiento
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        PlayerMovement movimiento =
            GetComponent<PlayerMovement>();

        if (movimiento != null)
            movimiento.enabled = false;

        // Mostrar pantalla de muerte
        MuerteUI pantalla =
            FindFirstObjectByType<MuerteUI>();

        if (pantalla != null)
        {
            pantalla.MostrarPantallaMuerte();
        }
        else
        {
            Debug.LogError("No se encuentra MuerteUI.");
        }
    }
}