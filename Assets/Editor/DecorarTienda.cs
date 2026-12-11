using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;

public static class DecorarTienda
{
    const string carpeta = "Assets/Images/Tienda/";
    static Vector2 centroPanel = new Vector2(965.5f, 501.5f);

    static TMP_FontAsset fuente;
    static Material contorno;

    [MenuItem("Tools/Decorar tienda")]
    static void Decorar()
    {
        ShopUI tienda = Object.FindFirstObjectByType<ShopUI>(FindObjectsInactive.Include);
        if (tienda == null || tienda.panelTienda == null)
        {
            Debug.LogError("No encuentro la tienda en la escena");
            return;
        }

        fuente = CargarFuente();
        contorno = CrearContorno();

        Transform panel = tienda.panelTienda.transform;
        Transform canvas = panel.parent;
        Undo.RegisterFullObjectHierarchyUndo(canvas.gameObject, "Decorar tienda");

        Image fondo = panel.GetComponent<Image>();
        if (fondo == null)
            fondo = panel.gameObject.AddComponent<Image>();
        PonerSprite(fondo, "tienda_panel");
        RectTransform rtPanel = (RectTransform)panel;
        rtPanel.anchorMin = rtPanel.anchorMax = rtPanel.pivot = new Vector2(0.5f, 0.5f);
        rtPanel.anchoredPosition = new Vector2(centroPanel.x - 960f, 540f - centroPanel.y);
        rtPanel.sizeDelta = new Vector2(1227, 781);
        rtPanel.localRotation = Quaternion.identity;
        rtPanel.localScale = Vector3.one;

        Transform cerrar = panel.Find("BotonCerrarTienda");
        PonerSprite(cerrar.GetComponent<Image>(), "tienda_cerrar");
        Colocar(cerrar, 1542f, 190f, 92, 88, -4f);
        OcultarTexto(cerrar);

        Transform depo = panel.Find("DEPO");
        PonerSprite(depo.GetComponent<Image>(), "tienda_depositar");
        Colocar(depo, 1200f, 760f, 568, 124, -0.7f);
        OcultarTexto(depo);

        Transform comprar = panel.Find("comprarAlamcenamiento");
        PonerSprite(comprar.GetComponent<Image>(), "tienda_etiqueta");
        Colocar(comprar, 843.8f, 569.3f, 198, 88, 1.1f);
        OcultarTexto(comprar);

        Transform precioA = panel.Find("precioAlmacenamiento");
        Colocar(precioA, 843.8f, 569.3f, 198, 88, 1.1f);
        EstiloPrecio(precioA.GetComponent<TMP_Text>(), 74f, 34f);
        precioA.GetComponent<TMP_Text>().raycastTarget = false;
        precioA.SetSiblingIndex(comprar.GetSiblingIndex() + 1);

        Transform precioC = panel.Find("precioCaminar");
        Image etiquetaC = Imagen(panel, "EtiquetaCaminar", "tienda_etiqueta");
        Colocar(etiquetaC.transform, 1369.6f, 577.9f, 198, 88, -0.8f);
        etiquetaC.transform.SetSiblingIndex(precioC.GetSiblingIndex());
        Colocar(precioC, 1369.6f, 577.9f, 198, 88, -0.8f);
        EstiloPrecio(precioC.GetComponent<TMP_Text>(), 74f, 34f);

        TMP_Text nivelA = Texto(panel, "NivelAlmacenamiento", 21, new Color32(120, 64, 22, 255));
        Colocar(nivelA.transform, 705.9f, 521.9f, 180, 32, 1.1f);
        TMP_Text nivelC = Texto(panel, "NivelCaminar", 21, new Color32(120, 64, 22, 255));
        Colocar(nivelC.transform, 1233.4f, 526f, 180, 32, -0.8f);
        TMP_Text faltaA = Texto(panel, "FaltaAlmacenamiento", 21, new Color32(168, 52, 28, 255));
        Colocar(faltaA.transform, 546.9f, 576f, 160, 32, 1.1f);
        TMP_Text faltaC = Texto(panel, "FaltaCaminar", 21, new Color32(168, 52, 28, 255));
        Colocar(faltaC.transform, 1072.7f, 574.8f, 160, 32, -0.8f);
        TMP_Text llevas = Texto(panel, "TextoLlevas", 34, new Color32(70, 38, 16, 255));
        Colocar(llevas.transform, 660f, 772f, 300, 48, 0f);

        Placa(canvas, "TextoDinero", "PlacaDinero", "hud_placa_dinero", -30f);
        Placa(canvas, "TextoMigajas", "PlacaMigajas", "hud_placa_migajas", -110f);

        TiendaVisual visual = tienda.GetComponent<TiendaVisual>();
        if (visual == null)
            visual = Undo.AddComponent<TiendaVisual>(tienda.gameObject);
        visual.tienda = tienda;
        visual.etiquetaAlmacenamiento = comprar.GetComponent<Image>();
        visual.etiquetaCaminar = etiquetaC;
        visual.etiquetaNormal = CargarSprite("tienda_etiqueta");
        visual.etiquetaGris = CargarSprite("tienda_etiqueta_gris");
        visual.nivelAlmacenamiento = nivelA;
        visual.nivelCaminar = nivelC;
        visual.faltaAlmacenamiento = faltaA;
        visual.faltaCaminar = faltaC;
        visual.textoLlevas = llevas;
        EditorUtility.SetDirty(visual);

        EditorSceneManager.MarkSceneDirty(tienda.gameObject.scene);
        Debug.Log("Tienda decorada");
    }

    static Sprite CargarSprite(string nombre)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>(carpeta + nombre + ".png");
    }

    static void PonerSprite(Image imagen, string nombre)
    {
        imagen.sprite = CargarSprite(nombre);
        imagen.color = Color.white;
        imagen.type = Image.Type.Simple;
        imagen.preserveAspect = false;
        EditorUtility.SetDirty(imagen);
    }

    static void Colocar(Transform t, float x, float y, float ancho, float alto, float giro)
    {
        RectTransform rt = (RectTransform)t;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(x - centroPanel.x, centroPanel.y - y);
        rt.sizeDelta = new Vector2(ancho, alto);
        rt.localRotation = Quaternion.Euler(0f, 0f, giro);
        rt.localScale = Vector3.one;
    }

    static void OcultarTexto(Transform boton)
    {
        TMP_Text texto = boton.GetComponentInChildren<TMP_Text>(true);
        if (texto != null && texto.transform != boton)
            texto.gameObject.SetActive(false);
    }

    static Image Imagen(Transform padre, string nombre, string sprite)
    {
        Transform t = padre.Find(nombre);
        if (t == null)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            Undo.RegisterCreatedObjectUndo(go, "Decorar tienda");
            go.transform.SetParent(padre, false);
            t = go.transform;
        }
        Image imagen = t.GetComponent<Image>();
        PonerSprite(imagen, sprite);
        imagen.raycastTarget = false;
        return imagen;
    }

    static TMP_Text Texto(Transform padre, string nombre, float tamano, Color color)
    {
        Transform t = padre.Find(nombre);
        if (t == null)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            Undo.RegisterCreatedObjectUndo(go, "Decorar tienda");
            go.transform.SetParent(padre, false);
            t = go.transform;
        }
        TMP_Text texto = t.GetComponent<TMP_Text>();
        texto.font = fuente;
        texto.enableAutoSizing = false;
        texto.fontSize = tamano;
        texto.color = color;
        texto.alignment = TextAlignmentOptions.MidlineLeft;
        texto.textWrappingMode = TextWrappingModes.NoWrap;
        texto.raycastTarget = false;
        texto.margin = Vector4.zero;
        EditorUtility.SetDirty(texto);
        return texto;
    }

    static void EstiloPrecio(TMP_Text texto, float margen, float tamano)
    {
        texto.font = fuente;
        texto.fontSharedMaterial = contorno;
        texto.enableAutoSizing = false;
        texto.fontSize = tamano;
        texto.fontStyle = FontStyles.Normal;
        texto.color = new Color32(255, 240, 200, 255);
        texto.alignment = TextAlignmentOptions.MidlineLeft;
        texto.textWrappingMode = TextWrappingModes.NoWrap;
        texto.margin = new Vector4(margen, 0f, 0f, 4f);
        EditorUtility.SetDirty(texto);
    }

    static void Placa(Transform canvas, string nombreTexto, string nombrePlaca, string sprite, float y)
    {
        Transform t = canvas.Find(nombreTexto);
        if (t == null)
            return;
        Image placa = Imagen(canvas, nombrePlaca, sprite);
        placa.transform.SetSiblingIndex(t.GetSiblingIndex());
        foreach (RectTransform rt in new RectTransform[] { (RectTransform)placa.transform, (RectTransform)t })
        {
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 1f);
            rt.anchoredPosition = new Vector2(-30f, y);
            rt.sizeDelta = new Vector2(258, 86);
            rt.localRotation = Quaternion.identity;
            rt.localScale = Vector3.one;
        }
        TMP_Text texto = t.GetComponent<TMP_Text>();
        EstiloPrecio(texto, 82f, 30f);
        texto.raycastTarget = false;
    }

    static TMP_FontAsset CargarFuente()
    {
        string ruta = "Assets/Fonts/Poppins-Bold SDF.asset";
        TMP_FontAsset f = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(ruta);
        if (f != null)
            return f;
        Font ttf = AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/Poppins-Bold.ttf");
        f = TMP_FontAsset.CreateFontAsset(ttf);
        f.name = "Poppins-Bold SDF";
        AssetDatabase.CreateAsset(f, ruta);
        f.material.name = "Poppins-Bold SDF Material";
        AssetDatabase.AddObjectToAsset(f.material, f);
        f.atlasTextures[0].name = "Poppins-Bold SDF Atlas";
        AssetDatabase.AddObjectToAsset(f.atlasTextures[0], f);
        AssetDatabase.SaveAssets();
        return f;
    }

    static Material CrearContorno()
    {
        string ruta = "Assets/Fonts/Poppins-Bold Contorno.mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (m != null)
            return m;
        m = new Material(fuente.material);
        m.EnableKeyword("OUTLINE_ON");
        m.SetFloat("_OutlineWidth", 0.25f);
        m.SetColor("_OutlineColor", new Color32(52, 28, 12, 255));
        m.EnableKeyword("UNDERLAY_ON");
        m.SetColor("_UnderlayColor", new Color(0.1f, 0.05f, 0.02f, 0.6f));
        m.SetFloat("_UnderlayOffsetY", -0.6f);
        AssetDatabase.CreateAsset(m, ruta);
        return m;
    }
}
