#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class SolarSceneVisualRepair
{
    private const string SolarScenePath = "Assets/Scenes/sistemasolar.unity";
    private const string MaterialFolder = "Assets/Materials/SpaceEnvironment";

    private static readonly Dictionary<string, Color> PlanetColors =
        new Dictionary<string, Color>(StringComparer.OrdinalIgnoreCase)
        {
            { "Mercurio", new Color(0.48f, 0.45f, 0.42f) },
            { "Venus", new Color(0.78f, 0.58f, 0.34f) },
            { "terra", new Color(0.10f, 0.34f, 0.72f) },
            { "Earth", new Color(0.10f, 0.34f, 0.72f) },
            { "Marte", new Color(0.68f, 0.24f, 0.13f) },
            { "Jupiter", new Color(0.72f, 0.48f, 0.28f) },
            { "Saturn_01", new Color(0.76f, 0.66f, 0.46f) },
            { "Urano", new Color(0.35f, 0.72f, 0.78f) },
            { "Neptune", new Color(0.12f, 0.27f, 0.72f) },
            { "lua", new Color(0.62f, 0.64f, 0.67f) },
            { "Sol", new Color(1f, 0.58f, 0.12f) }
        };

    [MenuItem("Metaverso/Corrigir Sistema Solar: planetas 3D + fundo estrelado", priority = 5)]
    public static void ApplyVisualRepair()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != SolarScenePath)
        {
            if (!EditorUtility.DisplayDialog(
                "Abrir Sistema Solar",
                "A correção será aplicada em Assets/Scenes/sistemasolar.unity.",
                "Abrir e corrigir",
                "Cancelar"))
                return;

            scene = EditorSceneManager.OpenScene(SolarScenePath, OpenSceneMode.Single);
        }

        EnsureFolder(MaterialFolder);
        Mesh sphereMesh = GetUnitySphereMesh();
        int convertedSprites = 0;
        int updatedMeshes = 0;

        SpriteRenderer[] sprites = UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None);
        foreach (SpriteRenderer sprite in sprites)
        {
            if (sprite == null || !PlanetColors.ContainsKey(sprite.gameObject.name))
                continue;

            GameObject planet = sprite.gameObject;
            MeshFilter filter = planet.GetComponent<MeshFilter>();
            if (filter == null)
                filter = planet.AddComponent<MeshFilter>();
            filter.sharedMesh = sphereMesh;

            MeshRenderer renderer = planet.GetComponent<MeshRenderer>();
            if (renderer == null)
                renderer = planet.AddComponent<MeshRenderer>();

            ConfigurePlanetRenderer(renderer, planet.name);
            UnityEngine.Object.DestroyImmediate(sprite);
            convertedSprites++;
        }

        MeshRenderer[] renderers = UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None);
        foreach (MeshRenderer renderer in renderers)
        {
            if (renderer == null || !PlanetColors.ContainsKey(renderer.gameObject.name))
                continue;

            if (renderer.GetComponent<MeshFilter>() == null)
            {
                MeshFilter filter = renderer.gameObject.AddComponent<MeshFilter>();
                filter.sharedMesh = sphereMesh;
            }

            ConfigurePlanetRenderer(renderer, renderer.gameObject.name);
            updatedMeshes++;
        }

        bool skyCreated = SpaceEnvironmentBuilder.CreateStarfieldCube(
            "Fundo Estrelado — Sistema Solar",
            5000f,
            "SistemaSolar");

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        string backgroundStatus = skyCreated
            ? "Fundo espacial estrelado configurado."
            : "Fundo espacial não foi criado. Importe primeiro Metaverso_Skybox_Estelar.zip na raiz do projeto.";

        Debug.Log(
            "Correção visual do Sistema Solar concluída. SpriteRenderers convertidos: " +
            convertedSprites + ". MeshRenderers atualizados: " + updatedMeshes + ". " + backgroundStatus);

        EditorUtility.DisplayDialog(
            "Correção visual aplicada",
            convertedSprites + " planetas/satélites deixaram de usar SpriteRenderer e agora usam malha esférica 3D.\n\n" +
            backgroundStatus + "\n\n" +
            "As cores HDRP de base são provisórias quando os mapas de superfície originais não estão instalados.",
            "OK");
    }

    private static void ConfigurePlanetRenderer(MeshRenderer renderer, string objectName)
    {
        bool isSun = string.Equals(objectName, "Sol", StringComparison.OrdinalIgnoreCase);
        string shaderName = isSun ? "Universal Render Pipeline/Unlit" : "Universal Render Pipeline/Lit";
        Shader shader = Shader.Find(shaderName);
        if (shader == null)
            shader = Shader.Find(isSun ? "Unlit/Color" : "Standard");

        string materialPath = MaterialFolder + "/Planet_" + objectName + "_HDRP.mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
        if (material == null)
        {
            material = new Material(shader) { name = "Planet_" + objectName + "_HDRP" };
            AssetDatabase.CreateAsset(material, materialPath);
        }
        else if (material.shader != shader)
        {
            material.shader = shader;
        }

        Color color = PlanetColors[objectName];
        Texture2D surfaceMap = AssetDatabase.LoadAssetAtPath<Texture2D>(GetSurfaceTexturePath(objectName));
        if (surfaceMap != null)
        {
            if (material.HasProperty("_BaseMap"))
                material.SetTexture("_BaseMap", surfaceMap);
            if (material.HasProperty("_BaseColorMap"))
                material.SetTexture("_BaseColorMap", surfaceMap);
            if (material.HasProperty("_UnlitColorMap"))
                material.SetTexture("_UnlitColorMap", surfaceMap);
            if (material.HasProperty("_MainTex"))
                material.SetTexture("_MainTex", surfaceMap);
            color = Color.white;
        }

        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", color);
        if (material.HasProperty("_UnlitColor"))
            material.SetColor("_UnlitColor", color);
        if (material.HasProperty("_Color"))
            material.SetColor("_Color", color);

        if (isSun)
        {
            material.EnableKeyword("_EMISSION");
            if (material.HasProperty("_EmissiveColor"))
                material.SetColor("_EmissiveColor", color * 3.5f);
            if (material.HasProperty("_EmissionColor"))
                material.SetColor("_EmissionColor", color * 3.5f);
        }
        else
        {
            if (material.HasProperty("_Smoothness"))
                material.SetFloat("_Smoothness", 0.28f);
            if (material.HasProperty("_Metallic"))
                material.SetFloat("_Metallic", 0.02f);
        }

        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = ShadowCastingMode.On;
        renderer.receiveShadows = true;
        EditorUtility.SetDirty(material);
        EditorUtility.SetDirty(renderer);
    }

    private static string GetSurfaceTexturePath(string objectName)
    {
        switch (objectName)
        {
            case "Mercurio": return "Assets/Textures/Planets/Mercury/2k_mercury.jpg";
            case "Venus": return "Assets/Textures/Planets/Venus/2k_venus_surface.jpg";
            case "terra":
            case "Earth": return "Assets/Textures/Planets/Earth/2k_earth_daymap.jpg";
            case "Marte": return "Assets/Textures/Planets/Mars/2k_mars.jpg";
            case "Jupiter": return "Assets/Textures/Planets/Jupiter/2k_jupiter.jpg";
            case "Saturn_01": return "Assets/Textures/Planets/Saturn/2k_saturn.jpg";
            case "Urano": return "Assets/Textures/Planets/Uranus/2k_uranus.jpg";
            case "Neptune": return "Assets/Textures/Planets/Neptune/2k_neptune.jpg";
            case "lua": return "Assets/Textures/Satellites/Moon/2k_moon.jpg";
            case "Sol": return "Assets/Textures/Sun/2k_sun.jpg";
            default: return string.Empty;
        }
    }

    private static Mesh GetUnitySphereMesh()
    {
        GameObject temporary = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Mesh mesh = temporary.GetComponent<MeshFilter>().sharedMesh;
        UnityEngine.Object.DestroyImmediate(temporary);
        return mesh;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path))
            return;

        string parent = System.IO.Path.GetDirectoryName(path)?.Replace("\\", "/");
        string folder = System.IO.Path.GetFileName(path);
        if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
            EnsureFolder(parent);
        if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(path))
            AssetDatabase.CreateFolder(parent, folder);
    }
}
#endif
