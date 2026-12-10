
using UnityEngine;
using UnityEngine.InputSystem;

public class EventCrumb : MonoBehaviour
{
    [Header("Distancia de recogida")]
    public float distanciaRecogida = 5f;

    private ShopUI tienda;
    private static int ultimoFrameRecogida = -1;

    private static PlayerMovement jugador;

    void Start()
    {
        tienda = FindFirstObjectByType<ShopUI>();

        if (jugador == null)
            jugador = FindFirstObjectByType<PlayerMovement>();
    }

    void Update()
    {
        if (jugador == null)
        {
            jugador = FindFirstObjectByType<PlayerMovement>();
            return;
        }

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (ultimoFrameRecogida == Time.frameCount)
                return;

            // Comprobar la distancia real
            float distancia = Vector3.Distance(
                jugador.transform.position,
                transform.position
            );

            if (distancia <= distanciaRecogida)
            {
                ultimoFrameRecogida = Time.frameCount;
                Recoger();
            }
        }
    }

    void Recoger()
    {
        if (tienda == null)
            tienda = FindFirstObjectByType<ShopUI>();

        if (tienda == null)
            return;

        bool recogida = tienda.AgregarMigaja();

        if (recogida)
        {
            Debug.Log("¡Migaja recogida!");
            Destroy(gameObject);
        }
        else
        {
            Debug.Log("¡Almacenamiento lleno!");
        }
    }

    private void OnGUI()
{
    if (jugador == null)
        return;

    float distancia = Vector3.Distance(
        jugador.transform.position,
        transform.position
    );

    if (distancia <= distanciaRecogida)
    {
        GUIStyle estilo = new GUIStyle();

        estilo.fontSize = 28;
        estilo.fontStyle = FontStyle.Bold;
        estilo.normal.textColor = Color.white;
        estilo.alignment = TextAnchor.MiddleCenter;

        GUI.Label(
            new Rect(
                Screen.width / 2 - 150,
                Screen.height - 120,
                300,
                50
            ),
            "E PARA RECOGER",
            estilo
        );
    }
}
}
