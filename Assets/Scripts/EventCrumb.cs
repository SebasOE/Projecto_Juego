
using UnityEngine;
using UnityEngine.InputSystem;

public class EventCrumb : MonoBehaviour
{
    private bool hormigaCerca = false;

    private void OnTriggerEnter(Collider other)
    {
        if (EsHormiga(other))
        {
            hormigaCerca = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (EsHormiga(other))
        {
            hormigaCerca = false;
        }
    }

    private bool EsHormiga(Collider other)
    {
        return other.CompareTag("Player") ||
               other.transform.root.CompareTag("Player");
    }

    private void Update()
    {
        if (hormigaCerca &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            ShopUI tienda = FindFirstObjectByType<ShopUI>();

            if (tienda == null)
            {
                Debug.LogError("No se encuentra ShopUI.");
                return;
            }

            if (tienda.AgregarMigaja())
            {
                Debug.Log("¡Migaja recogida!");
                Destroy(gameObject);
            }
        }
    }

    private void OnGUI()
    {
        if (hormigaCerca)
        {
            GUI.Label(
                new Rect(Screen.width / 2 - 100, Screen.height - 100, 250, 30),
                "E para recoger"
            );
        }
    }
}
