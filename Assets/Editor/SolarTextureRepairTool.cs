#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Reaplica a textura de superfície da Terra diretamente no material URP
/// e no MeshRenderer do objeto Terra da cena ViagemGalactica.
/// Não recria nem remove a hierarquia da cena.
/// </summary>
public static class SolarTextureRepairTool
{
    private const string EarthTexturePath =
        "Assets/Textures/Planets/Earth/2k_earth_daymap.jpg";

    private const string EarthMaterialPath =
        "Assets/Materials/GalacticJourney/Planet_Terra.mat";

    [MenuItem("Tools/Metaverso/Reparar textura da Terra")]
    public static void RepairEarthTexture()
    {
        Scene scene = SceneManager.GetActiveScene();

        if (!scene.IsValid() || scene.path != "Assets/Scenes/ViagemGalactica.unity")
        {
            EditorUtility.DisplayDialog(
                "Reparar textura da Terra",
                "Abra primeiro a cena Assets/Scenes/ViagemGalactica.unity.",
                "OK");
            return;
        }

        TextureImporter importer = AssetImporter.GetAtPath(EarthTexturePath) as TextureImporter;
        if (importer == null)
        {
            Debug.LogError("[Metaverso] Textura da Terra não encontrada: " + EarthTexturePath);
            EditorUtility.DisplayDialog(
                "Textura não encontrada",
                "Não encontrei 2k_earth_daymap.jpg no caminho esperado:\n" + EarthTexturePath,
                "OK");
            return;
        }

        bool importSettingsChanged = false;

        if (importer.textureType != TextureImporterType.Default)
        {
            importer.textureType = TextureImporterType.Default;
            importSettingsChanged = true;
        }

        if (importer.textureShape != TextureImporterShape.Texture2D)
        {
            importer.textureShape = TextureImporterShape.Texture2D;
            importSettingsChanged = true;
        }

        if (!importer.sRGBTexture)
        {
            importer.sRGBTexture = true;
            importSettingsChanged = true;
        }

        if (!importer.mipmapEnabled)
        {
            importer.mipmapEnabled = true;
            importSettingsChanged = true;
        }

        if (importer.maxTextureSize != 2048)
        {
            importer.maxTextureSize = 2048;
            importSettingsChanged = true;
        }

        if (importSettingsChanged)
            importer.SaveAndReimport();

        AssetDatabase.ImportAsset(EarthTexturePath, ImportAssetOptions.ForceUpdate);

        Texture2D earthTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(EarthTexturePath);
        if (earthTexture == null)
        {
            Debug.LogError("[Metaverso] O Unity não conseguiu carregar a imagem da Terra: " + EarthTexturePath);
            EditorUtility.DisplayDialog(
                "Falha ao carregar textura",
                "O arquivo existe, mas o Unity não conseguiu carregá-lo como Texture2D. Confira o Console.",
                "OK");
            return;
        }

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
            shader = Shader.Find("Standard");

        if (shader == null)
        {
            Debug.LogError("[Metaverso] Não foi encontrado um shader compatível para a Terra.");
            return;
        }

        EnsureFolder("Assets/Materials");
        EnsureFolder("Assets/Materials/GalacticJourney");

        Material earthMaterial = AssetDatabase.LoadAssetAtPath<Material>(EarthMaterialPath);
        if (earthMaterial == null)
        {
            earthMaterial = new Material(shader)
            {
                name = "Planet_Terra"
            };
            AssetDatabase.CreateAsset(earthMaterial, EarthMaterialPath);
        }
        else if (earthMaterial.shader != shader)
        {
            earthMaterial.shader = shader;
        }

        bool textureAssigned = false;

        if (earthMaterial.HasProperty("_BaseMap"))
        {
            earthMaterial.SetTexture("_BaseMap", earthTexture);
            textureAssigned = true;
        }

        if (earthMaterial.HasProperty("_MainTex"))
        {
            earthMaterial.SetTexture("_MainTex", earthTexture);
            textureAssigned = true;
        }

        if (earthMaterial.HasProperty("_BaseColorMap"))
        {
            earthMaterial.SetTexture("_BaseColorMap", earthTexture);
            textureAssigned = true;
        }

        if (earthMaterial.HasProperty("_BaseColor"))
            earthMaterial.SetColor("_BaseColor", Color.white);

        if (earthMaterial.HasProperty("_Color"))
            earthMaterial.SetColor("_Color", Color.white);

        if (!textureAssigned)
        {
            Debug.LogError("[Metaverso] O material Planet_Terra não possui um campo de textura compatível.");
            return;
        }

        Transform earthTransform = FindObjectInScene(scene, "Terra");
        if (earthTransform == null)
        {
            Debug.LogError("[Metaverso] Objeto Terra não encontrado na Hierarchy da cena ativa.");
            EditorUtility.DisplayDialog(
                "Objeto não encontrado",
                "Não encontrei um objeto chamado Terra na cena ViagemGalactica.",
                "OK");
            return;
        }

        Renderer earthRenderer = earthTransform.GetComponent<Renderer>();
        if (earthRenderer == null)
        {
            Debug.LogError("[Metaverso] O objeto Terra não possui Renderer.");
            return;
        }

        earthRenderer.sharedMaterial = earthMaterial;

        EditorUtility.SetDirty(earthMaterial);
        EditorUtility.SetDirty(earthRenderer);
        EditorSceneManager.MarkSceneDirty(scene);
        AssetDatabase.SaveAssets();

        Debug.Log(
            "[Metaverso] REPARO DA TERRA CONCLUÍDO. " +
            "Textura: " + EarthTexturePath +
            " | Material: " + EarthMaterialPath +
            " | TextureType: Default" +
            " | Resolução importada: " + earthTexture.width + "x" + earthTexture.height);

        EditorUtility.DisplayDialog(
            "Terra corrigida",
            "A textura 2k_earth_daymap.jpg foi aplicada diretamente ao material Planet_Terra.\n\n" +
            "A cena foi marcada como modificada. Salve a cena com Ctrl+S.",
            "OK");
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
