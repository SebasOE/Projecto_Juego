using UnityEngine;

public class VidaHormiga : MonoBehaviour
{
    [Header("Muerte")]
    public float alturaMuerte = -66f;

    public Collider zonaSegura;

    private Rigidbody rb;
    private bool estaMuerta = false;
    private Vector3 inicio;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        inicio = transform.position;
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
        if (ModoJuego.cooperativo)
        {
            Reaparecer();
            return;
        }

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

    void Reaparecer()
    {
        Debug.Log(name + " ha caido y vuelve al inicio.");

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.position = inicio;
        }

        transform.position = inicio;
    }
}
