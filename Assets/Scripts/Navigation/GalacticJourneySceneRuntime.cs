using System;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

/// <summary>
/// Hierarquia completa da terceira cena. O arquivo ViagemGalactica.unity
/// já existe no projeto; este componente materializa os objetos 3D da missão
/// quando a cena abre no Editor e mantém a mesma construção em execução.
/// </summary>
[ExecuteAlways]
[DisallowMultipleComponent]
public sealed class GalacticJourneySceneRuntime : MonoBehaviour
{
    private const string GeneratedRootName = "CENA 3 — Mundo Galáctico";

    private const int CurrentGeneratedVersion = 6;

    [Header("Escala da missão")]
    [SerializeField] private float earthOrbit = 560f;
    [SerializeField] private float plutoOrbit = 3400f;
    [SerializeField, HideInInspector] private int generatedVersion;

    private bool building;

    private void OnEnable()
    {
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            EditorApplication.delayCall += BuildInEditor;
            return;
        }
#endif
        EnsureWorld();
    }

#if UNITY_EDITOR
    private void OnDisable()
    {
        EditorApplication.delayCall -= BuildInEditor;
    }

    private void BuildInEditor()
    {
        if (this == null || Application.isPlaying || !gameObject.scene.IsValid())
            return;
        if (gameObject.scene.path != "Assets/Scenes/ViagemGalactica.unity")
            return;

        // Corrige as configurações de importação antes de reconstruir os materiais.
        NormalizeSolarTextureImportSettings();

        EnsureWorld();
        EditorSceneManager.MarkSceneDirty(gameObject.scene);
        EditorSceneManager.SaveScene(gameObject.scene);
        AssetDatabase.SaveAssets();
    }
#endif

    private void Awake()
    {
        EnsureWorld();
    }

    private void EnsureWorld()
    {
        if (building)
            return;

        Transform existingWorld = transform.Find(GeneratedRootName);

        // Migração única: remove os objetos criados com os shaders antigos
        // e reconstrói a cena com materiais compatíveis com URP High Fidelity.
        if (existingWorld != null && generatedVersion < CurrentGeneratedVersion)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
                UnityEngine.Object.DestroyImmediate(existingWorld.gameObject);
            else
                UnityEngine.Object.Destroy(existingWorld.gameObject);
#else
            UnityEngine.Object.Destroy(existingWorld.gameObject);
#endif
            existingWorld = null;
        }

        if (existingWorld != null)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                SpaceEnvironmentBuilder.CreateStarfieldCube(
                    "Fundo Estrelado — Viagem Galáctica", 9000f, "ViagemGalactica");
            }
#endif
            return;
        }

        building = true;
        try
        {
            BuildWorld();
            generatedVersion = CurrentGeneratedVersion;
#if UNITY_EDITOR
            if (!Application.isPlaying)
                EditorUtility.SetDirty(this);
#endif
        }
        finally
        {
            building = false;
        }
    }

    private void BuildWorld()
    {
        GameObject world = new GameObject(GeneratedRootName);
        world.transform.SetParent(transform, false);

        Material orbitMaterial = MakeMaterial("Orbit_Magenta", new Color(0.82f, 0.12f, 1f), true);
        Material routeMaterial = MakeMaterial("Route_Cyan", new Color(0.16f, 0.82f, 1f), true);
        // O Sol usa URP/Unlit: a superfície solar não pode depender da luz da própria cena.
        Material sunMaterial = MakeMaterial("Sun_Emissive", Color.white, true);
        Material rockMaterial = MakeMaterial("Asteroid_Rock", new Color(0.25f, 0.28f, 0.34f), false);

        TryApplyTexture(sunMaterial, "2k_sun.jpg");
        GameObject sun = CreateSphere("Sol", Vector3.zero, 92f, sunMaterial, world.transform);
        Light sunLight = new GameObject("Luz do Sol").AddComponent<Light>();
        sunLight.transform.SetParent(world.transform, false);
        // A escala orbital usa centenas/milhares de unidades. Uma Point Light
        // perde intensidade com o quadrado da distância e deixava os planetas escuros.
        // A luz direcional representa os raios quase paralelos do Sol neste sistema.
        sunLight.type = LightType.Directional;
        sunLight.color = new Color(1f, 0.94f, 0.82f);
        sunLight.intensity = 1.35f;
        Vector3 sunlightDirection = new Vector3(-0.9510565f, 0f, 0.3090170f);
        sunLight.transform.rotation = Quaternion.LookRotation(sunlightDirection, Vector3.up);
        sunLight.shadows = LightShadows.None;

        CreatePlanet(world.transform, "Mercúrio", 210f, -18f, 14f, new Color(0.45f, 0.43f, 0.41f), orbitMaterial);
        CreatePlanet(world.transform, "Vênus", 350f, 65f, 21f, new Color(0.78f, 0.55f, 0.31f), orbitMaterial);
        Transform earth = CreatePlanet(world.transform, "Terra", earthOrbit, 162f, 24f, new Color(0.12f, 0.36f, 0.78f), orbitMaterial);
        CreatePlanet(world.transform, "Marte", 760f, 235f, 17f, new Color(0.72f, 0.25f, 0.15f), orbitMaterial);
        CreatePlanet(world.transform, "Júpiter", 1280f, -42f, 58f, new Color(0.68f, 0.48f, 0.32f), orbitMaterial);
        Transform saturn = CreatePlanet(world.transform, "Saturno", 1800f, 118f, 49f, new Color(0.78f, 0.68f, 0.46f), orbitMaterial);
        CreateSaturnRings(saturn, 76f, 112f, orbitMaterial);
        CreatePlanet(world.transform, "Urano", 2420f, 208f, 35f, new Color(0.32f, 0.72f, 0.82f), orbitMaterial);
        CreatePlanet(world.transform, "Netuno", 2920f, -92f, 34f, new Color(0.15f, 0.29f, 0.82f), orbitMaterial);
        Transform pluto = CreatePlanet(world.transform, "Plutão", plutoOrbit, 202f, 12f, new Color(0.62f, 0.54f, 0.48f), orbitMaterial);

        Material moonMaterial = MakeMaterial(
            "Moon_Surface", new Color(0.60f, 0.62f, 0.66f), false);
        TryApplyTexture(moonMaterial, "2k_moon.jpg");
        CreateSphere("Lua", earth.position + new Vector3(34f, 12f, 24f), 9f,
            moonMaterial, world.transform);

        CreateProceduralISS(earth.position + new Vector3(-35f, 18f, -24f), world.transform);
        Vector3 directionToPluto = (pluto.position - earth.position).normalized;
        Vector3 shipStart = earth.position + directionToPluto * 92f + Vector3.up * 24f;
        GameObject ship = CreateProceduralShip(shipStart, directionToPluto, world.transform);

        LineRenderer nav = CreateLine("Rota de navegação — destino ativo", routeMaterial,
            3.5f, 0.8f, world.transform);
        nav.positionCount = 2;
        nav.SetPosition(0, ship.transform.position);
        nav.SetPosition(1, pluto.position);

        GalacticFlightController flight = ship.AddComponent<GalacticFlightController>();
        flight.maxSpeed = 190f;
        flight.acceleration = 92f;
        flight.braking = 210f;
        flight.driftDeceleration = 5f;
        flight.boostMultiplier = 2.4f;
        flight.waypointRadius = 145f;
        flight.Configure(pluto, sun.transform, nav);

        CreateAsteroidBelt(world.transform, rockMaterial);
        CreateStars(world.transform);
        CreateCamera(ship.transform, world.transform);

#if UNITY_EDITOR
        SpaceEnvironmentBuilder.CreateStarfieldCube(
            "Fundo Estrelado — Viagem Galáctica", 9000f, "ViagemGalactica");
        AssetDatabase.SaveAssets();
#endif
    }

    private Transform CreatePlanet(Transform parent, string name, float radius, float angle,
        float diameter, Color fallbackColor, Material orbitMaterial)
    {
        float radians = angle * Mathf.Deg2Rad;
        Vector3 position = new Vector3(Mathf.Cos(radians) * radius, 0f, Mathf.Sin(radians) * radius);
        // A Terra recebe uma emissão suave mapeada pela mesma textura para que o lado
        // noturno continue legível na vista Scene/Game sem apagar o relevo da luz solar.
        Material material = MakeMaterial("Planet_" + SafeName(name), fallbackColor, false, name == "Terra");
        TryApplyTexture(material, TextureName(name));

        CreateOrbit(parent, radius, orbitMaterial, "Órbita de " + name);
        return CreateSphere(name, position, diameter, material, parent).transform;
    }

    private static string TextureName(string name)
    {
        switch (name)
        {
            case "Mercúrio": return "2k_mercury.jpg";
            case "Vênus": return "2k_venus_surface.jpg";
            case "Terra": return "2k_earth_daymap.jpg";
            case "Marte": return "2k_mars.jpg";
            case "Júpiter": return "2k_jupiter.jpg";
            case "Saturno": return "2k_saturn.jpg";
            case "Urano": return "2k_uranus.jpg";
            case "Netuno": return "2k_neptune.jpg";
            default: return string.Empty;
        }
    }

    private static string SafeName(string name)
    {
        return name.Replace("ú", "u").Replace("ê", "e").Replace("ó", "o").Replace("í", "i")
            .Replace(" ", "_").Replace("/", "_");
    }

    private static GameObject CreateSphere(string name, Vector3 position, float diameter,
        Material material, Transform parent)
    {
        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sphere.name = name;
        sphere.transform.SetParent(parent, true);
        sphere.transform.position = position;
        sphere.transform.localScale = Vector3.one * diameter;
        Renderer renderer = sphere.GetComponent<Renderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
        return sphere;
    }

    private static void CreateOrbit(Transform parent, float radius, Material material, string name)
    {
        GameObject lineObject = new GameObject(name);
        lineObject.transform.SetParent(parent, false);
        LineRenderer line = lineObject.AddComponent<LineRenderer>();
        line.useWorldSpace = false;
        line.loop = true;
        line.positionCount = 128;
        line.widthMultiplier = 1.2f;
        line.sharedMaterial = material;
        line.startColor = new Color(0.78f, 0.17f, 1f, 0.8f);
        line.endColor = line.startColor;
        for (int i = 0; i < 128; i++)
        {
            float a = i / 128f * Mathf.PI * 2f;
            line.SetPosition(i, new Vector3(Mathf.Cos(a) * radius, 0f, Mathf.Sin(a) * radius));
        }
    }

    private static void CreateSaturnRings(Transform saturn, float inner, float outer, Material material)
    {
        GameObject rings = new GameObject("Anéis de Saturno");
        rings.transform.SetParent(saturn, false);
        MeshFilter filter = rings.AddComponent<MeshFilter>();
        MeshRenderer renderer = rings.AddComponent<MeshRenderer>();

#if UNITY_EDITOR
        const string meshPath = "Assets/Models/Journey/Saturn_Rings_Procedural.asset";
        EnsureFolder("Assets/Models/Journey");
        Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
        if (mesh == null)
        {
            mesh = new Mesh { name = "Saturn_Rings_Procedural" };
            AssetDatabase.CreateAsset(mesh, meshPath);
        }
        else
        {
            mesh.Clear();
        }
#else
        Mesh mesh = new Mesh { name = "Saturn_Rings_Procedural" };
#endif
        const int segments = 144;
        Vector3[] vertices = new Vector3[(segments + 1) * 2];
        int[] triangles = new int[segments * 6];
        for (int i = 0; i <= segments; i++)
        {
            float a = i / (float)segments * Mathf.PI * 2f;
            Vector3 radial = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            vertices[i * 2] = radial * inner;
            vertices[i * 2 + 1] = radial * outer;
            if (i == segments) continue;
            int t = i * 6;
            int v = i * 2;
            triangles[t] = v; triangles[t + 1] = v + 2; triangles[t + 2] = v + 1;
            triangles[t + 3] = v + 1; triangles[t + 4] = v + 2; triangles[t + 5] = v + 3;
        }
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        filter.sharedMesh = mesh;
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        rings.transform.localRotation = Quaternion.Euler(25f, 0f, 12f);
#if UNITY_EDITOR
        EditorUtility.SetDirty(mesh);
#endif
    }

    private static void CreateProceduralISS(Vector3 position, Transform parent)
    {
        GameObject iss = new GameObject("ISS — Estação de partida");
        iss.transform.SetParent(parent, false);
        iss.transform.position = position;
        Material metal = MakeMaterial("ISS_Silver", new Color(0.72f, 0.78f, 0.84f), false);
        Material solar = MakeMaterial("ISS_Solar_Panels", new Color(0.06f, 0.18f, 0.43f), false);

        CreateCube("Módulo central ISS", position, new Vector3(34f, 7f, 8f), metal, iss.transform);
        CreateCube("Treliça principal", position + Vector3.up * 2f, new Vector3(76f, 2f, 2f), metal, iss.transform);
        CreateCube("Painel solar esquerdo", position + Vector3.up * 2f + Vector3.left * 48f,
            new Vector3(24f, 1f, 28f), solar, iss.transform);
        CreateCube("Painel solar direito", position + Vector3.up * 2f + Vector3.right * 48f,
            new Vector3(24f, 1f, 28f), solar, iss.transform);
        CreateSphere("Módulo habitável ISS", position + Vector3.up * 1f, 14f, metal, iss.transform);
    }

    private static GameObject CreateProceduralShip(Vector3 position, Vector3 direction, Transform parent)
    {
        GameObject root = new GameObject("Módulo de viagem — nave 3D");
        root.transform.SetParent(parent, false);
        root.transform.position = position;
        root.transform.rotation = Quaternion.LookRotation(direction, Vector3.up);

        Material hull = MakeMaterial("Ship_Titanium", new Color(0.68f, 0.75f, 0.83f), false);
        Material glass = MakeMaterial("Ship_Cockpit", new Color(0.12f, 0.70f, 0.88f), true);
        Material engine = MakeMaterial("Ship_Engine", new Color(0.12f, 0.42f, 1f), true);

        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = "Fuselagem do módulo";
        body.transform.SetParent(root.transform, false);
        body.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        body.transform.localScale = new Vector3(5.5f, 15f, 5.5f);
        body.GetComponent<Renderer>().sharedMaterial = hull;

        GameObject cockpit = CreateSphere("Cabine panorâmica", position + direction * 14f + Vector3.up * 1.2f,
            8f, glass, root.transform);
        cockpit.transform.localPosition = new Vector3(0f, 1.2f, 12f);

        CreateCube("Asa solar esquerda", position, new Vector3(34f, 0.8f, 12f), hull, root.transform)
            .transform.localPosition = new Vector3(-24f, 0f, 0f);
        CreateCube("Asa solar direita", position, new Vector3(34f, 0.8f, 12f), hull, root.transform)
            .transform.localPosition = new Vector3(24f, 0f, 0f);
        CreateCube("Módulo de propulsão", position - direction * 13f,
            new Vector3(8f, 8f, 8f), engine, root.transform).transform.localPosition = new Vector3(0f, 0f, -17f);
        return root;
    }

    private static GameObject CreateCube(string name, Vector3 worldPosition, Vector3 scale,
        Material material, Transform parent)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = name;
        cube.transform.SetParent(parent, true);
        cube.transform.position = worldPosition;
        cube.transform.localScale = scale;
        cube.GetComponent<Renderer>().sharedMaterial = material;
        return cube;
    }

    private static void CreateAsteroidBelt(Transform parent, Material material)
    {
        GameObject belt = new GameObject("Cinturão de asteroides");
        belt.transform.SetParent(parent, false);
        const int count = 120;
        for (int i = 0; i < count; i++)
        {
            float a = i * 2.39996323f;
            float r = 930f + (i % 17) * 5.2f;
            Vector3 position = new Vector3(Mathf.Cos(a) * r, ((i % 9) - 4) * 4f, Mathf.Sin(a) * r);
            GameObject asteroid = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            asteroid.name = "Asteroide " + (i + 1).ToString("000");
            asteroid.transform.SetParent(belt.transform, false);
            asteroid.transform.localPosition = position;
            float size = 3.5f + (i % 6) * 0.8f;
            asteroid.transform.localScale = new Vector3(size * 1.4f, size, size * 0.7f);
            asteroid.GetComponent<Renderer>().sharedMaterial = material;
        }
    }

    private static void CreateStars(Transform parent)
    {
        GameObject stars = new GameObject("Estrelas distantes");
        stars.transform.SetParent(parent, false);
        ParticleSystem system = stars.AddComponent<ParticleSystem>();
        var main = system.main;
        main.loop = true;
        main.playOnAwake = true;
        main.maxParticles = 2600;
        main.startLifetime = 1000f;
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.8f, 2.6f);
        main.startColor = new Color(0.82f, 0.90f, 1f, 1f);
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        var emission = system.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)2400) });
        var shape = system.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 4800f;
        shape.radiusThickness = 1f;
        var renderer = stars.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.material = MakeMaterial("Star_Particles", Color.white, true);
        system.Play(true);
    }

    private static void CreateCamera(Transform target, Transform parent)
    {
        GameObject cameraObject = new GameObject("Main Camera — perseguição");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.SetParent(parent, false);
        cameraObject.transform.position = target.position + new Vector3(0f, 18f, -55f);
        cameraObject.transform.LookAt(target.position + target.forward * 24f);
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.003f, 0.006f, 0.025f);
        camera.fieldOfView = 68f;
        camera.nearClipPlane = 0.15f;
        camera.farClipPlane = 26000f;
        camera.allowHDR = true;
        cameraObject.AddComponent<AudioListener>();
        GalacticFlightCamera follow = cameraObject.AddComponent<GalacticFlightCamera>();
        follow.target = target;
        follow.localOffset = new Vector3(0f, 18f, -55f);
        follow.followSmoothness = 4f;
        follow.lookAhead = 24f;
    }

    private static LineRenderer CreateLine(string name, Material material, float startWidth,
        float endWidth, Transform parent)
    {
        GameObject lineObject = new GameObject(name);
        lineObject.transform.SetParent(parent, false);
        LineRenderer line = lineObject.AddComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.widthMultiplier = 1f;
        line.startWidth = startWidth;
        line.endWidth = endWidth;
        line.sharedMaterial = material;
        line.startColor = new Color(0.18f, 0.83f, 1f, 0.92f);
        line.endColor = new Color(0.18f, 0.83f, 1f, 0.20f);
        line.numCapVertices = 4;
        return line;
    }

    private static Material MakeMaterial(string key, Color color, bool unlit, bool emission = false)
    {
        // O projeto Metaverso usa URP High Fidelity (GraphicsSettings/QualitySettings).
        // Não use shaders HDRP aqui: eles aparecem em magenta sob URP.
        string shaderName = unlit ? "Universal Render Pipeline/Unlit" : "Universal Render Pipeline/Lit";
        Shader shader = Shader.Find(shaderName);
        if (shader == null)
            shader = Shader.Find(unlit ? "Unlit/Color" : "Standard");
        if (shader == null)
            throw new InvalidOperationException("Shader compatível não encontrado: " + shaderName);

#if UNITY_EDITOR
        string folder = "Assets/Materials/GalacticJourney";
        EnsureFolder(folder);
        string path = folder + "/" + SafeName(key) + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(shader) { name = key };
            AssetDatabase.CreateAsset(material, path);
        }
        else if (material.shader != shader)
        {
            material.shader = shader;
        }
#else
        Material material = new Material(shader) { name = key };
#endif
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        if (material.HasProperty("_BaseMap")) material.SetTexture("_BaseMap", null);
        if (material.HasProperty("_Color")) material.SetColor("_Color", color);
        if (emission)
        {
            material.EnableKeyword("_EMISSION");
            if (material.HasProperty("_EmissionColor")) material.SetColor("_EmissionColor", color * 3.2f);
        }
#if UNITY_EDITOR
        EditorUtility.SetDirty(material);
#endif
        return material;
    }

#if UNITY_EDITOR
    private static readonly string[] SolarTexturePaths =
    {
        "Assets/Textures/Planets/Mercury/2k_mercury.jpg",
        "Assets/Textures/Planets/Venus/2k_venus_surface.jpg",
        "Assets/Textures/Planets/Earth/2k_earth_daymap.jpg",
        "Assets/Textures/Planets/Mars/2k_mars.jpg",
        "Assets/Textures/Planets/Jupiter/2k_jupiter.jpg",
        "Assets/Textures/Planets/Saturn/2k_saturn.jpg",
        "Assets/Textures/Planets/Uranus/2k_uranus.jpg",
        "Assets/Textures/Planets/Neptune/2k_neptune.jpg",
        "Assets/Textures/Sun/2k_sun.jpg",
        "Assets/Textures/Satellites/Moon/2k_moon.jpg"
    };

    private static void NormalizeSolarTextureImportSettings()
    {
        foreach (string texturePath in SolarTexturePaths)
        {
            TextureImporter importer = AssetImporter.GetAtPath(texturePath) as TextureImporter;
            if (importer == null)
            {
                Debug.LogWarning("[Viagem Galáctica] Textura não encontrada para importação: " + texturePath);
                continue;
            }

            bool changed = false;

            if (importer.textureType != TextureImporterType.Default)
            {
                importer.textureType = TextureImporterType.Default;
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

            if (importer.wrapMode != TextureWrapMode.Repeat)
            {
                importer.wrapMode = TextureWrapMode.Repeat;
                changed = true;
            }

            if (importer.filterMode != FilterMode.Bilinear)
            {
                importer.filterMode = FilterMode.Bilinear;
                changed = true;
            }

            if (importer.anisoLevel != 4)
            {
                importer.anisoLevel = 4;
                changed = true;
            }

            if (changed)
                importer.SaveAndReimport();
        }
    }
#endif

    private static string TexturePath(string filename)
    {
        switch (filename)
        {
            case "2k_mercury.jpg": return "Assets/Textures/Planets/Mercury/2k_mercury.jpg";
            case "2k_venus_surface.jpg": return "Assets/Textures/Planets/Venus/2k_venus_surface.jpg";
            case "2k_earth_daymap.jpg": return "Assets/Textures/Planets/Earth/2k_earth_daymap.jpg";
            case "2k_mars.jpg": return "Assets/Textures/Planets/Mars/2k_mars.jpg";
            case "2k_jupiter.jpg": return "Assets/Textures/Planets/Jupiter/2k_jupiter.jpg";
            case "2k_saturn.jpg": return "Assets/Textures/Planets/Saturn/2k_saturn.jpg";
            case "2k_uranus.jpg": return "Assets/Textures/Planets/Uranus/2k_uranus.jpg";
            case "2k_neptune.jpg": return "Assets/Textures/Planets/Neptune/2k_neptune.jpg";
            case "2k_sun.jpg": return "Assets/Textures/Sun/2k_sun.jpg";
            case "2k_moon.jpg": return "Assets/Textures/Satellites/Moon/2k_moon.jpg";
            default: return string.Empty;
        }
    }

    private static void TryApplyTexture(Material material, string filename)
    {
#if UNITY_EDITOR
        if (material == null || string.IsNullOrEmpty(filename))
            return;

        string path = TexturePath(filename);
        if (string.IsNullOrEmpty(path))
        {
            Debug.LogWarning("[Viagem Galáctica] Não existe caminho configurado para: " + filename);
            return;
        }

        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (texture == null)
        {
            Debug.LogError("[Viagem Galáctica] Não foi possível carregar a textura: " + path);
            return;
        }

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

        if (material.HasProperty("_UnlitColorMap"))
        {
            material.SetTexture("_UnlitColorMap", texture);
            assigned = true;
        }

        if (!assigned)
        {
            Debug.LogWarning("[Viagem Galáctica] O material não possui propriedade de textura compatível: " + material.name);
            return;
        }

        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", Color.white);

        if (material.HasProperty("_Color"))
            material.SetColor("_Color", Color.white);

        if (material.name == "Planet_Terra")
        {
            if (material.HasProperty("_EmissionMap"))
                material.SetTexture("_EmissionMap", texture);

            material.EnableKeyword("_EMISSION");

            if (material.HasProperty("_EmissionColor"))
                material.SetColor("_EmissionColor", Color.white * 0.18f);

            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
        }

        EditorUtility.SetDirty(material);
        Debug.Log("[Viagem Galáctica] Textura aplicada: " + filename + " -> " + material.name);
#endif
    }

#if UNITY_EDITOR
    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = System.IO.Path.GetDirectoryName(path)?.Replace("\\", "/");
        string folder = System.IO.Path.GetFileName(path);
        if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
            EnsureFolder(parent);
        if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(path))
            AssetDatabase.CreateFolder(parent, folder);
    }
#endif

    private static string PathWithoutExtension(string file)
    {
        return System.IO.Path.GetFileNameWithoutExtension(file);
    }
}
