using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR;

/// <summary>
/// Navegação entre o sistema solar e o interior da ISS.
/// O controlador persiste durante as trocas de cena.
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

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        isLoading = false;
    }

    private void OnGUI()
    {
        // Interface desktop provisória. A interface VR será criada em Canvas
        // World Space com interações XR, sem depender de IMGUI.
        if (XRSettings.isDeviceActive) return;

        string scene = SceneManager.GetActiveScene().name;
        if (scene != SolarScene && scene != StationScene) return;

        EnsureStyles();

        const float panelWidth = 236f;
        const float panelHeight = 112f;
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
            GUILayout.Label("WASD: mover  •  Mouse: olhar", titleStyle);
            GUILayout.Label("Shift: cursor  •  Espaço: correr", titleStyle);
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
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        if (operation == null)
        {
            isLoading = false;
            Debug.LogError($"Não foi possível iniciar o carregamento da cena '{sceneName}'.");
        }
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
