using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR;

/// <summary>
/// Navegação inicial entre a cena do sistema solar e o interior da ISS.
/// O controlador é criado automaticamente e permanece ativo durante a troca de cenas.
/// </summary>
public sealed class SpaceStationSceneFlow : MonoBehaviour
{
    private const string SolarScene = "sistemasolar";
    private const string StationScene = "ISS";

    private static SpaceStationSceneFlow instance;
    private GUIStyle buttonStyle;
    private GUIStyle titleStyle;
    private GUIStyle panelStyle;
    private bool stylesReady;
    private bool isLoading;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (instance != null) return;

        var flowObject = new GameObject("SpaceStationSceneFlow");
        instance = flowObject.AddComponent<SpaceStationSceneFlow>();
        DontDestroyOnLoad(flowObject);
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        if (isLoading) return;

        // Na ISS, ESC retorna ao sistema solar. Na cena espacial, não interfere
        // nos controles de foco e câmera já existentes.
        if (SceneManager.GetActiveScene().name == StationScene &&
            Input.GetKeyDown(KeyCode.Escape))
        {
            LoadScene(SolarScene);
        }
    }

    private void OnGUI()
    {
        // A interface IMGUI é uma navegação provisória para desktop.
        // Em VR, a navegação deverá ser apresentada em um Canvas World Space/XR.
        if (XRSettings.isDeviceActive) return;

        string scene = SceneManager.GetActiveScene().name;
        if (scene != SolarScene && scene != StationScene) return;

        EnsureStyles();

        const float panelWidth = 220f;
        const float panelHeight = 104f;
        var panel = new Rect(Screen.width - panelWidth - 18f, 18f, panelWidth, panelHeight);

        GUI.Box(panel, GUIContent.none, panelStyle);

        GUILayout.BeginArea(new Rect(panel.x + 12f, panel.y + 9f, panel.width - 24f, panel.height - 18f));
        GUILayout.Label(scene == SolarScene ? "EXPLORAÇÃO ESPACIAL" : "ESTAÇÃO ESPACIAL ISS", titleStyle);

        if (isLoading)
        {
            GUILayout.Label("Carregando ambiente...", titleStyle);
        }
        else if (scene == SolarScene)
        {
            if (GUILayout.Button("VISITAR ESTAÇÃO  →", buttonStyle))
                LoadScene(StationScene);
        }
        else
        {
            if (GUILayout.Button("←  VOLTAR AO ESPAÇO", buttonStyle))
                LoadScene(SolarScene);
            GUILayout.Label("ESC: retornar ao sistema solar", titleStyle);
        }

        GUILayout.EndArea();
    }

    private void LoadScene(string sceneName)
    {
        if (isLoading) return;

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError(
                $"A cena '{sceneName}' não está nas Build Settings. " +
                "Verifique Project Settings > Build Profiles > Scene List.");
            return;
        }

        isLoading = true;
        SceneManager.LoadSceneAsync(sceneName);
    }

    private void EnsureStyles()
    {
        if (stylesReady) return;

        panelStyle = new GUIStyle(GUI.skin.box)
        {
            normal = { background = MakeTexture(new Color(0.025f, 0.07f, 0.13f, 0.92f)) },
            border = new RectOffset(1, 1, 1, 1)
        };

        titleStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 11,
            alignment = TextAnchor.MiddleCenter,
            normal = { textColor = new Color(0.72f, 0.86f, 1f) },
            wordWrap = true
        };

        buttonStyle = new GUIStyle(GUI.skin.button)
        {
            fontSize = 12,
            fontStyle = FontStyle.Bold,
            fixedHeight = 38,
            normal = { textColor = Color.white, background = MakeTexture(new Color(0.08f, 0.32f, 0.55f, 1f)) },
            hover = { textColor = Color.white, background = MakeTexture(new Color(0.12f, 0.43f, 0.70f, 1f)) }
        };

        stylesReady = true;
    }

    private static Texture2D MakeTexture(Color color)
    {
        var texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, color);
        texture.Apply();
        return texture;
    }
}
