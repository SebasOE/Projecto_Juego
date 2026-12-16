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
    public TMP_Text textoPrecioMigasSabrosas;
    public TMP_Text textoPrecioRegateo;
    public TMP_Text textoObjetivo;

    [Header("Mochila")]
    public int migajas = 0;
    public int capacidadMaxima = 20;
    public int migajasRecogidas = 0;
    public int migajasObjetivo = 1000;

    [Header("Dinero")]
    public float dinero = 0f;
    public float valorMigaja = 1f;

    public int migajasTotales = 0;
    public float dineroTotal = 0f;

    [Header("Mejora caminar")]
    public int precioCaminar = 30;
    public int aumentoPrecioCaminar = 20;
    public float aumentoVelocidad = 1f;

    [Header("Mejora almacenamiento")]
    public int precioAlmacenamiento = 25;
    public int aumentoPrecioAlmacenamiento = 15;
    public int aumentoCapacidad = 5;

    [Header("Mejora migas sabrosas")]
    public int precioMigasSabrosas = 50;
    public int aumentoPrecioMigasSabrosas = 35;
    public float aumentoValorMigaja = 1f;

    [Header("Mejora regateo")]
    public int precioRegateo = 60;
    public int aumentoPrecioRegateo = 40;
    public int nivelRegateo = 0;
    public int nivelMaximoRegateo = 3;
    public float descuentoPorNivel = 0.1f;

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
        migajasRecogidas++;
        ActualizarTextos();

        if (migajasRecogidas >= migajasObjetivo)
        {
            VictoriaUI victoria = FindFirstObjectByType<VictoriaUI>();

            if (victoria != null)
                victoria.MostrarVictoria();
        }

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

    public int PrecioConDescuento(int precio)
    {
        return Mathf.RoundToInt(precio * (1f - descuentoPorNivel * nivelRegateo));
    }

    // COMPRAR CAMINAR
    public void ComprarCaminar()
    {
        if (!tiendaAbierta) return;

        int precio = PrecioConDescuento(precioCaminar);

        if (dinero < precio)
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

        dinero -= precio;

        jugador.currentSpeed += aumentoVelocidad;

        precioCaminar += aumentoPrecioCaminar;

        ActualizarTextos();

        Debug.Log("¡Velocidad mejorada!");
    }

    // COMPRAR ALMACENAMIENTO
    public void ComprarAlmacenamiento()
    {
        if (!tiendaAbierta) return;

        int precio = PrecioConDescuento(precioAlmacenamiento);

        if (dinero < precio)
        {
            Debug.Log("No tienes suficiente dinero.");
            return;
        }

        dinero -= precio;

        capacidadMaxima += aumentoCapacidad;

        precioAlmacenamiento += aumentoPrecioAlmacenamiento;

        ActualizarTextos();

        Debug.Log("¡Almacenamiento mejorado!");
        Debug.Log("Dinero restante: " + dinero);
        Debug.Log("Nueva capacidad: " + capacidadMaxima);
    }

    public void ComprarMigasSabrosas()
    {
        if (!tiendaAbierta) return;

        int precio = PrecioConDescuento(precioMigasSabrosas);

        if (dinero < precio)
        {
            Debug.Log("No tienes suficiente dinero.");
            return;
        }

        dinero -= precio;

        valorMigaja += aumentoValorMigaja;

        precioMigasSabrosas += aumentoPrecioMigasSabrosas;

        ActualizarTextos();
    }

    public void ComprarRegateo()
    {
        if (!tiendaAbierta) return;

        if (nivelRegateo >= nivelMaximoRegateo) return;

        if (dinero < precioRegateo)
        {
            Debug.Log("No tienes suficiente dinero.");
            return;
        }

        dinero -= precioRegateo;

        nivelRegateo++;

        precioRegateo += aumentoPrecioRegateo;

        ActualizarTextos();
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
            PrecioConDescuento(precioCaminar).ToString();
        }

        if (textoPrecioAlmacenamiento != null)
        {
            textoPrecioAlmacenamiento.text =
            PrecioConDescuento(precioAlmacenamiento).ToString();
        }

        if (textoPrecioMigasSabrosas != null)
        {
            textoPrecioMigasSabrosas.text =
            PrecioConDescuento(precioMigasSabrosas).ToString();
        }

        if (textoPrecioRegateo != null)
        {
            if (nivelRegateo >= nivelMaximoRegateo)
                textoPrecioRegateo.text = "MAX";
            else
                textoPrecioRegateo.text = precioRegateo.ToString();
        }

        if (textoObjetivo != null)
        {
            textoObjetivo.text =
                migajasRecogidas + " / " + migajasObjetivo;
        }
    }
}