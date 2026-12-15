using UnityEngine;
using TMPro;

public class ShopUI : MonoBehaviour
{
    [Header("Panel")]
    public GameObject panelTienda;

    [Header("Textos")]
    public TMP_Text textoMigajas;
    public TMP_Text textoDinero;
    public TMP_Text textoPrecioCaminar;
    public TMP_Text textoPrecioAlmacenamiento;

    [Header("Mochila")]
    public int migajas = 0;
    public int capacidadMaxima = 20;

    [Header("Dinero")]
    public float dinero = 20f;
    public float valorMigaja = 1f;

    public int migajasTotales = 0;
    public float dineroTotal = 0f;

    [Header("Mejora caminar")]
    public int precioCaminar = 100;
    public int aumentoPrecioCaminar = 50;

    [Header("Mejora almacenamiento")]
    public int precioAlmacenamiento = 20;
    public int aumentoPrecioAlmacenamiento = 20;
    public int aumentoCapacidad = 5;

    private PlayerMovement jugador;
    private bool tiendaAbierta = false;

    public bool TiendaAbierta
    {
        get { return tiendaAbierta; }
    }

    void Start()
    {
        jugador = FindFirstObjectByType<PlayerMovement>();

        if (panelTienda != null)
            panelTienda.SetActive(false);

        tiendaAbierta = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        ActualizarTextos();
    }

    void Update()
    {
        if (tiendaAbierta)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    // RECOGER MIGAJAS
    public bool AgregarMigaja()
    {
        if (migajas >= capacidadMaxima)
        {
            Debug.Log("¡Mochila llena!");
            return false;
        }

        migajas++;
        ActualizarTextos();

        return true;
    }

    // DEPOSITAR MIGAJAS
    public void DepositarMigajas()
    {
        if (migajas <= 0)
        {
            Debug.Log("No tienes migajas para depositar.");
            return;
        }

        float ganancias = migajas * valorMigaja;

        dinero += ganancias;
        dineroTotal += ganancias;
        migajasTotales += migajas;
        migajas = 0;

        ActualizarTextos();

        Debug.Log("Dinero conseguido: " + ganancias);
    }

    // ABRIR TIENDA
    public void AbrirTienda()
    {
        tiendaAbierta = true;

        if (panelTienda != null)
            panelTienda.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        ActualizarTextos();
    }

    // CERRAR TIENDA
    public void CerrarTienda()
    {
        tiendaAbierta = false;

        if (panelTienda != null)
            panelTienda.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Debug.Log("Tienda cerrada.");
    }

    // COMPRAR CAMINAR
    public void ComprarCaminar()
    {
        if (!tiendaAbierta) return;

        if (dinero < precioCaminar)
        {
            Debug.Log("No tienes suficiente dinero.");
            return;
        }

        if (jugador == null)
            jugador = FindFirstObjectByType<PlayerMovement>();

        if (jugador == null)
        {
            Debug.LogError("No se encuentra PlayerMovement.");
            return;
        }

        dinero -= precioCaminar;

        jugador.currentSpeed *= 1.011f;

        precioCaminar += aumentoPrecioCaminar;

        ActualizarTextos();

        Debug.Log("¡Velocidad mejorada!");
    }

    // COMPRAR ALMACENAMIENTO
    public void ComprarAlmacenamiento()
    {
        if (!tiendaAbierta) return;

        if (dinero < precioAlmacenamiento)
        {
            Debug.Log("No tienes suficiente dinero.");
            return;
        }

        dinero -= precioAlmacenamiento;

        capacidadMaxima += aumentoCapacidad;

        precioAlmacenamiento += aumentoPrecioAlmacenamiento;

        ActualizarTextos();

        Debug.Log("¡Almacenamiento mejorado!");
        Debug.Log("Dinero restante: " + dinero);
        Debug.Log("Nueva capacidad: " + capacidadMaxima);
    }

    // ACTUALIZAR TEXTOS
    void ActualizarTextos()
    {
        if (textoMigajas != null)
        {
            textoMigajas.text =
                migajas + " / " + capacidadMaxima;
        }

        if (textoDinero != null)
        {
            textoDinero.text =
                dinero.ToString("F0");
        }

        if (textoPrecioCaminar != null)
        {
            textoPrecioCaminar.text =
                precioCaminar.ToString();
        }

        if (textoPrecioAlmacenamiento != null)
        {
            textoPrecioAlmacenamiento.text =
                precioAlmacenamiento.ToString();
        }
    }
}