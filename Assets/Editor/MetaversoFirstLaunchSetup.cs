#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Configuração inicial automática do pacote Metaverso.
/// Ao abrir o projeto completo pela primeira vez, corrige a cena solar e gera
/// a terceira cena, sem exigir que o usuário execute comandos manualmente.
/// </summary>
[InitializeOnLoad]
internal static class MetaversoFirstLaunchSetup
{
    private static string SetupKey => "Metaverso.FirstLaunchSetup.V1.Completed." + Application.dataPath;
    private const string SolarScenePath = "Assets/Scenes/sistemasolar.unity";
    private const string TravelScenePath = "Assets/Scenes/ViagemGalactica.unity";
    private const string ShipPath = "Assets/Cargo Ship/Space_Cargo_Ship_FBX.fbx";
    private const string SkyboxFolder = "Assets/Real Stars Skybox/StarSkybox04";

    private static readonly string[] RequiredSkyFaces =
    {
        "StarSkybox041.png", "StarSkybox042.png", "StarSkybox043.png",
        "StarSkybox044.png", "StarSkybox045.png", "StarSkybox046.png"
    };

    static MetaversoFirstLaunchSetup()
    {
        EditorApplication.delayCall += RunInitialSetup;
    }

    private static void RunInitialSetup()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += RunInitialSetup;
            return;
        }

        if (EditorPrefs.GetBool(SetupKey, false))
            return;

        // A terceira cena já vem no repositório. Não troque a cena aberta pelo usuário.
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(TravelScenePath) != null)
        {
            EditorPrefs.SetBool(SetupKey, true);
            return;
        }

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(SolarScenePath) == null ||
            AssetDatabase.LoadAssetAtPath<GameObject>(ShipPath) == null)
            return;

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(TravelScenePath) != null)
        {
            EditorPrefs.SetBool(SetupKey, true);
            return;
        }

        foreach (string face in RequiredSkyFaces)
        {
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(SkyboxFolder + "/" + face) == null)
                return;
        }

        try
        {
            Debug.Log("[Metaverso] Iniciando a configuração automática do projeto.");

            Scene solarScene = EditorSceneManager.OpenScene(SolarScenePath, OpenSceneMode.Single);
            if (!solarScene.IsValid())
                throw new InvalidOperationException("Não foi possível abrir a cena sistemasolar.unity.");

            SolarSceneVisualRepair.ApplyVisualRepair();

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(TravelScenePath) == null)
                GalacticJourneySceneBuilder.BuildScene();

            AssetDatabase.Refresh();

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(TravelScenePath) != null)
            {
                EditorPrefs.SetBool(SetupKey, true);
                Debug.Log("[Metaverso] Configuração inicial concluída. A cena ViagemGalactica.unity foi criada.");
            }
            else
            {
                Debug.LogWarning(
                    "[Metaverso] A cena galáctica ainda não foi criada. " +
                    "Confira os erros no Console do Unity e use Metaverso > Criar 3ª cena — viagem galáctica.");
            }
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            Debug.LogError("[Metaverso] A configuração automática não foi concluída. Veja o Console para detalhes.");
        }
    }
}
#endif
