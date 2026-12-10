
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class AntHealth : MonoBehaviour
{
    [Header("Vida")]
    public int vidaMaxima = 100;
    public int vidaActual = 100;

    private bool muerta = false;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        vidaActual = vidaMaxima;
    }

    void OnTriggerEnter(Collider other)
    {
        if (muerta)
            return;

        if (other.CompareTag("DeathZone"))
            Morir();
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
        if (muerta)
            return;

        muerta = true;

        Debug.Log("¡La hormiga ha muerto!");

        PlayerMovement movimiento =
            GetComponent<PlayerMovement>();

        if (movimiento != null)
            movimiento.enabled = false;

        rb.linearVelocity = Vector3.zero;
    }
}
   