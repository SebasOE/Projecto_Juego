using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class MejorarMapa
{
    [MenuItem("Tools/Mejorar luz del mapa")]
    static void Mejorar()
    {
        UniversalRenderPipelineAsset pipeline = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        if (QualitySettings.renderPipeline is UniversalRenderPipelineAsset calidad)
            pipeline = calidad;

        if (pipeline == null)
        {
            Debug.LogError("No encuentro el URP Asset");
            return;
        }

        Undo.RecordObject(pipeline, "Mejorar luz del mapa");
        pipeline.shadowDistance = 400f;
        EditorUtility.SetDirty(pipeline);

        SerializedObject datosPipeline = new SerializedObject(pipeline);
        SerializedProperty lista = datosPipeline.FindProperty("m_RendererDataList");
        if (lista != null && lista.arraySize > 0)
        {
            ScriptableRendererData renderer = lista.GetArrayElementAtIndex(0).objectReferenceValue as ScriptableRendererData;
            if (renderer != null)
            {
                foreach (ScriptableRendererFeature feature in renderer.rendererFeatures)
                {
                    if (feature == null || feature.GetType().Name != "ScreenSpaceAmbientOcclusion")
                        continue;

                    SerializedObject ssao = new SerializedObject(feature);
                    ssao.FindProperty("m_Settings.Intensity").floatValue = 0.9f;
                    ssao.FindProperty("m_Settings.Radius").floatValue = 2.5f;
                    ssao.FindProperty("m_Settings.DirectLightingStrength").floatValue = 0.35f;
                    ssao.FindProperty("m_Settings.Falloff").floatValue = 400f;
                    ssao.ApplyModifiedProperties();
                    feature.SetActive(true);
                    EditorUtility.SetDirty(feature);
                }
            }
        }

        foreach (Light luz in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
        {
            if (luz.type != LightType.Directional)
                continue;

            Undo.RecordObject(luz, "Mejorar luz del mapa");
            luz.color = new Color(1f, 0.93f, 0.8f);
            luz.intensity = 1.5f;
            luz.shadows = LightShadows.Soft;
            luz.shadowStrength = 0.8f;
            RenderSettings.sun = luz;
        }

        foreach (Volume volumen in Object.FindObjectsByType<Volume>(FindObjectsSortMode.None))
        {
            if (!volumen.isGlobal || volumen.sharedProfile == null)
                continue;

            VolumeProfile perfil = volumen.sharedProfile;
            Undo.RecordObject(perfil, "Mejorar luz del mapa");

            if (perfil.TryGet(out Tonemapping tono))
            {
                tono.mode.overrideState = true;
                tono.mode.value = TonemappingMode.ACES;
                EditorUtility.SetDirty(tono);
            }

            if (!perfil.TryGet(out ColorAdjustments color))
            {
                color = perfil.Add<ColorAdjustments>(true);
                color.name = "ColorAdjustments";
                AssetDatabase.AddObjectToAsset(color, perfil);
            }
            color.postExposure.overrideState = true;
            color.postExposure.value = 0.35f;
            color.contrast.overrideState = true;
            color.contrast.value = 15f;
            color.saturation.overrideState = true;
            color.saturation.value = 10f;
            EditorUtility.SetDirty(color);
            EditorUtility.SetDirty(perfil);
        }

        float tamano = 500f;
        foreach (Renderer r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
            tamano = Mathf.Max(tamano, r.bounds.size.x, r.bounds.size.z);

        RenderSettings.ambientIntensity = 1.25f;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = new Color(0.66f, 0.76f, 0.74f);
        RenderSettings.fogStartDistance = tamano * 0.2f;
        RenderSettings.fogEndDistance = tamano * 1.1f;

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Luz del mapa mejorada. Tamaño del mapa: " + tamano);
    }
}
