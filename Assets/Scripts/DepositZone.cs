
using UnityEngine;
using UnityEngine.InputSystem;

public class DepositZone : MonoBehaviour
{
    private bool hormigaCerca = false;
    private ShopUI tienda;

    void Start()
    {
        tienda = FindFirstObjectByType<ShopUI>();
    }

    private bool EsHormiga(Collider other)
    {
        return other.CompareTag("Player") ||
               other.transform.root.CompareTag("Player");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (EsHormiga(other))
            hormigaCerca = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (EsHormiga(other))
        {
            hormigaCerca = false;

            if (tienda != null)
                tienda.CerrarTienda();
        }
    }

    void Update()
    {
        if (!hormigaCerca || Keyboard.current == null)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (tienda == null)
                tienda = FindFirstObjectByType<ShopUI>();

            if (tienda != null)
            {
                tienda.DepositarMigajas();
                tienda.AbrirTienda();
            }
        }
    }

  
void OnGUI()
{
    if (hormigaCerca)
    {
        GUIStyle estilo = new GUIStyle();

        estilo.fontSize = 28;
        estilo.fontStyle = FontStyle.Bold;
        estilo.normal.textColor = Color.white;
        estilo.alignment = TextAnchor.MiddleCenter;

        GUI.Label(
            new Rect(
                Screen.width / 2 - 250,
                Screen.height - 140,
                500,
                60
            ),
            "E - DEPOSITAR MIGAJAS Y ABRIR TIENDA",
            estilo
        );
    }
}

}
