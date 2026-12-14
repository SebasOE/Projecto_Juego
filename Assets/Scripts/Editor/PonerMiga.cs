using UnityEngine;
using UnityEditor;

public static class PonerMiga
{
    const string rutaPrefab = "Assets/Prefabs/Sphere (1).prefab";
    const string rutaModelo = "Assets/Modelos_3d/Archivos_GLB/miga.glb";

    [MenuItem("Tools/Poner modelo de la miga")]
    static void Poner()
    {
        GameObject modelo = AssetDatabase.LoadAssetAtPath<GameObject>(rutaModelo);
        if (modelo == null)
        {
            Debug.LogError("No encuentro " + rutaModelo);
            return;
        }

        MeshFilter filtroModelo = modelo.GetComponentInChildren<MeshFilter>();
        MeshRenderer rendererModelo = modelo.GetComponentInChildren<MeshRenderer>();
        if (filtroModelo == null || rendererModelo == null)
        {
            Debug.LogError("El modelo de la miga no tiene malla");
            return;
        }

        GameObject raiz = PrefabUtility.LoadPrefabContents(rutaPrefab);

        MeshRenderer viejoRenderer = raiz.GetComponent<MeshRenderer>();
        if (viejoRenderer != null)
            Object.DestroyImmediate(viejoRenderer);
        MeshFilter viejoFiltro = raiz.GetComponent<MeshFilter>();
        if (viejoFiltro != null)
            Object.DestroyImmediate(viejoFiltro);

        Transform hijo = raiz.transform.Find("Modelo");
        if (hijo == null)
        {
            hijo = new GameObject("Modelo").transform;
            hijo.SetParent(raiz.transform, false);
        }

        MeshFilter filtro = hijo.GetComponent<MeshFilter>();
        if (filtro == null)
            filtro = hijo.gameObject.AddComponent<MeshFilter>();
        MeshRenderer render = hijo.GetComponent<MeshRenderer>();
        if (render == null)
            render = hijo.gameObject.AddComponent<MeshRenderer>();

        filtro.sharedMesh = filtroModelo.sharedMesh;
        render.sharedMaterials = rendererModelo.sharedMaterials;

        float escala = 0.2f / 1.5f;
        hijo.localScale = Vector3.one * escala;
        hijo.localPosition = new Vector3(0f, -0.45f, 0f);
        hijo.localRotation = Quaternion.identity;

        raiz.transform.localScale = Vector3.one;

        SphereCollider colision = raiz.GetComponent<SphereCollider>();
        if (colision != null)
        {
            colision.radius = 1.2f;
            colision.center = new Vector3(0f, 0.3f, 0f);
        }

        PrefabUtility.SaveAsPrefabAsset(raiz, rutaPrefab);
        PrefabUtility.UnloadPrefabContents(raiz);
        Debug.Log("Modelo de la miga puesto en el prefab");
    }
}
