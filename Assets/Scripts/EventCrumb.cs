
using UnityEngine;
using UnityEngine.InputSystem;

public class EventCrumb : MonoBehaviour
{
    private bool hormigaCerca = false;
    private ShopUI tienda;

    void Start()
    {
        tienda = FindFirstObjectByType<ShopUI>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") ||
            other.transform.root.CompareTag("Player"))
        {
            hormigaCerca = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") ||
            other.transform.root.CompareTag("Player"))
        {
            hormigaCerca = false;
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
                bool recogida = tienda.AgregarMigaja();

                if (recogida)
                {
                    Debug.Log("¡Migaja recogida!");
                    Destroy(gameObject);
                }
            }
        }
    }

    private void OnGUI()
    {
        if (hormigaCerca)
        {
            GUI.Label(
                new Rect(Screen.width / 2 - 70,
                Screen.height - 100, 200, 30),
                "E para recoger"
            );
        }
    }
}
