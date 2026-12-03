
using UnityEngine;

public class AntHealth : MonoBehaviour
{
    [Header("Vida")]
    public int vidaMaxima = 100;
    public int vidaActual = 100;

    [Header("Caidas")]
    public float alturaCaidaMortal = 8f;

    private float alturaInicialCaida;
    private bool cayendo = false;
    private bool muerta = false;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        vidaActual = vidaMaxima;
    }

    void Update()
    {
        if (muerta || rb == null)
            return;

        if (rb.linearVelocity.y < -0.5f && !cayendo)
        {
            alturaInicialCaida = transform.position.y;
            cayendo = true;
        }

        if (cayendo && rb.linearVelocity.y >= 0f)
        {
            // Evita comprobar la caída mientras sigue en el aire.
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (muerta || !cayendo)
            return;

        float distanciaCaida =
            alturaInicialCaida - transform.position.y;

        if (distanciaCaida >= alturaCaidaMortal)
        {
            Morir();
        }

        cayendo = false;
    }

    public void RecibirDanio(int cantidad)
    {
        if (muerta)
            return;

        vidaActual -= cantidad;

        if (vidaActual <= 0)
            Morir();
    }

    void Morir()
    {
        muerta = true;

        Debug.Log("¡La hormiga ha muerto!");

        // Desactivar el movimiento
        PlayerMovement movimiento =
            GetComponent<PlayerMovement>();

        if (movimiento != null)
            movimiento.enabled = false;

        rb.linearVelocity = Vector3.zero;
    }
}
