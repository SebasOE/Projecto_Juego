
using UnityEngine;
using TMPro;

public class ShopUI : MonoBehaviour
{
    [Header("Panel de la tienda")]
    public GameObject panelTienda;

    [Header("Textos")]
    public TMP_Text textoMigajas;
    public TMP_Text textoDinero;
    public TMP_Text textoPrecioCaminar;
    public TMP_Text textoPrecioAlmacenamiento;

    [Header("Migajas")]
    public int migajas = 0;
    public int capacidadMaxima = 20;

    [Header("Dinero")]
    public float dinero = 0f;
    public float valorMigaja = 1f;

    [Header("Precio caminar")]
    public int precioCaminar = 100;
    public int aumentoPrecioCaminar = 50;

    [Header("Precio almacenamiento")]
    public int precioAlmacenamiento = 20;
    public int aumentoPrecioAlmacenamiento = 20;
    public int aumentoCapacidad = 5;

    private PlayerMovement jugador;
    private bool tiendaAbierta = false;

    void Start()
    {
        jugador = FindFirstObjectByType<PlayerMovement>();

        if (panelTienda != null)
            panelTienda.SetActive(false);

        ActualizarTextos();
    }

    public bool AgregarMigaja()
    {
        if (migajas >= capacidadMaxima)
        {
            Debug.Log("¡Almacenamiento lleno!");
            return false;
        }

        migajas++;
        ActualizarTextos();
        return true;
    }

    public void DepositarMigajas()
    {
        if (migajas <= 0)
        {
            Debug.Log("No tienes migajas para depositar.");
            return;
        }

        float ganancias = migajas * valorMigaja;

        dinero += ganancias;
        migajas = 0;

        ActualizarTextos();

        Debug.Log("Migajas vendidas. Ganaste " + ganancias + " monedas.");
    }

    public void AbrirTienda()
    {
        if (tiendaAbierta)
            return;

        tiendaAbierta = true;

        if (panelTienda != null)
            panelTienda.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        ActualizarTextos();
    }

    public void CerrarTienda()
    {
        if (!tiendaAbierta)
            return;

        tiendaAbierta = false;

        if (panelTienda != null)
            panelTienda.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void ComprarCaminar()
    {
        if (!tiendaAbierta)
            return;

        if (dinero < precioCaminar)
        {
            Debug.Log("No tienes suficiente dinero.");
            return;
        }

        if (jugador == null)
            jugador = FindFirstObjectByType<PlayerMovement>();

        if (jugador == null)
            return;

        dinero -= precioCaminar;
        jugador.currentSpeed *= 1.011f;
        precioCaminar += aumentoPrecioCaminar;

        ActualizarTextos();

        Debug.Log("¡Velocidad mejorada!");
    }

    public void ComprarAlmacenamiento()
    {
        if (!tiendaAbierta)
            return;

        if (dinero < precioAlmacenamiento)
        {
            Debug.Log("No tienes suficiente dinero.");
            return;
        }

        dinero -= precioAlmacenamiento;
        capacidadMaxima += aumentoCapacidad;
        precioAlmacenamiento += aumentoPrecioAlmacenamiento;

        ActualizarTextos();

        Debug.Log("¡Almacenamiento mejorado! Nueva capacidad: " + capacidadMaxima);
    }

    private void ActualizarTextos()
    {
        if (textoMigajas != null)
            textoMigajas.text = "Migajas: " + migajas + " / " + capacidadMaxima;

        if (textoDinero != null)
            textoDinero.text = "Dinero: " + dinero.ToString("F0");

        if (textoPrecioCaminar != null)
            textoPrecioCaminar.text =
                "Mejorar caminar: " + precioCaminar + " monedas";

        if (textoPrecioAlmacenamiento != null)
            textoPrecioAlmacenamiento.text =
                "Mejorar almacenamiento: " + precioAlmacenamiento + " monedas";
    }
}
