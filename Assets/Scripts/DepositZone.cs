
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

    private void OnGUI()
    {
        if (hormigaCerca)
        {
            GUI.Label(
                new Rect(Screen.width / 2 - 140, Screen.height - 130, 350, 30),
                "E - Depositar migajas y abrir tienda"
            );
        }
    }
}
