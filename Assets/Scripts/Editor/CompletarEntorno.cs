using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class CompletarEntorno
{
    private const string RutaModelo = "Assets/Modelos_3d/PinchosFosa.asset";
    private const string NombreGrupo = "Limites del mapa y fosa";
    private const string NombrePinchos = "Pinchos de la fosa";
    private const float GrosorPared = 5f;
    private const float AlturaInferior = -95f;
    private const float AlturaSuperior = 75f;
    private static readonly Vector3 CentroFosa = new Vector3(-78f, -72.55f, 49.5f);
    private static readonly string[] NombresMaterial = { "Madera oscura", "Madera veteada", "Puntas talladas" };

    // Contorno exterior de escenario_final/Plano, medido en coordenadas de SampleScene.
    private static readonly Vector2[] Contorno =
    {
        new(-362.02f, -299.77f), new(202.61f, -299.77f), new(202.61f, -285.21f),
        new(209.55f, -287.49f), new(222.01f, -274.48f), new(237.05f, -266.52f),
        new(261.53f, -264.87f), new(308.65f, -282.43f), new(349.17f, -316.45f),
        new(386.77f, -336.49f), new(450.47f, -356.28f), new(507.92f, -358.37f),
        new(595.55f, -331.85f), new(648.23f, -303.78f), new(710.78f, -278.92f),
        new(741.02f, -263.14f), new(788.76f, -224.03f), new(812.10f, -195.74f),
        new(834.68f, -153.92f), new(848.43f, -106.80f), new(851.56f, -76.98f),
        new(852.97f, 123.55f), new(844.31f, 172.45f), new(825.51f, 216.96f),
        new(805.34f, 248.67f), new(781.26f, 275.97f), new(732.50f, 313.01f),
        new(648.64f, 354.25f), new(597.33f, 385.79f), new(581.61f, 391.67f),
        new(516.75f, 404.72f), new(492.19f, 407.28f), new(467.60f, 405.14f),
        new(419.29f, 393.39f), new(356.87f, 368.30f), new(335.37f, 353.60f),
        new(302.27f, 324.09f), new(278.85f, 314.76f), new(262.55f, 312.35f),
        new(246.25f, 314.83f), new(231.09f, 322.45f), new(202.61f, 351.85f),
        new(201.98f, 393.44f), new(-362.02f, 393.93f)
    };

    [MenuItem("Tools/Entorno/Crear paredes y pinchos")]
    private static void Crear()
    {
        var escena = EditorSceneManager.GetActiveScene();
        if (EditorApplication.isPlayingOrWillChangePlaymode || escena.path != "Assets/Scenes/SampleScene.unity")
        {
            Debug.LogWarning("Abre SampleScene en modo de edicion para colocar el entorno.");
            return;
        }

        GeneradorMigajas generador = UnityEngine.Object.FindFirstObjectByType<GeneradorMigajas>();
        Collider suelo = generador != null ? generador.zonaSpawn : null;
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        PhysicsMaterial materialPared = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>("Assets/Materials/NoFriction.physicMaterial");
        Physics.SyncTransforms();
        if (suelo == null || suelo.gameObject.scene != escena || shader == null || materialPared == null ||
            Mathf.Abs(suelo.bounds.min.x + 362.02f) > 3f || Mathf.Abs(suelo.bounds.max.z - 407.28f) > 3f ||
            !BuscarFondo(suelo, -346f, 20f, out _) || !BuscarFondo(suelo, 0f, -279f, out _) ||
            !BuscarFondo(suelo, 0f, 379f, out _) || !BuscarFondo(suelo, 191f, -150f, out _) ||
            !BuscarFondo(suelo, 191f, 180f, out _) || BuscarFondo(suelo, 191f, 20f, out _))
        {
            Debug.LogError("No se han podido confirmar los tramos de la fosa perimetral y su paso.");
            return;
        }

        Mesh geometria = CrearModelo(suelo, out int cantidad);
        if (cantidad < 1500 || geometria.bounds.size.x < 540f || geometria.bounds.size.z < 660f)
        {
            UnityEngine.Object.DestroyImmediate(geometria);
            Debug.LogError($"Los {cantidad} pinchos no cubren la extension de la fosa.");
            return;
        }

        Mesh modelo = AssetDatabase.LoadAssetAtPath<Mesh>(RutaModelo);
        var materiales = new Material[NombresMaterial.Length];
        if (modelo != null)
        {
            foreach (UnityEngine.Object parte in AssetDatabase.LoadAllAssetsAtPath(RutaModelo))
            {
                int indice = Array.IndexOf(NombresMaterial, parte.name);
                if (indice >= 0 && parte is Material material)
                    materiales[indice] = material;
            }
            if (Array.Exists(materiales, material => material == null))
            {
                UnityEngine.Object.DestroyImmediate(geometria);
                Debug.LogError("Faltan materiales en el modelo de pinchos.");
                return;
            }
        }

        Undo.IncrementCurrentGroup();
        int grupoUndo = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Colocar paredes y pinchos");
        GameObject raiz = Array.Find(escena.GetRootGameObjects(), objeto => objeto.name == NombreGrupo);
        if (raiz == null)
        {
            raiz = new GameObject(NombreGrupo);
            Undo.RegisterCreatedObjectUndo(raiz, "Colocar paredes y pinchos");
        }

        if (raiz.transform.Find("Paredes invisibles") == null && !CrearParedes(raiz.transform, materialPared))
        {
            UnityEngine.Object.DestroyImmediate(geometria);
            Undo.RevertAllDownToGroup(grupoUndo);
            Debug.LogError("No se pudo validar la continuidad de las paredes.");
            return;
        }

        if (modelo == null)
        {
            modelo = geometria;
            AssetDatabase.CreateAsset(modelo, RutaModelo);
            materiales[0] = CrearMaterial(shader, NombresMaterial[0], new Color32(104, 60, 33, 255));
            materiales[1] = CrearMaterial(shader, NombresMaterial[1], new Color32(146, 92, 48, 255));
            materiales[2] = CrearMaterial(shader, NombresMaterial[2], new Color32(207, 151, 77, 255));
            foreach (Material material in materiales)
                AssetDatabase.AddObjectToAsset(material, modelo);
        }
        else
        {
            Undo.RegisterCompleteObjectUndo(modelo, "Actualizar pinchos de la fosa");
            modelo.Clear();
            modelo.indexFormat = geometria.indexFormat;
            modelo.vertices = geometria.vertices;
            modelo.normals = geometria.normals;
            modelo.subMeshCount = geometria.subMeshCount;
            for (int i = 0; i < modelo.subMeshCount; i++)
                modelo.SetTriangles(geometria.GetTriangles(i), i, false);
            modelo.bounds = geometria.bounds;
            UnityEngine.Object.DestroyImmediate(geometria);
            EditorUtility.SetDirty(modelo);
        }

        Transform fosa = raiz.transform.Find(NombrePinchos);
        if (fosa == null)
        {
            var objeto = new GameObject(NombrePinchos, typeof(MeshFilter), typeof(MeshRenderer));
            Undo.RegisterCreatedObjectUndo(objeto, "Colocar pinchos");
            Undo.SetTransformParent(objeto.transform, raiz.transform, "Agrupar pinchos");
            fosa = objeto.transform;
        }

        MeshFilter filtro = fosa.GetComponent<MeshFilter>();
        MeshRenderer render = fosa.GetComponent<MeshRenderer>();
        Undo.RecordObjects(new UnityEngine.Object[] { fosa, filtro, render }, "Situar pinchos en la fosa perimetral");
        fosa.position = CentroFosa;
        filtro.sharedMesh = modelo;
        render.sharedMaterials = materiales;
        Undo.CollapseUndoOperations(grupoUndo);
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(escena);
        Selection.activeGameObject = fosa.gameObject;
        Debug.Log($"Fosa perimetral validada: {cantidad} pinchos en el fondo, con el paso central libre.");
    }

    private static bool CrearParedes(Transform raiz, PhysicsMaterial materialPared)
    {
        var perimetro = new GameObject("Paredes invisibles");
        Undo.RegisterCreatedObjectUndo(perimetro, "Colocar paredes");
        Undo.SetTransformParent(perimetro.transform, raiz, "Agrupar paredes");
        var paredes = new BoxCollider[Contorno.Length];
        for (int i = 0; i < Contorno.Length; i++)
        {
            Vector2 a = Contorno[i];
            Vector2 b = Contorno[(i + 1) % Contorno.Length];
            Vector2 centro = (a + b) * 0.5f;
            Vector3 direccion = new Vector3(b.x - a.x, 0f, b.y - a.y);
            var tramo = new GameObject($"Pared {i + 1:00}", typeof(BoxCollider));
            tramo.transform.SetParent(perimetro.transform, false);
            tramo.transform.SetPositionAndRotation(
                new Vector3(centro.x, (AlturaSuperior + AlturaInferior) * 0.5f, centro.y),
                Quaternion.LookRotation(direccion));
            BoxCollider pared = tramo.GetComponent<BoxCollider>();
            pared.size = new Vector3(GrosorPared, AlturaSuperior - AlturaInferior, direccion.magnitude + GrosorPared * 2f);
            pared.sharedMaterial = materialPared;
            Undo.RegisterCreatedObjectUndo(tramo, "Colocar tramo de pared");
            paredes[i] = pared;
        }

        Physics.SyncTransforms();
        foreach (BoxCollider pared in paredes)
        {
            float extremo = pared.size.z * 0.5f - GrosorPared;
            Vector3 paso = pared.transform.forward * extremo;
            if (!BloqueaSalida(pared, pared.transform.position - paso) || !BloqueaSalida(pared, pared.transform.position) ||
                !BloqueaSalida(pared, pared.transform.position + paso))
                return false;
        }
        return true;
    }

    private static bool BloqueaSalida(BoxCollider pared, Vector3 punto)
    {
        Vector3 exterior = pared.transform.right;
        return pared.Raycast(new Ray(punto - exterior * 12f, exterior), out _, 24f);
    }

    private static bool BuscarFondo(Collider suelo, float x, float z, out RaycastHit impacto)
    {
        return suelo.Raycast(new Ray(new Vector3(x, 65f, z), Vector3.down), out impacto, 145f) &&
            impacto.point.y >= -73.3f && impacto.point.y <= -71f && impacto.normal.y > 0.8f;
    }

    private static Mesh CrearModelo(Collider suelo, out int cantidad)
    {
        var azar = new System.Random(271);
        var vertices = new List<Vector3>();
        var madera = new List<int>();
        var veta = new List<int>();
        var puntas = new List<int>();
        cantidad = 0;
        const float paso = 2.65f;
        for (int fila = 0; -284.5f + fila * paso < 384f; fila++)
        {
            float lineaZ = -284.5f + fila * paso;
            for (float columna = -350.5f + (fila % 2) * paso * 0.5f; columna < 195.9f; columna += paso)
            {
                // Examinar las cuatro franjas de la zanja, dejando el terreno central fuera del muestreo.
                if (lineaZ > -270f && lineaZ < 371f && columna > -339f && columna < 185f)
                    continue;

                float x = columna + Rango(azar, -0.31f, 0.31f);
                float z = lineaZ + Rango(azar, -0.31f, 0.31f);
                if (!BuscarFondo(suelo, x, z, out RaycastHit impacto))
                    continue;

                const float margen = 0.58f;
                float radio = Rango(azar, 0.38f, 0.70f);
                if (!BuscarFondo(suelo, x - margen, z, out _) || !BuscarFondo(suelo, x + margen, z, out _) ||
                    !BuscarFondo(suelo, x, z - margen, out _) || !BuscarFondo(suelo, x, z + margen, out _))
                    radio *= 0.57f;

                Vector3 basePincho = impacto.point - CentroFosa - Vector3.up * 0.07f;
                float altura = Rango(azar, 1.9f, 3.85f);
                float giro = Rango(azar, 0f, 2f * Mathf.PI);
                Vector3 inclinacion = new Vector3(Rango(azar, -0.36f, 0.36f), 0f, Rango(azar, -0.36f, 0.36f));
                Vector3 punta = basePincho + Vector3.up * altura + inclinacion;
                Vector3 hombro = basePincho + Vector3.up * (altura * 0.67f) + inclinacion * 0.55f;
                for (int lado = 0; lado < 5; lado++)
                {
                    float a = giro + lado * Mathf.PI * 0.4f;
                    float b = a + Mathf.PI * 0.4f;
                    Vector3 radialA = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                    Vector3 radialB = new Vector3(Mathf.Cos(b), 0f, Mathf.Sin(b));
                    Vector3 baseA = basePincho + radialA * radio;
                    Vector3 baseB = basePincho + radialB * radio;
                    Vector3 hombroA = hombro + radialA * (radio * 0.52f);
                    Vector3 hombroB = hombro + radialB * (radio * 0.52f);
                    List<int> cuerpo = (lado + cantidad) % 3 == 0 ? veta : madera;
                    Triangulo(vertices, cuerpo, baseA, hombroA, hombroB);
                    Triangulo(vertices, cuerpo, baseA, hombroB, baseB);
                    Triangulo(vertices, puntas, hombroA, punta, hombroB);
                }
                cantidad++;
            }
        }

        var malla = new Mesh { name = "PinchosFosa", indexFormat = IndexFormat.UInt32 };
        malla.SetVertices(vertices);
        malla.subMeshCount = 3;
        malla.SetTriangles(madera, 0);
        malla.SetTriangles(veta, 1);
        malla.SetTriangles(puntas, 2);
        malla.RecalculateNormals();
        malla.RecalculateBounds();
        return malla;
    }

    private static Material CrearMaterial(Shader shader, string nombre, Color color)
    {
        var material = new Material(shader) { name = nombre };
        material.SetColor("_BaseColor", color);
        material.SetFloat("_Smoothness", 0.19f);
        return material;
    }

    private static float Rango(System.Random azar, float min, float max)
    {
        return Mathf.Lerp(min, max, (float)azar.NextDouble());
    }

    private static void Triangulo(List<Vector3> vertices, List<int> indices, Vector3 a, Vector3 b, Vector3 c)
    {
        int indice = vertices.Count;
        vertices.Add(a);
        vertices.Add(b);
        vertices.Add(c);
        indices.Add(indice);
        indices.Add(indice + 1);
        indices.Add(indice + 2);
    }
}
