using UnityEngine;
using UnityEngine.EventSystems;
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

    private bool tiendaAbierta;
    private int frameApertura;
    private EventSystem eventosTienda;
    private bool navegacionAnterior;

    public bool TiendaAbierta => tiendaAbierta;

    void Start()
    {
        if (gameObject.scene.name == PlayerMovement.EscenaCooperativa && ModoJuego.cooperativo)
            migajasObjetivo = 2500;
        if (panelTienda != null)
            panelTienda.SetActive(false);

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

    public bool AgregarMigaja()
    {
        if (migajas >= capacidadMaxima || migajasRecogidas >= migajasObjetivo)
            return false;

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

    internal void InteractuarEnDeposito()
    {
        if (!tiendaAbierta)
        {
            AbrirTienda();
        }
        else if (frameApertura != Time.frameCount)
        {
            DepositarMigajas();
            CerrarTienda();
        }
    }

    public void AbrirTienda()
    {
        if (tiendaAbierta)
            return;

        tiendaAbierta = true;
        frameApertura = Time.frameCount;
        if (gameObject.scene.name == PlayerMovement.EscenaCooperativa && ModoJuego.cooperativo)
        {
            eventosTienda = EventSystem.current;
            if (eventosTienda != null)
            {
                navegacionAnterior = eventosTienda.sendNavigationEvents;
                eventosTienda.sendNavigationEvents = false;
                eventosTienda.SetSelectedGameObject(null);
            }
        }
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
        if (eventosTienda != null)
        {
            eventosTienda.SetSelectedGameObject(null);
            eventosTienda.sendNavigationEvents = navegacionAnterior;
            eventosTienda = null;
        }
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public int PrecioConDescuento(int precio)
    {
        return Mathf.RoundToInt(precio * (1f - descuentoPorNivel * nivelRegateo));
    }

    public void ComprarCaminar()
    {
        if (!tiendaAbierta) return;
        int precio = PrecioConDescuento(precioCaminar);
        if (dinero < precio) return;

        PlayerMovement[] jugadores = FindObjectsByType<PlayerMovement>(FindObjectsSortMode.None);
        if (jugadores.Length == 0) return;

        dinero -= precio;
        foreach (PlayerMovement jugador in jugadores)
            jugador.currentSpeed += aumentoVelocidad;
        precioCaminar += aumentoPrecioCaminar;
        ActualizarTextos();
    }

    public void ComprarAlmacenamiento()
    {
        if (!tiendaAbierta) return;
        int precio = PrecioConDescuento(precioAlmacenamiento);
        if (dinero < precio) return;

        dinero -= precio;
        capacidadMaxima += aumentoCapacidad;
        precioAlmacenamiento += aumentoPrecioAlmacenamiento;
        ActualizarTextos();
    }

    public void ComprarMigasSabrosas()
    {
        if (!tiendaAbierta) return;
        int precio = PrecioConDescuento(precioMigasSabrosas);
        if (dinero < precio) return;

        dinero -= precio;
        valorMigaja += aumentoValorMigaja;
        precioMigasSabrosas += aumentoPrecioMigasSabrosas;
        ActualizarTextos();
    }

    public void ComprarRegateo()
    {
        if (!tiendaAbierta || nivelRegateo >= nivelMaximoRegateo || dinero < precioRegateo) return;

        dinero -= precioRegateo;
        nivelRegateo++;
        precioRegateo += aumentoPrecioRegateo;
        ActualizarTextos();
    }

    private void ActualizarTextos()
    {
        if (textoMigajas != null)
            textoMigajas.text = migajas + " / " + capacidadMaxima;
        if (textoDinero != null)
            textoDinero.text = dinero.ToString("F0");
        if (textoPrecioCaminar != null)
            textoPrecioCaminar.text = PrecioConDescuento(precioCaminar).ToString();
        if (textoPrecioAlmacenamiento != null)
            textoPrecioAlmacenamiento.text = PrecioConDescuento(precioAlmacenamiento).ToString();
        if (textoPrecioMigasSabrosas != null)
            textoPrecioMigasSabrosas.text = PrecioConDescuento(precioMigasSabrosas).ToString();
        if (textoPrecioRegateo != null)
            textoPrecioRegateo.text = nivelRegateo >= nivelMaximoRegateo ? "MAX" : precioRegateo.ToString();
        if (textoObjetivo != null)
            textoObjetivo.text = migajasRecogidas + " / " + migajasObjetivo;
    }
}
