using UnityEngine;

public class GeneradorMigajas : MonoBehaviour
{
    [Header("Configuración")]
    public GameObject prefabMigaja;
    public Collider zonaSpawn;
    public int cantidadMigajas = 300;
    public float alturaMigaja = 0.55f;
    public float tamañoMigaja = 1.5f;
    public float alturaMinima = -100f;

    void Start()
    {
        GenerarMigajas();
    }

    void GenerarMigajas()
    {
        if (prefabMigaja == null || zonaSpawn == null)
        {
            Debug.LogError("Falta asignar el prefab o la zona de aparición.");
            return;
        }

        Bounds limites = zonaSpawn.bounds;

        int generadas = 0;
        int intentos = 0;
        int maxIntentos = cantidadMigajas * 30;

        while (generadas < cantidadMigajas &&
               intentos < maxIntentos)
        {
            intentos++;

            float x = Random.Range(limites.min.x, limites.max.x);
            float z = Random.Range(limites.min.z, limites.max.z);

            Vector3 origen = new Vector3(
                x,
                limites.max.y + 50f,
                z
            );

            Ray rayo = new Ray(origen, Vector3.down);

            if (zonaSpawn.Raycast(rayo, out RaycastHit impacto, 1000f))
            {
                if (impacto.point.y < alturaMinima)
                    continue;

                Vector3 posicion = impacto.point + Vector3.up * alturaMigaja;

                GameObject migaja = Instantiate(prefabMigaja, posicion, Quaternion.identity);

                migaja.transform.localScale *= tamañoMigaja;

                generadas++;
            }
        }

        Debug.Log("Migajas generadas: " + generadas + " de " + cantidadMigajas);
    }
}