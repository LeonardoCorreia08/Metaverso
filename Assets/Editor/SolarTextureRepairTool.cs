#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Repara especificamente os mapas de superfície da Terra e do Sol.
/// Não recria a hierarquia nem remove objetos da cena.
/// </summary>
public static class SolarTextureRepairTool
{
    private const string EarthTexturePath =
        "Assets/Textures/Planets/Earth/2k_earth_daymap.jpg";
    private const string SunTexturePath =
        "Assets/Textures/Sun/2k_sun.jpg";

    private const string EarthMaterialPath =
        "Assets/Materials/GalacticJourney/Planet_Terra.mat";
    private const string SunMaterialPath =
        "Assets/Materials/GalacticJourney/Sun_Emissive.mat";

    [MenuItem("Tools/Metaverso/Reparar texturas da Terra e do Sol")]
    public static void RepairEarthAndSunTextures()
    {
        Scene scene = SceneManager.GetActiveScene();

        if (!scene.IsValid() || scene.path != "Assets/Scenes/ViagemGalactica.unity")
        {
            EditorUtility.DisplayDialog(
                "Reparar texturas",
                "Abra primeiro a cena Assets/Scenes/ViagemGalactica.unity.",
                "OK");
            return;
        }

        Texture2D earthTexture = LoadTexture(EarthTexturePath);
        Texture2D sunTexture = LoadTexture(SunTexturePath);

        if (earthTexture == null || sunTexture == null)
        {
            EditorUtility.DisplayDialog(
                "Textura não encontrada",
                "Não foi possível carregar uma das imagens. Confira os caminhos e o Console.",
                "OK");
            return;
        }

        Shader litShader = Shader.Find("Universal Render Pipeline/Lit");
        Shader unlitShader = Shader.Find("Universal Render Pipeline/Unlit");

        if (litShader == null || unlitShader == null)
        {
            Debug.LogError("[Metaverso] Não foi possível localizar os shaders URP/Lit e URP/Unlit.");
            EditorUtility.DisplayDialog(
                "Shader não encontrado",
                "O projeto precisa ter o Universal Render Pipeline ativo.",
                "OK");
            return;
        }

        EnsureFolder("Assets/Materials");
        EnsureFolder("Assets/Materials/GalacticJourney");

        Material earthMaterial = GetOrCreateMaterial(
            EarthMaterialPath, "Planet_Terra", litShader);
        Material sunMaterial = GetOrCreateMaterial(
            SunMaterialPath, "Sun_Emissive", unlitShader);

        if (!AssignBaseTexture(earthMaterial, earthTexture) ||
            !AssignBaseTexture(sunMaterial, sunTexture))
        {
            Debug.LogError("[Metaverso] Um dos materiais não aceitou a textura.");
            return;
        }

        // Emissão discreta na Terra: preserva a leitura do mapa no lado noturno,
        // sem transformar o planeta inteiro em um objeto completamente Unlit.
        if (earthMaterial.HasProperty("_EmissionMap"))
            earthMaterial.SetTexture("_EmissionMap", earthTexture);

        earthMaterial.EnableKeyword("_EMISSION");
        if (earthMaterial.HasProperty("_EmissionColor"))
            earthMaterial.SetColor("_EmissionColor", Color.white * 0.18f);

        earthMaterial.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;

        // O Sol é Unlit para exibir sua própria superfície, sem depender da luz solar.
        if (sunMaterial.HasProperty("_BaseColor"))
            sunMaterial.SetColor("_BaseColor", Color.white);

        Transform earthTransform = FindObjectInScene(scene, "Terra");
        Transform sunTransform = FindObjectInScene(scene, "Sol");

        if (earthTransform == null || sunTransform == null)
        {
            Debug.LogError("[Metaverso] Não encontrei os objetos Terra e/ou Sol na cena.");
            EditorUtility.DisplayDialog(
                "Objeto não encontrado",
                "A Hierarchy precisa conter os objetos chamados Terra e Sol.",
                "OK");
            return;
        }

        Renderer earthRenderer = earthTransform.GetComponent<Renderer>();
        Renderer sunRenderer = sunTransform.GetComponent<Renderer>();

        if (earthRenderer == null || sunRenderer == null)
        {
            Debug.LogError("[Metaverso] Terra ou Sol não possui Renderer.");
            return;
        }

        earthRenderer.sharedMaterial = earthMaterial;
        sunRenderer.sharedMaterial = sunMaterial;

        EditorUtility.SetDirty(earthMaterial);
        EditorUtility.SetDirty(sunMaterial);
        EditorUtility.SetDirty(earthRenderer);
        EditorUtility.SetDirty(sunRenderer);

        EditorSceneManager.MarkSceneDirty(scene);
        AssetDatabase.SaveAssets();

        Debug.Log(
            "[Metaverso] REPARO CONCLUÍDO. " +
            "Terra: " + EarthTexturePath + " (URP/Lit + emissão suave). " +
            "Sol: " + SunTexturePath + " (URP/Unlit).");

        EditorUtility.DisplayDialog(
            "Terra e Sol corrigidos",
            "As duas texturas foram aplicadas diretamente aos materiais e objetos.\n\n" +
            "Terra: URP/Lit com emissão suave.\n" +
            "Sol: URP/Unlit para permanecer visível sem depender da iluminação.\n\n" +
            "A cena foi marcada como modificada. Salve com Ctrl+S.",
            "OK");
    }

    private static Texture2D LoadTexture(string path)
    {
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null)
        {
            Debug.LogError("[Metaverso] Textura não encontrada: " + path);
            return null;
        }

        bool changed = false;

        if (importer.textureType != TextureImporterType.Default)
        {
            importer.textureType = TextureImporterType.Default;
            changed = true;
        }

        if (importer.textureShape != TextureImporterShape.Texture2D)
        {
            importer.textureShape = TextureImporterShape.Texture2D;
            changed = true;
        }

        if (!importer.sRGBTexture)
        {
            importer.sRGBTexture = true;
            changed = true;
        }

        if (!importer.mipmapEnabled)
        {
            importer.mipmapEnabled = true;
            changed = true;
        }

        if (importer.maxTextureSize != 2048)
        {
            importer.maxTextureSize = 2048;
            changed = true;
        }

        if (changed)
            importer.SaveAndReimport();

        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);

        if (texture == null)
            Debug.LogError("[Metaverso] O Unity não conseguiu carregar: " + path);
        else
            Debug.Log("[Metaverso] Textura carregada: " + path + " (" +
                      texture.width + "x" + texture.height + ")");

        return texture;
    }

    private static Material GetOrCreateMaterial(string path, string materialName, Shader shader)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);

        if (material == null)
        {
            material = new Material(shader) { name = materialName };
            AssetDatabase.CreateAsset(material, path);
        }
        else if (material.shader != shader)
        {
            material.shader = shader;
        }

        return material;
    }

    private static bool AssignBaseTexture(Material material, Texture2D texture)
    {
        bool assigned = false;

        if (material.HasProperty("_BaseMap"))
        {
            material.SetTexture("_BaseMap", texture);
            assigned = true;
        }

        if (material.HasProperty("_MainTex"))
        {
            material.SetTexture("_MainTex", texture);
            assigned = true;
        }

        if (material.HasProperty("_BaseColorMap"))
        {
            material.SetTexture("_BaseColorMap", texture);
            assigned = true;
        }

        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", Color.white);

        if (material.HasProperty("_Color"))
            material.SetColor("_Color", Color.white);

        return assigned;
    }

    private static Transform FindObjectInScene(Scene scene, string objectName)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            Transform[] transforms = root.GetComponentsInChildren<Transform>(true);
            foreach (Transform candidate in transforms)
            {
                if (candidate.name == objectName)
                    return candidate;
            }
        }

        return null;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path))
            return;

        string parent = System.IO.Path.GetDirectoryName(path)?.Replace("\\", "/");
        string folderName = System.IO.Path.GetFileName(path);

        if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
            EnsureFolder(parent);

        if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(path))
            AssetDatabase.CreateFolder(parent, folderName);
    }
}
#endif
