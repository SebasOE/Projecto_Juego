using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Reparte matas de hierba por encima del terreno al empezar la partida.
// Las dibuja con GPU Instancing: miles de matas cuestan casi lo mismo que una,
// y el modelo del mapa no gana ni un vertice.
public class HierbaInstanciada : MonoBehaviour
{
    [Header("Donde poner la hierba")]
    public Collider suelo; // arrastra aqui el Plano (necesita su Mesh Collider)
    public int cantidad = 30000; // numero de matas
    [Range(0f, 1f)]
    public float inclinacionMaxima = 0.6f; // no pone hierba en paredes muy empinadas

    [Header("Forma de cada mata")]
    public float alturaMin = 2f;
    public float alturaMax = 5f;
    public float anchura = 0.5f; // ancho de cada hoja en la base
    public int hojasPorMata = 3;
    public float caida = 0.35f; // cuanto se doblan las puntas hacia fuera

    [Header("Aspecto")]
    public Material material; // material verde con "Enable GPU Instancing" activado
    public bool proyectarSombras = false;

    private Mesh mata;
    private List<Matrix4x4[]> grupos = new List<Matrix4x4[]>();
    private RenderParams parametros;

    void Start()
    {
        if (suelo == null || material == null)
        {
            Debug.LogWarning("HierbaInstanciada: falta asignar el suelo o el material.");
            enabled = false;
            return;
        }

        mata = CrearMata();
        ColocarMatas();

        parametros = new RenderParams(material);
        parametros.shadowCastingMode = proyectarSombras ? ShadowCastingMode.On : ShadowCastingMode.Off;
        parametros.receiveShadows = true;

        Bounds limites = suelo.bounds;
        limites.Expand(alturaMax * 2f);
        parametros.worldBounds = limites;
    }

    void Update()
    {
        foreach (Matrix4x4[] grupo in grupos)
            Graphics.RenderMeshInstanced(parametros, mata, 0, grupo);
    }

    // Una mata = varias hojas finas (triangulos) en abanico
    Mesh CrearMata()
    {
        List<Vector3> vertices = new List<Vector3>();
        List<int> triangulos = new List<int>();

        for (int i = 0; i < hojasPorMata; i++)
        {
            float angulo = (i * 180f / hojasPorMata + Random.Range(-20f, 20f)) * Mathf.Deg2Rad;
            Vector3 lado = new Vector3(Mathf.Cos(angulo), 0f, Mathf.Sin(angulo));
            Vector3 fuera = new Vector3(-lado.z, 0f, lado.x) * (i % 2 == 0 ? 1f : -1f);

            float alto = Random.Range(0.7f, 1f); // la altura real la da la escala
            float mitad = anchura * 0.5f;

            int inicio = vertices.Count;
            vertices.Add(-lado * mitad); // base izquierda
            vertices.Add(lado * mitad); // base derecha
            vertices.Add(fuera * caida * alto + Vector3.up * alto); // punta

            triangulos.Add(inicio);
            triangulos.Add(inicio + 2);
            triangulos.Add(inicio + 1);
        }

        Mesh malla = new Mesh();
        malla.name = "MataHierba";
        malla.SetVertices(vertices);
        malla.SetTriangles(triangulos, 0);

        // Todas las normales hacia arriba: la hierba se ilumina como el suelo y no se ve a rayas
        Vector3[] normales = new Vector3[vertices.Count];
        for (int i = 0; i < normales.Length; i++)
            normales[i] = Vector3.up;
        malla.normals = normales;
        malla.RecalculateBounds();
        return malla;
    }

    void ColocarMatas()
    {
        Bounds limites = suelo.bounds;
        List<Matrix4x4> todas = new List<Matrix4x4>();
        int intentos = 0;

        while (todas.Count < cantidad && intentos < cantidad * 4)
        {
            intentos++;

            float x = Random.Range(limites.min.x, limites.max.x);
            float z = Random.Range(limites.min.z, limites.max.z);
            Ray rayo = new Ray(new Vector3(x, limites.max.y + 10f, z), Vector3.down);

            // Solo mira el suelo, asi no pone hierba encima de otros objetos
            if (!suelo.Raycast(rayo, out RaycastHit golpe, limites.size.y + 20f))
                continue;

            if (golpe.normal.y < inclinacionMaxima)
                continue;

            Quaternion giro = Quaternion.FromToRotation(Vector3.up, golpe.normal) *
            Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            float altura = Random.Range(alturaMin, alturaMax);
            Vector3 escala = new Vector3(1f, altura, 1f);

            todas.Add(Matrix4x4.TRS(golpe.point, giro, escala));
        }

        // Unity dibuja como mucho unas 1000 copias por llamada: se separan en grupos
        for (int i = 0; i < todas.Count; i += 1000)
        {
            int n = Mathf.Min(1000, todas.Count - i);
            grupos.Add(todas.GetRange(i, n).ToArray());
        }

        Debug.Log("Hierba colocada: " + todas.Count + " matas");
    }
}