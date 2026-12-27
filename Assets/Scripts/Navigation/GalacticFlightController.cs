using UnityEngine;

/// <summary>
/// Controle de voo para o módulo de exploração: saída da ISS, aproximação de Plutão
/// e percurso de retorno em direção ao Sol.
/// Implementa movimento arcade com aceleração, inércia, frenagem e turbo.
/// </summary>
public sealed class GalacticFlightController : MonoBehaviour
{
    [Header("Destino da missão")]
    [SerializeField] private Transform plutoTarget;
    [SerializeField] private Transform sunTarget;
    [SerializeField] private LineRenderer navigationLine;

    [Header("Voo")]
    [Min(1f)] public float maxSpeed = 160f;
    [Min(1f)] public float acceleration = 85f;
    [Min(1f)] public float braking = 180f;
    [Min(0f)] public float driftDeceleration = 5f;
    [Min(1f)] public float boostMultiplier = 2.2f;

    [Header("Direção")]
    [Min(1f)] public float yawSpeed = 65f;
    [Min(1f)] public float pitchSpeed = 48f;
    [Min(1f)] public float rollSpeed = 85f;
    [Min(0.1f)] public float mouseSensitivity = 2.2f;
    [Range(10f, 85f)] public float pitchLimit = 70f;
    [Min(1f)] public float waypointRadius = 125f;

    private float currentSpeed;
    private float yaw;
    private float pitch;
    private float roll;
    private bool cursorCaptured;
    private bool reachedPluto;
    private bool missionCompleted;
    private float notificationUntil;
    private string notification = "Módulo liberado. Rota definida: Plutão.";

    private GUIStyle panelStyle;
    private GUIStyle titleStyle;
    private GUIStyle bodyStyle;
    private bool stylesReady;

    public void Configure(Transform pluto, Transform sun, LineRenderer routeLine)
    {
        plutoTarget = pluto;
        sunTarget = sun;
        navigationLine = routeLine;
    }

    private void Start()
    {
        Vector3 euler = transform.eulerAngles;
        yaw = euler.y;
        pitch = NormalizeAngle(euler.x);
        roll = NormalizeAngle(euler.z);
        SetCursorCaptured(false);
    }

    private void Update()
    {
        HandleCursor();
        HandleRotation();
        HandleThrottle();
        UpdateMission();
        UpdateNavigationLine();
    }

    private void HandleCursor()
    {
        if (Input.GetMouseButtonDown(0))
            SetCursorCaptured(true);

        if (Input.GetKeyDown(KeyCode.Escape))
            SetCursorCaptured(false);
    }

    private void HandleRotation()
    {
        float dt = Time.deltaTime;
        float yawInput = 0f;
        float pitchInput = 0f;
        float rollInput = 0f;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) yawInput -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) yawInput += 1f;
        if (Input.GetKey(KeyCode.R) || Input.GetKey(KeyCode.UpArrow)) pitchInput += 1f;
        if (Input.GetKey(KeyCode.F) || Input.GetKey(KeyCode.DownArrow)) pitchInput -= 1f;
        if (Input.GetKey(KeyCode.Q)) rollInput -= 1f;
        if (Input.GetKey(KeyCode.E)) rollInput += 1f;

        yaw += yawInput * yawSpeed * dt;
        pitch += pitchInput * pitchSpeed * dt;
        roll += rollInput * rollSpeed * dt;

        if (cursorCaptured)
        {
            yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
            pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        }

        pitch = Mathf.Clamp(pitch, -pitchLimit, pitchLimit);

        if (Mathf.Abs(rollInput) < 0.01f)
            roll = Mathf.MoveTowards(roll, 0f, rollSpeed * 0.32f * dt);

        transform.rotation = Quaternion.Euler(pitch, yaw, roll);
    }

    private void HandleThrottle()
    {
        float dt = Time.deltaTime;
        bool accelerating = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
        bool brakingNow = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
        bool boosting = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.Space);

        if (missionCompleted)
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, braking * dt);
        }
        else if (brakingNow)
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, braking * dt);
        }
        else if (accelerating)
        {
            float targetSpeed = maxSpeed * (boosting ? boostMultiplier : 1f);
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, acceleration * (boosting ? 1.35f : 1f) * dt);
        }
        else
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, driftDeceleration * dt);
        }

        transform.position += transform.forward * (currentSpeed * dt);
    }

    private void UpdateMission()
    {
        if (plutoTarget == null || sunTarget == null)
            return;

        if (!reachedPluto && Vector3.Distance(transform.position, plutoTarget.position) <= waypointRadius)
        {
            reachedPluto = true;
            notification = "Plutão alcançado. Nova rota: retornar ao Sol.";
            notificationUntil = Time.time + 9f;
        }

        if (reachedPluto && !missionCompleted &&
            Vector3.Distance(transform.position, sunTarget.position) <= waypointRadius)
        {
            missionCompleted = true;
            notification = "Missão concluída: retorno ao Sol.";
            notificationUntil = Time.time + 30f;
        }
    }

    private void UpdateNavigationLine()
    {
        if (navigationLine == null)
            return;

        Transform destination = reachedPluto ? sunTarget : plutoTarget;
        if (destination == null)
            return;

        navigationLine.positionCount = 2;
        navigationLine.SetPosition(0, transform.position);
        navigationLine.SetPosition(1, destination.position);
    }

    private void OnGUI()
    {
        EnsureStyles();

        const float width = 340f;
        const float height = 178f;
        Rect panel = new Rect(18f, 18f, width, height);
        GUI.Box(panel, GUIContent.none, panelStyle);

        GUILayout.BeginArea(new Rect(panel.x + 14f, panel.y + 10f, panel.width - 28f, panel.height - 20f));
        GUILayout.Label("MISSÃO DE EXPLORAÇÃO", titleStyle);
        GUILayout.Space(5f);

        string phase = missionCompleted
            ? "DESTINO: SOL — MISSÃO CONCLUÍDA"
            : reachedPluto
                ? "ETAPA 2: PLUTÃO  →  SOL"
                : "ETAPA 1: ISS  →  PLUTÃO";

        GUILayout.Label(phase, bodyStyle);

        Transform destination = reachedPluto ? sunTarget : plutoTarget;
        float distance = destination != null ? Vector3.Distance(transform.position, destination.position) : 0f;
        GUILayout.Label("Velocidade: " + currentSpeed.ToString("F0") + " unidades/s", bodyStyle);
        GUILayout.Label("Distância do destino: " + FormatDistance(distance), bodyStyle);

        GUILayout.Space(4f);
        GUILayout.Label("W: acelerar   S: frear   Shift/Espaço: turbo", bodyStyle);
        GUILayout.Label("Mouse: direção   A/D: virar   R/F: inclinar", bodyStyle);
        GUILayout.Label("Q/E: rolar   Esc: liberar mouse", bodyStyle);

        if (Time.time < notificationUntil || missionCompleted)
        {
            GUILayout.Space(4f);
            GUILayout.Label(notification, titleStyle);
        }
        GUILayout.EndArea();
    }

    private void EnsureStyles()
    {
        if (stylesReady)
            return;

        panelStyle = new GUIStyle(GUI.skin.box)
        {
            normal = { background = MakeTexture(new Color(0.015f, 0.035f, 0.075f, 0.88f)) }
        };

        titleStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 15,
            fontStyle = FontStyle.Bold,
            normal = { textColor = new Color(0.35f, 0.88f, 1f) },
            wordWrap = true
        };

        bodyStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 12,
            normal = { textColor = new Color(0.88f, 0.93f, 1f) },
            wordWrap = true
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

    private static string FormatDistance(float distance)
    {
        return distance >= 1000f
            ? (distance / 1000f).ToString("F2") + " mil"
            : distance.ToString("F0");
    }

    private static float NormalizeAngle(float angle)
    {
        return angle > 180f ? angle - 360f : angle;
    }

    private void SetCursorCaptured(bool captured)
    {
        cursorCaptured = captured;
        Cursor.lockState = captured ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !captured;
    }

    private void OnDisable()
    {
        SetCursorCaptured(false);
    }
}
