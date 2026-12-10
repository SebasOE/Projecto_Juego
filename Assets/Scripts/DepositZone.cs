
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class DepositZone : MonoBehaviour
{
    private HashSet<Collider> collidersHormiga =
        new HashSet<Collider>();

    private ShopUI tienda;

    private bool hormigaCerca =>
        collidersHormiga.Count > 0;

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
        {
            collidersHormiga.Add(other);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (EsHormiga(other))
        {
            collidersHormiga.Remove(other);

            if (!hormigaCerca && tienda != null)
            {
                tienda.CerrarTienda();
            }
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
                new Rect(
                    Screen.width / 2 - 130,
                    Screen.height - 130,
                    350,
                    30
                ),
                "E - Depositar migajas y abrir tienda"
            );
        }
    }
}
