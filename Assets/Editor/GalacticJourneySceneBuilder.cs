#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Cria a terceira cena do Metaverso usando o módulo cargueiro do pacote Scenes.zip.
/// Menu: Metaverso > Construir cena de viagem galáctica.
/// </summary>
public static class GalacticJourneySceneBuilder
{
    private const string ScenePath = "Assets/Scenes/ViagemGalactica.unity";
    private const string ShipPath = "Assets/Cargo Ship/Space_Cargo_Ship_FBX.fbx";
    private const string StationPath = "Assets/Models/ISS/ISS_Exterior.prefab";

    private struct PlanetDefinition
    {
        public string Name;
        public float OrbitRadius;
        public float Angle;
        public float Diameter;
        public string MaterialPath;

        public PlanetDefinition(string name, float orbitRadius, float angle, float diameter, string materialPath)
        {
            Name = name;
            OrbitRadius = orbitRadius;
            Angle = angle;
            Diameter = diameter;
            MaterialPath = materialPath;
        }
    }

    [MenuItem("Metaverso/Construir cena de viagem galáctica", priority = 20)]
    public static void BuildScene()
    {
        GameObject shipAsset = AssetDatabase.LoadAssetAtPath<GameObject>(ShipPath);
        if (shipAsset == null)
        {
            EditorUtility.DisplayDialog(
                "Modelo da nave não encontrado",
                "Importe primeiro o pacote Metaverso_CargoShip_Assets.zip para o projeto. " +
                "O modelo esperado é: " + ShipPath,
                "OK");
            return;
        }

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        EnsureFolder("Assets/Materials/Journey");
        EnsureFolder("Assets/Models/Journey");
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.055f, 0.075f, 0.12f);
        RenderSettings.reflectionIntensity = 0.15f;
        RenderSettings.fog = false;
        RenderSettings.skybox = null;
        SpaceEnvironmentBuilder.CreateStarfieldCube(
            "Fundo Estrelado — Viagem Galáctica",
            9000f,
            "ViagemGalactica");

        Material sunMaterial = CreateMaterial(
            "Assets/Materials/Journey/Sun_Emissive.mat",
            "Universal Render Pipeline/Unlit",
            new Color(1f, 0.72f, 0.18f),
            true);
        ApplySurfaceMap(sunMaterial, "Assets/Textures/Sun/2k_sun.jpg");
        Material orbitMaterial = CreateMaterial(
            "Assets/Materials/Journey/Orbit_Magenta.mat",
            "Universal Render Pipeline/Unlit",
            new Color(0.82f, 0.12f, 1f),
            false);
        Material routeMaterial = CreateMaterial(
            "Assets/Materials/Journey/Route_Cyan.mat",
            "Universal Render Pipeline/Unlit",
            new Color(0.18f, 0.85f, 1f),
            false);
        Material plutoMaterial = CreateMaterial(
            "Assets/Materials/Journey/Pluto_Surface.mat",
            "Universal Render Pipeline/Lit",
            new Color(0.62f, 0.56f, 0.50f),
            false);
        Material asteroidMaterial = CreateMaterial(
            "Assets/Materials/Journey/Asteroid_Surface.mat",
            "Universal Render Pipeline/Lit",
            new Color(0.28f, 0.30f, 0.34f),
            false);
        Material starMaterial = CreateMaterial(
            "Assets/Materials/Journey/Starfield.mat",
            "Universal Render Pipeline/Particles/Unlit",
            Color.white,
            false);

        var systemRoot = new GameObject("Sistema Solar — rota Plutão ao Sol");
        GameObject sun = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sun.name = "Sol";
        sun.transform.SetParent(systemRoot.transform, false);
        sun.transform.position = Vector3.zero;
        sun.transform.localScale = Vector3.one * 82f;
        sun.GetComponent<Renderer>().sharedMaterial = sunMaterial;
        UnityEngine.Object.DestroyImmediate(sun.GetComponent<Collider>());

        var sunLightObject = new GameObject("Luz do Sol");
        sunLightObject.transform.SetParent(systemRoot.transform, false);
        var sunLight = sunLightObject.AddComponent<Light>();
        sunLight.type = LightType.Point;
        sunLight.color = new Color(1f, 0.82f, 0.62f);
        sunLight.intensity = 25000f;
        sunLight.range = 9000f;
        sunLight.shadows = LightShadows.None;

        CreateDirectionalLight();

        var definitions = new[]
        {
            new PlanetDefinition("Mercúrio", 270f, 18f, 13f, "Assets/Materials/Planets/mat_mercury.mat"),
            new PlanetDefinition("Vênus", 430f, 142f, 18f, "Assets/Materials/Planets/mat_venus.mat"),
            new PlanetDefinition("Terra", 650f, -24f, 21f, "Assets/Materials/Planets/mat_earth.mat"),
            new PlanetDefinition("Marte", 890f, 112f, 15f, "Assets/Materials/Planets/mat_mars.mat"),
            new PlanetDefinition("Júpiter", 1450f, -72f, 43f, "Assets/Materials/Planets/mat_jupiter.mat"),
            new PlanetDefinition("Saturno", 2050f, 38f, 37f, "Assets/Materials/Planets/mat_saturn.mat"),
            new PlanetDefinition("Urano", 2700f, 198f, 29f, "Assets/Materials/Planets/mat_uranus.mat"),
            new PlanetDefinition("Netuno", 3350f, -12f, 28f, "Assets/Materials/Planets/mat_neptunes.mat")
        };

        var planets = new Dictionary<string, Transform>();
        foreach (PlanetDefinition definition in definitions)
        {
            Vector3 position = OrbitPosition(definition.OrbitRadius, definition.Angle);
            Material material = CreateMaterial(
                "Assets/Materials/Journey/Planet_" + SanitizeName(definition.Name) + "_HDRP.mat",
                "Universal Render Pipeline/Lit",
                PlanetColor(definition.Name),
                false);
            ApplySurfaceMap(material, PlanetTexturePath(definition.Name));

            GameObject planet = CreatePlanet(
                definition.Name,
                position,
                definition.Diameter,
                material,
                systemRoot.transform);

            planets[definition.Name] = planet.transform;
            CreateOrbitLine(systemRoot.transform, definition.OrbitRadius, orbitMaterial, definition.Name);
        }

        Vector3 plutoPosition = OrbitPosition(3950f, -58f);
        GameObject pluto = CreatePlanet("Plutão", plutoPosition, 7f, plutoMaterial, systemRoot.transform);
        planets["Plutão"] = pluto.transform;
        CreateOrbitLine(systemRoot.transform, 3950f, orbitMaterial, "Plutão");

        Transform earth = planets["Terra"];

        GameObject moonMaterialSphere = CreatePlanet(
            "Lua",
            earth.position + new Vector3(0f, 28f, 22f),
            6f,
            CreateMaterial(
                "Assets/Materials/Journey/Moon_Surface_HDRP.mat",
                "Universal Render Pipeline/Lit",
                new Color(0.58f, 0.60f, 0.64f),
                false),
            systemRoot.transform);
        ApplySurfaceMap(moonMaterialSphere.GetComponent<MeshRenderer>().sharedMaterial,
            "Assets/Textures/Satellites/Moon/2k_moon.jpg");
        CreateOrbitCircle(systemRoot.transform, earth.position, 38f, orbitMaterial, "Órbita da Lua");

        CreateSaturnRing(
            planets["Saturno"],
            28f,
            3.8f,
            CreateMaterial(
                "Assets/Materials/Journey/Saturn_Rings_HDRP.mat",
                "Universal Render Pipeline/Lit",
                new Color(0.70f, 0.60f, 0.43f),
                false));

        Vector3 stationPosition = earth.position + new Vector3(-30f, 16f, -16f);
        GameObject stationAsset = AssetDatabase.LoadAssetAtPath<GameObject>(StationPath);
        if (stationAsset != null)
        {
            GameObject station = PrefabUtility.InstantiatePrefab(stationAsset) as GameObject;
            if (station != null)
            {
                station.name = "ISS — ponto de partida";
                station.transform.SetParent(systemRoot.transform, true);
                station.transform.position = stationPosition;
                station.transform.rotation = Quaternion.Euler(0f, 25f, 0f);
                // Mantém a proporção discreta definida para a ISS no Sistema Solar principal.
                station.transform.localScale = Vector3.one * 0.02f;
            }
        }
        else
        {
            Debug.LogWarning("Prefab ISS_Exterior não encontrado. A cena será criada sem a representação da estação.");
        }

        CreateAsteroidBelt(systemRoot.transform, asteroidMaterial);
        CreateStarfield(starMaterial);

        Vector3 directionToPluto = (pluto.transform.position - stationPosition).normalized;
        // O módulo começa logo à frente da estação, como se tivesse acabado de desacoplar.
        Vector3 shipStart = stationPosition + directionToPluto * 42f + Vector3.up * 12f;

        var shipRoot = new GameObject("Módulo de viagem");
        shipRoot.transform.position = shipStart;
        shipRoot.transform.rotation = Quaternion.LookRotation(directionToPluto, Vector3.up);

        GameObject shipVisual = PrefabUtility.InstantiatePrefab(shipAsset) as GameObject;
        if (shipVisual == null)
            shipVisual = UnityEngine.Object.Instantiate(shipAsset);

        shipVisual.name = "Space Cargo Ship";
        shipVisual.transform.SetParent(shipRoot.transform, false);
        shipVisual.transform.localPosition = Vector3.zero;
        // O modelo FBX do pacote tem o eixo frontal diferente do eixo de voo do Unity.
        // Esta rotação reproduz a orientação usada na cena de referência do pacote.
        shipVisual.transform.localRotation = Quaternion.Euler(0f, -90f, 0f);
        shipVisual.transform.localScale = Vector3.one * 0.5f;

        var navigationObject = new GameObject("Linha de navegação");
        var navigationLine = navigationObject.AddComponent<LineRenderer>();
        navigationLine.useWorldSpace = true;
        navigationLine.positionCount = 2;
        navigationLine.startWidth = 3.2f;
        navigationLine.endWidth = 0.8f;
        navigationLine.material = routeMaterial;
        navigationLine.startColor = new Color(0.20f, 0.88f, 1f, 0.92f);
        navigationLine.endColor = new Color(0.20f, 0.88f, 1f, 0.18f);
        navigationLine.numCapVertices = 4;

        var flightController = shipRoot.AddComponent<GalacticFlightController>();
        flightController.Configure(pluto.transform, sun.transform, navigationLine);

        CreateCamera(shipRoot.transform);
        CreateMissionRouteLine(earth.position, pluto.transform.position, sun.transform.position, routeMaterial);
        CreateAsteroidBeltLabel();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        AddSceneToBuildSettings(ScenePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Selection.activeGameObject = shipRoot;
        Debug.Log("Cena ViagemGalactica criada e adicionada às Build Settings. Missão: ISS → Plutão → Sol.");
        EditorUtility.DisplayDialog(
            "Viagem galáctica criada",
            "A terceira cena foi criada em " + ScenePath + ".\n\n" +
            "Acesse Play para testar a saída da ISS, a chegada a Plutão e o percurso de retorno ao Sol.",
            "OK");
    }

    [MenuItem("Metaverso/Criar 3ª cena — viagem galáctica", priority = 21)]
    public static void BuildSceneShortcut()
    {
        BuildScene();
    }

    private static GameObject CreatePlanet(string name, Vector3 position, float diameter, Material material, Transform parent)
    {
        GameObject planet = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        planet.name = name;
        planet.transform.SetParent(parent, true);
        planet.transform.position = position;
        planet.transform.localScale = Vector3.one * diameter;

        var renderer = planet.GetComponent<MeshRenderer>();
        if (material != null)
            renderer.sharedMaterial = material;

        var collider = planet.GetComponent<Collider>();
        if (collider != null)
            UnityEngine.Object.DestroyImmediate(collider);

        return planet;
    }

    private static Vector3 OrbitPosition(float radius, float angleDegrees)
    {
        float angle = angleDegrees * Mathf.Deg2Rad;
        return new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
    }

    private static void CreateOrbitLine(Transform parent, float radius, Material material, string name)
    {
        var lineObject = new GameObject("Órbita — " + name);
        lineObject.transform.SetParent(parent, false);

        var line = lineObject.AddComponent<LineRenderer>();
        line.useWorldSpace = false;
        line.loop = true;
        line.positionCount = 128;
        line.startWidth = 1.5f;
        line.endWidth = 1.5f;
        line.sharedMaterial = material;
        line.startColor = new Color(0.82f, 0.12f, 1f, 0.82f);
        line.endColor = new Color(0.82f, 0.12f, 1f, 0.82f);
        line.numCornerVertices = 2;

        for (int i = 0; i < line.positionCount; i++)
        {
            float angle = (float)i / line.positionCount * Mathf.PI * 2f;
            line.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius));
        }
    }

    private static void CreateOrbitCircle(Transform parent, Vector3 center, float radius, Material material, string name)
    {
        var lineObject = new GameObject(name);
        lineObject.transform.SetParent(parent, true);

        var line = lineObject.AddComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.loop = true;
        line.positionCount = 96;
        line.startWidth = 0.9f;
        line.endWidth = 0.9f;
        line.sharedMaterial = material;
        line.startColor = new Color(0.82f, 0.12f, 1f, 0.65f);
        line.endColor = new Color(0.82f, 0.12f, 1f, 0.65f);

        for (int i = 0; i < line.positionCount; i++)
        {
            float angle = (float)i / line.positionCount * Mathf.PI * 2f;
            line.SetPosition(i, center + new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius));
        }
    }

    private static void CreateSaturnRing(Transform saturn, float majorRadius, float tubeRadius, Material material)
    {
        if (material == null)
            return;

        var ringObject = new GameObject("Anéis de Saturno");
        ringObject.transform.SetParent(saturn, false);
        ringObject.transform.localPosition = Vector3.zero;

        var filter = ringObject.AddComponent<MeshFilter>();
        var renderer = ringObject.AddComponent<MeshRenderer>();
        filter.sharedMesh = GetOrCreateTorusMesh(
            "Assets/Models/Journey/Saturn_Rings.asset",
            majorRadius,
            tubeRadius,
            96,
            12);
        renderer.sharedMaterial = material;
    }

    private static Mesh GetOrCreateTorusMesh(string path, float majorRadius, float tubeRadius, int radialSegments, int tubularSegments)
    {
        Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (existing != null)
            return existing;

        var vertices = new Vector3[(radialSegments + 1) * (tubularSegments + 1)];
        var uv = new Vector2[vertices.Length];
        var triangles = new int[radialSegments * tubularSegments * 6];

        for (int i = 0; i <= radialSegments; i++)
        {
            float u = (float)i / radialSegments * Mathf.PI * 2f;
            Vector3 radial = new Vector3(Mathf.Cos(u), 0f, Mathf.Sin(u));

            for (int j = 0; j <= tubularSegments; j++)
            {
                float v = (float)j / tubularSegments * Mathf.PI * 2f;
                int index = i * (tubularSegments + 1) + j;
                vertices[index] = radial * (majorRadius + tubeRadius * Mathf.Cos(v)) +
                                  Vector3.up * (tubeRadius * Mathf.Sin(v));
                uv[index] = new Vector2((float)i / radialSegments, (float)j / tubularSegments);
            }
        }

        int t = 0;
        for (int i = 0; i < radialSegments; i++)
        {
            for (int j = 0; j < tubularSegments; j++)
            {
                int a = i * (tubularSegments + 1) + j;
                int b = a + tubularSegments + 1;
                triangles[t++] = a;
                triangles[t++] = b;
                triangles[t++] = a + 1;
                triangles[t++] = b;
                triangles[t++] = b + 1;
                triangles[t++] = a + 1;
            }
        }

        var mesh = new Mesh { name = "Saturn Rings" };
        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        AssetDatabase.CreateAsset(mesh, path);
        return mesh;
    }

    private static void CreateAsteroidBelt(Transform parent, Material material)
    {
        UnityEngine.Random.State previousState = UnityEngine.Random.state;
        UnityEngine.Random.InitState(26122026);

        for (int i = 0; i < 48; i++)
        {
            float radius = UnityEngine.Random.Range(1120f, 1320f);
            float angle = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
            Vector3 position = new Vector3(
                Mathf.Cos(angle) * radius,
                UnityEngine.Random.Range(-70f, 70f),
                Mathf.Sin(angle) * radius);

            GameObject rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            rock.name = "Asteroide " + (i + 1).ToString("00");
            rock.transform.SetParent(parent, false);
            rock.transform.position = position;
            rock.transform.rotation = UnityEngine.Random.rotation;
            float size = UnityEngine.Random.Range(3f, 11f);
            rock.transform.localScale = new Vector3(
                size * UnityEngine.Random.Range(0.65f, 1.35f),
                size * UnityEngine.Random.Range(0.55f, 1.15f),
                size * UnityEngine.Random.Range(0.65f, 1.4f));

            rock.GetComponent<MeshRenderer>().sharedMaterial = material;
            UnityEngine.Object.DestroyImmediate(rock.GetComponent<Collider>());
        }

        UnityEngine.Random.state = previousState;
    }

    private static void CreateAsteroidBeltLabel()
    {
        var labelObject = new GameObject("Cinturão de asteroides");
        labelObject.transform.position = new Vector3(0f, 115f, 1220f);
        var text = labelObject.AddComponent<TextMesh>();
        text.text = "CINTURÃO DE ASTEROIDES";
        text.fontSize = 42;
        text.characterSize = 1.8f;
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.color = new Color(0.72f, 0.82f, 0.92f, 0.85f);
    }

    private static void CreateStarfield(Material material)
    {
        var starObject = new GameObject("Campo de estrelas");
        var particles = starObject.AddComponent<ParticleSystem>();

        var main = particles.main;
        main.duration = 10000f;
        main.loop = true;
        main.maxParticles = 1600;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.startLifetime = 10000f;
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.8f, 2.4f);
        main.startColor = new Color(0.80f, 0.88f, 1f, 0.88f);

        var emission = particles.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)1500) });

        var shape = particles.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(10000f, 6500f, 10000f);

        var renderer = starObject.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        if (material != null)
            renderer.sharedMaterial = material;
    }

    private static void CreateMissionRouteLine(Vector3 earth, Vector3 pluto, Vector3 sun, Material material)
    {
        var route = new GameObject("Rota da missão — ISS → Plutão → Sol");
        var line = route.AddComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.positionCount = 3;
        line.SetPosition(0, earth);
        line.SetPosition(1, pluto);
        line.SetPosition(2, sun);
        line.startWidth = 2.2f;
        line.endWidth = 2.2f;
        line.sharedMaterial = material;
        line.startColor = new Color(0.22f, 0.80f, 1f, 0.35f);
        line.endColor = new Color(0.22f, 0.80f, 1f, 0.35f);
    }

    private static void CreateCamera(Transform ship)
    {
        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";

        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.004f, 0.010f, 0.035f);
        camera.fieldOfView = 68f;
        camera.nearClipPlane = 0.2f;
        camera.farClipPlane = 30000f;

        cameraObject.AddComponent<AudioListener>();
        var follow = cameraObject.AddComponent<GalacticFlightCamera>();
        follow.target = ship;
        follow.localOffset = new Vector3(0f, 14f, -42f);
        follow.followSmoothness = 4.2f;
        follow.lookAhead = 20f;
        cameraObject.transform.position = ship.position + new Vector3(0f, 14f, -42f);
        cameraObject.transform.LookAt(ship.position + ship.forward * 20f);
    }

    private static void CreateDirectionalLight()
    {
        var lightObject = new GameObject("Iluminação ambiente do espaço");
        lightObject.transform.rotation = Quaternion.Euler(35f, -35f, 0f);
        var light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.color = new Color(0.70f, 0.79f, 1f);
        light.intensity = 0.45f;
        light.shadows = LightShadows.None;
    }

    private static Material CreateMaterial(string path, string shaderName, Color color, bool emission)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        Shader shader = FindShader(shaderName);
        if (material == null)
        {
            material = new Material(shader) { name = Path.GetFileNameWithoutExtension(path) };
            AssetDatabase.CreateAsset(material, path);
        }
        else if (material.shader != shader)
        {
            material.shader = shader;
        }

        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", color);
        if (material.HasProperty("_UnlitColor"))
            material.SetColor("_UnlitColor", color);
        if (material.HasProperty("_Color"))
            material.SetColor("_Color", color);

        if (emission)
        {
            if (material.HasProperty("_EmissiveColor"))
                material.SetColor("_EmissiveColor", color * 3.5f);
            if (material.HasProperty("_EmissionColor"))
                material.SetColor("_EmissionColor", color * 3.5f);
            material.EnableKeyword("_EMISSION");
        }

        EditorUtility.SetDirty(material);
        return material;
    }

    private static Shader FindShader(string preferred)
    {
        bool unlit = preferred.IndexOf("Unlit", StringComparison.OrdinalIgnoreCase) >= 0 ||
                     preferred.IndexOf("Particles", StringComparison.OrdinalIgnoreCase) >= 0;
        Shader shader = Shader.Find(unlit ? "Universal Render Pipeline/Unlit" : "Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find(preferred);
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        if (shader == null) shader = Shader.Find("Standard");
        return shader;
    }

    private static string PlanetTexturePath(string name)
    {
        switch (name)
        {
            case "Mercúrio": return "Assets/Textures/Planets/Mercury/2k_mercury.jpg";
            case "Vênus": return "Assets/Textures/Planets/Venus/2k_venus_surface.jpg";
            case "Terra": return "Assets/Textures/Planets/Earth/2k_earth_daymap.jpg";
            case "Marte": return "Assets/Textures/Planets/Mars/2k_mars.jpg";
            case "Júpiter": return "Assets/Textures/Planets/Jupiter/2k_jupiter.jpg";
            case "Saturno": return "Assets/Textures/Planets/Saturn/2k_saturn.jpg";
            case "Urano": return "Assets/Textures/Planets/Uranus/2k_uranus.jpg";
            case "Netuno": return "Assets/Textures/Planets/Neptune/2k_neptune.jpg";
            default: return string.Empty;
        }
    }

    private static void ApplySurfaceMap(Material material, string texturePath)
    {
        if (material == null || string.IsNullOrEmpty(texturePath))
            return;

        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
        if (texture == null)
            return;

        if (material.HasProperty("_BaseMap"))
            material.SetTexture("_BaseMap", texture);
        if (material.HasProperty("_BaseColorMap"))
            material.SetTexture("_BaseColorMap", texture);
        if (material.HasProperty("_UnlitColorMap"))
            material.SetTexture("_UnlitColorMap", texture);
        if (material.HasProperty("_MainTex"))
            material.SetTexture("_MainTex", texture);
        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", Color.white);
        if (material.HasProperty("_UnlitColor"))
            material.SetColor("_UnlitColor", Color.white);
        EditorUtility.SetDirty(material);
    }

    private static string SanitizeName(string value)
    {
        foreach (char invalid in Path.GetInvalidFileNameChars())
            value = value.Replace(invalid.ToString(), "");
        return value.Replace(" ", "_").Replace("ú", "u").Replace("ê", "e").Replace("í", "i");
    }

    private static Color PlanetColor(string name)
    {
        switch (name)
        {
            case "Mercúrio": return new Color(0.48f, 0.45f, 0.42f);
            case "Vênus": return new Color(0.78f, 0.58f, 0.34f);
            case "Terra": return new Color(0.10f, 0.34f, 0.72f);
            case "Marte": return new Color(0.68f, 0.24f, 0.13f);
            case "Júpiter": return new Color(0.72f, 0.48f, 0.28f);
            case "Saturno": return new Color(0.76f, 0.66f, 0.46f);
            case "Urano": return new Color(0.35f, 0.72f, 0.78f);
            case "Netuno": return new Color(0.12f, 0.27f, 0.72f);
            default: return new Color(0.62f, 0.60f, 0.58f);
        }
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path))
            return;

        string parent = Path.GetDirectoryName(path)?.Replace("\\", "/");
        string folder = Path.GetFileName(path);
        if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
            EnsureFolder(parent);

        if (!string.IsNullOrEmpty(parent))
            AssetDatabase.CreateFolder(parent, folder);
    }

    private static void AddSceneToBuildSettings(string scenePath)
    {
        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);

        bool alreadyAdded = scenes.Exists(entry => entry.path == scenePath);
        if (!alreadyAdded)
            scenes.Add(new EditorBuildSettingsScene(scenePath, true));
        else
        {
            for (int i = 0; i < scenes.Count; i++)
            {
                if (scenes[i].path == scenePath)
                    scenes[i] = new EditorBuildSettingsScene(scenePath, true);
            }
        }

        EditorBuildSettings.scenes = scenes.ToArray();
    }
}
#endif
