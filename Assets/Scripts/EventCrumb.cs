using System.Collections.Generic;
using UnityEngine;

public class EventCrumb : MonoBehaviour
{
    [Header("Distancia de recogida")]
    public float distanciaRecogida = 5f;

    private static readonly HashSet<EventCrumb> migasActivas = new HashSet<EventCrumb>();
    internal static int CantidadActivas => migasActivas.Count;

    void OnEnable()
    {
        migasActivas.Add(this);
    }

    void OnDisable()
    {
        migasActivas.Remove(this);
    }

    internal static EventCrumb BuscarCercana(Vector3 posicion)
    {
        EventCrumb cercana = null;
        float menorDistancia = float.PositiveInfinity;
        foreach (EventCrumb miga in migasActivas)
        {
            float distancia = (miga.transform.position - posicion).sqrMagnitude;
            if (miga.distanciaRecogida < 0f || distancia > miga.distanciaRecogida * miga.distanciaRecogida ||
                distancia >= menorDistancia)
                continue;

            cercana = miga;
            menorDistancia = distancia;
        }
        return cercana;
    }

    internal bool Recoger(ShopUI tienda)
    {
        if (tienda == null || !migasActivas.Contains(this) || !tienda.AgregarMigaja())
            return false;

        // Destroy se aplica al final del frame. Retirar la miga ahora evita que J2 la cuente otra vez.
        migasActivas.Remove(this);
        Destroy(gameObject);
        return true;
    }
}
