
using UnityEngine;
using TMPro;

public class VidaHormiga : MonoBehaviour
{
    [Header("Vida")]
    public float vidaMaxima = 100f;
    public float vidaActual = 100f;

    [Header("Daño por caidas")]
    public float alturaMinimaDanio = 5f;
    public float danioPorMetro = 15f;

    [Header("Texto de vida")]
    public TMP_Text textoVida;

    private Rigidbody rb;
    private float alturaInicioCaida;
    private bool cayendo = false;
    private bool estaMuerta = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        vidaActual = vidaMaxima;
        ActualizarTexto();
    }

    void Update()
    {
        if (estaMuerta || rb == null)
            return;

        // Detectar cuando la hormiga empieza a caer
        if (rb.linearVelocity.y < -0.5f && !cayendo)
        {
            alturaInicioCaida = transform.position.y;
            cayendo = true;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (estaMuerta || !cayendo)
            return;

        // Comprobar que ha aterrizado sobre una superficie
        bool haAterrizado = false;

        foreach (ContactPoint contacto in collision.contacts)
        {
            if (contacto.normal.y > 0.5f)
            {
                haAterrizado = true;
                break;
            }
        }

        if (!haAterrizado)
            return;

        float distanciaCaida =
            alturaInicioCaida - transform.position.y;

        if (distanciaCaida > alturaMinimaDanio)
        {
            float danio =
                (distanciaCaida - alturaMinimaDanio)
                * danioPorMetro;

            RecibirDanio(danio);
        }

        cayendo = false;

        Debug.Log("Distancia de caída: " + distanciaCaida);
    }

    public void RecibirDanio(float cantidad)
    {
        if (estaMuerta)
            return;

        vidaActual -= cantidad;
        vidaActual = Mathf.Max(0, vidaActual);

        ActualizarTexto();

        Debug.Log("Vida restante: " + vidaActual);

        if (vidaActual <= 0)
        {
            Morir();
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


    void ActualizarTexto()
    {
        if (textoVida != null)
        {
            textoVida.text =
                "Vida: " + vidaActual.ToString("F0")
                + " / " + vidaMaxima;
        }
    }
}
