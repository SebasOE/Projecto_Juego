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

    private bool reponerEnCooperativo;
    private float siguienteReposicion;

    void Start()
    {
        if (prefabMigaja == null || zonaSpawn == null)
        {
            Debug.LogError("Falta asignar el prefab o la zona de aparición.");
            enabled = false;
            return;
        }

        reponerEnCooperativo = gameObject.scene.name == PlayerMovement.EscenaCooperativa && ModoJuego.cooperativo;
        int generadas = GenerarMigajas(cantidadMigajas);
        Debug.Log("Migajas generadas: " + generadas + " de " + cantidadMigajas);
    }

    void Update()
    {
        if (!reponerEnCooperativo || Time.time < siguienteReposicion)
            return;

        siguienteReposicion = Time.time + 3f;
        int faltan = cantidadMigajas - EventCrumb.CantidadActivas;
        if (faltan > 0)
            GenerarMigajas(Mathf.Min(faltan, 24));
    }

    private int GenerarMigajas(int cantidad)
    {
        Bounds limites = zonaSpawn.bounds;
        int generadas = 0;
        for (int intento = 0; generadas < cantidad && intento < cantidad * 30; intento++)
        {
            float x = Random.Range(limites.min.x, limites.max.x);
            float z = Random.Range(limites.min.z, limites.max.z);
            var origen = new Vector3(x, limites.max.y + 50f, z);
            if (!zonaSpawn.Raycast(new Ray(origen, Vector3.down), out RaycastHit impacto, 1000f) ||
                impacto.point.y < alturaMinima || (reponerEnCooperativo && impacto.normal.y < 0.6f))
                continue;

            Vector3 posicion = impacto.point + Vector3.up * alturaMigaja;
            GameObject migaja = Instantiate(prefabMigaja, posicion, Quaternion.identity);
            migaja.transform.localScale *= tamañoMigaja;
            generadas++;
        }
        return generadas;
    }
}
