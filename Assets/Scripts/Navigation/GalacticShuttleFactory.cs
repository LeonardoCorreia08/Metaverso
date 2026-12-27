using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Malha 3D própria da nave de exploração da missão galáctica.
/// Substitui a montagem provisória feita com cubos, cápsulas e esferas.
/// Eixo local +Z = frente da nave.
/// </summary>
public static class GalacticShuttleFactory
{
    private struct BodySection
    {
        public float z;
        public float radiusX;
        public float radiusY;
        public float centerY;

        public BodySection(float z, float radiusX, float radiusY, float centerY)
        {
            this.z = z;
            this.radiusX = radiusX;
            this.radiusY = radiusY;
            this.centerY = centerY;
        }
    }

    public static GameObject Create(Vector3 position, Vector3 direction, Transform parent)
    {
        GameObject root = new GameObject("Nave de exploração — Galactic Shuttle");
        root.transform.SetParent(parent, false);
        root.transform.position = position;
        root.transform.rotation = Quaternion.LookRotation(direction, Vector3.up);

        // Mantém a presença visual equivalente à nave anterior, mas corrige a proporção:
        // fuselagem mais comprida, asas varridas e perfil baixo.
        root.transform.localScale = new Vector3(3.8f, 3.8f, 2.5f);

        Material hull = GalacticJourneySceneRuntime.MakeMaterial(
            "Shuttle_Hull_White", new Color(0.78f, 0.83f, 0.90f), false);
        Material silver = GalacticJourneySceneRuntime.MakeMaterial(
            "Shuttle_Panel_Silver", new Color(0.48f, 0.57f, 0.69f), false);
        Material graphite = GalacticJourneySceneRuntime.MakeMaterial(
            "Shuttle_Dark_Graphite", new Color(0.035f, 0.055f, 0.085f), false);
        Material canopy = GalacticJourneySceneRuntime.MakeMaterial(
            "Shuttle_Canopy_Amber", new Color(0.18f, 0.075f, 0.032f), false);
        Material gold = GalacticJourneySceneRuntime.MakeMaterial(
            "Shuttle_Warning_Gold", new Color(0.95f, 0.47f, 0.12f), false);
        Material thruster = GalacticJourneySceneRuntime.MakeMaterial(
            "Shuttle_Thruster_Blue", new Color(0.10f, 0.42f, 1.0f), true, true);

        CreatePart(root.transform, "Fuselagem aerodinâmica", BuildFuselage(), hull);
        CreatePart(root.transform, "Asa delta esquerda", BuildWing(-1f), hull);
        CreatePart(root.transform, "Asa delta direita", BuildWing(1f), hull);

        CreatePart(root.transform, "Painel superior esquerdo", BuildWingInlay(-1f), silver);
        CreatePart(root.transform, "Painel superior direito", BuildWingInlay(1f), silver);
        CreatePart(root.transform, "Pontas reforçadas esquerdas", BuildWingTip(-1f), graphite);
        CreatePart(root.transform, "Pontas reforçadas direitas", BuildWingTip(1f), graphite);

        CreatePart(root.transform, "Cabine panorâmica", BuildEllipsoid(
            new Vector3(0f, 0.57f, 3.15f),
            new Vector3(0.47f, 0.31f, 1.62f), 32, 16), canopy);

        CreatePart(root.transform, "Moldura da cabine", BuildCanopyFrame(), silver);

        CreatePart(root.transform, "Estabilizador vertical esquerdo",
            BuildVerticalFin(-1f), hull);
        CreatePart(root.transform, "Estabilizador vertical direito",
            BuildVerticalFin(1f), hull);

        for (int side = -1; side <= 1; side += 2)
        {
            float x = side * 0.48f;
            string suffix = side < 0 ? "esquerdo" : "direito";

            CreatePart(root.transform, "Nacela do motor " + suffix,
                BuildCylinderZ(x, -0.10f, 0.43f, -7.35f, -5.45f, 28), graphite);

            CreatePart(root.transform, "Aro do motor " + suffix,
                BuildCylinderZ(x, -0.10f, 0.30f, -7.43f, -7.27f, 28), silver);

            CreatePart(root.transform, "Núcleo de propulsão " + suffix,
                BuildEllipsoid(new Vector3(x, -0.10f, -7.43f),
                    new Vector3(0.18f, 0.18f, 0.07f), 20, 10), thruster);

            CreatePart(root.transform, "Marca de serviço " + suffix,
                BuildServiceMark(side), gold);

            CreatePart(root.transform, "Painel técnico " + suffix,
                BuildRearPanel(side), graphite);
        }

        CreatePart(root.transform, "Quilha inferior", BuildVentralKeel(), graphite);
        CreatePart(root.transform, "Sensor frontal", BuildEllipsoid(
            new Vector3(0f, 0.15f, 7.78f),
            new Vector3(0.09f, 0.08f, 0.28f), 16, 8), gold);

        CapsuleCollider collider = root.AddComponent<CapsuleCollider>();
        collider.direction = 2;
        collider.center = new Vector3(0f, 0f, 0f);
        collider.radius = 0.78f;
        collider.height = 15.4f;

        return root;
    }

    private static void CreatePart(Transform parent, string partName, Mesh mesh, Material material)
    {
#if UNITY_EDITOR
        // Malhas do modelo são assets reais para persistirem ao salvar a cena.
        const string meshFolder = "Assets/Models/Journey/GalacticShuttle";
        EnsureFolder(meshFolder);
        string meshPath = meshFolder + "/" + SafeName(partName) + ".asset";
        if (AssetDatabase.LoadAssetAtPath<Mesh>(meshPath) != null)
            AssetDatabase.DeleteAsset(meshPath);
        AssetDatabase.CreateAsset(mesh, meshPath);
#endif
        GameObject part = new GameObject(partName);
        part.transform.SetParent(parent, false);

        MeshFilter filter = part.AddComponent<MeshFilter>();
        filter.sharedMesh = mesh;

        MeshRenderer renderer = part.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
        renderer.receiveShadows = true;
    }

    private static Mesh BuildFuselage()
    {
        BodySection[] sections =
        {
            new BodySection(-7.20f, 0.16f, 0.15f, 0.00f),
            new BodySection(-6.60f, 0.34f, 0.30f, 0.00f),
            new BodySection(-5.50f, 0.52f, 0.42f, 0.02f),
            new BodySection(-3.80f, 0.65f, 0.48f, 0.04f),
            new BodySection(-1.20f, 0.70f, 0.50f, 0.05f),
            new BodySection(1.80f, 0.65f, 0.48f, 0.08f),
            new BodySection(4.20f, 0.48f, 0.38f, 0.12f),
            new BodySection(6.20f, 0.30f, 0.25f, 0.15f),
            new BodySection(7.70f, 0.13f, 0.12f, 0.16f),
            new BodySection(8.45f, 0.015f, 0.018f, 0.16f)
        };

        const int segments = 32;
        Vector3[] vertices = new Vector3[sections.Length * segments + 2];
        Vector2[] uv = new Vector2[vertices.Length];
        int[] triangles = new int[(sections.Length - 1) * segments * 6 + segments * 6];

        for (int ring = 0; ring < sections.Length; ring++)
        {
            BodySection section = sections[ring];
            for (int i = 0; i < segments; i++)
            {
                float angle = 2f * Mathf.PI * i / segments;
                int index = ring * segments + i;

                vertices[index] = new Vector3(
                    Mathf.Cos(angle) * section.radiusX,
                    section.centerY + Mathf.Sin(angle) * section.radiusY,
                    section.z);

                uv[index] = new Vector2((float)i / segments, (float)ring / (sections.Length - 1));
            }
        }

        int t = 0;
        for (int ring = 0; ring < sections.Length - 1; ring++)
        {
            for (int i = 0; i < segments; i++)
            {
                int a = ring * segments + i;
                int b = ring * segments + (i + 1) % segments;
                int c = (ring + 1) * segments + (i + 1) % segments;
                int d = (ring + 1) * segments + i;

                triangles[t++] = a;
                triangles[t++] = b;
                triangles[t++] = c;
                triangles[t++] = a;
                triangles[t++] = c;
                triangles[t++] = d;
            }
        }

        int frontCenter = vertices.Length - 2;
        int rearCenter = vertices.Length - 1;
        vertices[frontCenter] = new Vector3(0f, sections[0].centerY, sections[0].z);
        vertices[rearCenter] = new Vector3(0f, sections[sections.Length - 1].centerY,
            sections[sections.Length - 1].z);

        for (int i = 0; i < segments; i++)
        {
            triangles[t++] = frontCenter;
            triangles[t++] = (i + 1) % segments;
            triangles[t++] = i;

            int last = (sections.Length - 1) * segments;
            triangles[t++] = rearCenter;
            triangles[t++] = last + i;
            triangles[t++] = last + (i + 1) % segments;
        }

        return MakeMesh("Fuselagem aerodinâmica", vertices, triangles, uv);
    }

    private static Mesh BuildWing(float side)
    {
        Vector2[] points =
        {
            new Vector2(0.52f, 2.40f),
            new Vector2(1.55f, 2.65f),
            new Vector2(8.35f, -4.65f),
            new Vector2(7.65f, -5.85f),
            new Vector2(5.45f, -5.10f),
            new Vector2(0.56f, -2.45f)
        };

        for (int i = 0; i < points.Length; i++)
            points[i].x *= side;

        return BuildExtrudedXZ("Asa delta", points, 0.30f, 0.04f);
    }

    private static Mesh BuildWingInlay(float side)
    {
        Vector2[] points =
        {
            new Vector2(1.35f, 1.75f),
            new Vector2(1.72f, 1.62f),
            new Vector2(7.35f, -4.72f),
            new Vector2(6.95f, -4.55f)
        };

        for (int i = 0; i < points.Length; i++)
            points[i].x *= side;

        return BuildExtrudedXZ("Painel superior da asa", points, 0.325f, 0.305f);
    }

    private static Mesh BuildWingTip(float side)
    {
        Vector2[] points =
        {
            new Vector2(7.50f, -5.28f),
            new Vector2(8.13f, -4.65f),
            new Vector2(7.65f, -5.85f),
            new Vector2(6.95f, -5.40f)
        };

        for (int i = 0; i < points.Length; i++)
            points[i].x *= side;

        return BuildExtrudedXZ("Ponta reforçada", points, 0.32f, 0.27f);
    }

    private static Mesh BuildServiceMark(float side)
    {
        Vector2[] points =
        {
            new Vector2(1.15f, -1.05f),
            new Vector2(1.75f, -1.60f),
            new Vector2(2.00f, -1.35f),
            new Vector2(1.40f, -0.80f)
        };

        for (int i = 0; i < points.Length; i++)
            points[i].x *= side;

        return BuildExtrudedXZ("Identificação de serviço", points, 0.34f, 0.325f);
    }

    private static Mesh BuildRearPanel(float side)
    {
        Vector2[] points =
        {
            new Vector2(2.35f, -4.00f),
            new Vector2(4.80f, -5.00f),
            new Vector2(4.55f, -5.15f),
            new Vector2(2.25f, -4.25f)
        };

        for (int i = 0; i < points.Length; i++)
            points[i].x *= side;

        return BuildExtrudedXZ("Painel técnico traseiro", points, 0.335f, 0.315f);
    }

    private static Mesh BuildExtrudedXZ(string meshName, Vector2[] points, float topY, float bottomY)
    {
        int count = points.Length;
        float signedArea = 0f;

        for (int i = 0; i < count; i++)
        {
            Vector2 a = points[i];
            Vector2 b = points[(i + 1) % count];
            signedArea += a.x * b.y - b.x * a.y;
        }

        // Garante normal superior voltada para +Y.
        if (signedArea > 0f)
            System.Array.Reverse(points);

        Vector3[] vertices = new Vector3[count * 2 + 2];
        Vector2[] uv = new Vector2[vertices.Length];
        int[] triangles = new int[count * 12];

        float minX = float.MaxValue, maxX = float.MinValue;
        float minZ = float.MaxValue, maxZ = float.MinValue;

        for (int i = 0; i < count; i++)
        {
            minX = Mathf.Min(minX, points[i].x);
            maxX = Mathf.Max(maxX, points[i].x);
            minZ = Mathf.Min(minZ, points[i].y);
            maxZ = Mathf.Max(maxZ, points[i].y);

            vertices[i] = new Vector3(points[i].x, topY, points[i].y);
            vertices[count + i] = new Vector3(points[i].x, bottomY, points[i].y);
        }

        float centerX = 0f, centerZ = 0f;
        for (int i = 0; i < count; i++)
        {
            centerX += points[i].x;
            centerZ += points[i].y;
            uv[i] = new Vector2(
                Mathf.InverseLerp(minX, maxX, points[i].x),
                Mathf.InverseLerp(minZ, maxZ, points[i].y));
            uv[count + i] = uv[i];
        }

        centerX /= count;
        centerZ /= count;
        int topCenter = count * 2;
        int bottomCenter = topCenter + 1;
        vertices[topCenter] = new Vector3(centerX, topY, centerZ);
        vertices[bottomCenter] = new Vector3(centerX, bottomY, centerZ);
        uv[topCenter] = uv[bottomCenter] = new Vector2(0.5f, 0.5f);

        int t = 0;
        for (int i = 0; i < count; i++)
        {
            int next = (i + 1) % count;

            triangles[t++] = topCenter;
            triangles[t++] = i;
            triangles[t++] = next;

            triangles[t++] = bottomCenter;
            triangles[t++] = count + next;
            triangles[t++] = count + i;

            triangles[t++] = i;
            triangles[t++] = count + i;
            triangles[t++] = count + next;

            triangles[t++] = i;
            triangles[t++] = count + next;
            triangles[t++] = next;
        }

        return MakeMesh(meshName, vertices, triangles, uv);
    }

    private static Mesh BuildVerticalFin(float side)
    {
        Vector3[] vertices =
        {
            new Vector3(side * 0.50f, 0.25f, -3.00f),
            new Vector3(side * 0.50f, 1.95f, -5.00f),
            new Vector3(side * 0.50f, 1.50f, -6.35f),
            new Vector3(side * 0.50f, 0.20f, -5.90f),
            new Vector3(side * 0.78f, 0.25f, -3.00f),
            new Vector3(side * 0.78f, 1.95f, -5.00f),
            new Vector3(side * 0.78f, 1.50f, -6.35f),
            new Vector3(side * 0.78f, 0.20f, -5.90f)
        };

        int[] triangles =
        {
            0,1,2, 0,2,3,
            4,6,5, 4,7,6,
            0,4,5, 0,5,1,
            1,5,6, 1,6,2,
            2,6,7, 2,7,3,
            3,7,4, 3,4,0
        };

        return MakeMesh("Estabilizador vertical", vertices, triangles);
    }

    private static Mesh BuildCanopyFrame()
    {
        // Pequena espinha longitudinal que integra a cabine ao nariz.
        BodySection[] sections =
        {
            new BodySection(1.80f, 0.24f, 0.07f, 0.61f),
            new BodySection(2.20f, 0.39f, 0.075f, 0.62f),
            new BodySection(3.20f, 0.49f, 0.075f, 0.62f),
            new BodySection(4.20f, 0.31f, 0.06f, 0.59f)
        };
        return BuildLoft(sections, 32);
    }

    private static Mesh BuildVentralKeel()
    {
        BodySection[] sections =
        {
            new BodySection(-5.80f, 0.22f, 0.16f, -0.38f),
            new BodySection(-4.50f, 0.32f, 0.19f, -0.34f),
            new BodySection(-1.20f, 0.28f, 0.14f, -0.32f),
            new BodySection(1.60f, 0.19f, 0.10f, -0.27f)
        };
        return BuildLoft(sections, 20);
    }

    private static Mesh BuildLoft(BodySection[] sections, int segments)
    {
        Vector3[] vertices = new Vector3[sections.Length * segments];
        Vector2[] uv = new Vector2[vertices.Length];
        int[] triangles = new int[(sections.Length - 1) * segments * 6];

        for (int ring = 0; ring < sections.Length; ring++)
        {
            BodySection section = sections[ring];
            for (int i = 0; i < segments; i++)
            {
                float angle = 2f * Mathf.PI * i / segments;
                int index = ring * segments + i;

                vertices[index] = new Vector3(
                    Mathf.Cos(angle) * section.radiusX,
                    section.centerY + Mathf.Sin(angle) * section.radiusY,
                    section.z);

                uv[index] = new Vector2((float)i / segments, (float)ring / (sections.Length - 1));
            }
        }

        int t = 0;
        for (int ring = 0; ring < sections.Length - 1; ring++)
        {
            for (int i = 0; i < segments; i++)
            {
                int a = ring * segments + i;
                int b = ring * segments + (i + 1) % segments;
                int c = (ring + 1) * segments + (i + 1) % segments;
                int d = (ring + 1) * segments + i;

                triangles[t++] = a;
                triangles[t++] = b;
                triangles[t++] = c;
                triangles[t++] = a;
                triangles[t++] = c;
                triangles[t++] = d;
            }
        }

        return MakeMesh("Malha loft", vertices, triangles, uv);
    }

    private static Mesh BuildEllipsoid(Vector3 center, Vector3 scale, int segments, int rings)
    {
        Vector3[] vertices = new Vector3[(rings + 1) * segments];
        Vector2[] uv = new Vector2[vertices.Length];
        int[] triangles = new int[rings * segments * 6];

        for (int ring = 0; ring <= rings; ring++)
        {
            float phi = Mathf.PI * ring / rings;
            for (int i = 0; i < segments; i++)
            {
                float theta = 2f * Mathf.PI * i / segments;
                int index = ring * segments + i;

                vertices[index] = center + new Vector3(
                    scale.x * Mathf.Sin(phi) * Mathf.Cos(theta),
                    scale.y * Mathf.Cos(phi),
                    scale.z * Mathf.Sin(phi) * Mathf.Sin(theta));

                uv[index] = new Vector2((float)i / segments, (float)ring / rings);
            }
        }

        int t = 0;
        for (int ring = 0; ring < rings; ring++)
        {
            for (int i = 0; i < segments; i++)
            {
                int a = ring * segments + i;
                int b = ring * segments + (i + 1) % segments;
                int c = (ring + 1) * segments + (i + 1) % segments;
                int d = (ring + 1) * segments + i;

                triangles[t++] = a;
                triangles[t++] = b;
                triangles[t++] = d;
                triangles[t++] = b;
                triangles[t++] = c;
                triangles[t++] = d;
            }
        }

        return MakeMesh("Cabine elipsoidal", vertices, triangles, uv);
    }

    private static Mesh BuildCylinderZ(
        float x, float y, float radius, float zStart, float zEnd, int segments)
    {
        Vector3[] vertices = new Vector3[segments * 2 + 2];
        Vector2[] uv = new Vector2[vertices.Length];
        int[] triangles = new int[segments * 12];

        for (int i = 0; i < segments; i++)
        {
            float angle = 2f * Mathf.PI * i / segments;
            float px = Mathf.Cos(angle) * radius;
            float py = Mathf.Sin(angle) * radius;

            vertices[i] = new Vector3(x + px, y + py, zStart);
            vertices[segments + i] = new Vector3(x + px, y + py, zEnd);
            uv[i] = uv[segments + i] = new Vector2((float)i / segments, 0f);
        }

        int startCenter = segments * 2;
        int endCenter = startCenter + 1;
        vertices[startCenter] = new Vector3(x, y, zStart);
        vertices[endCenter] = new Vector3(x, y, zEnd);

        int t = 0;
        for (int i = 0; i < segments; i++)
        {
            int next = (i + 1) % segments;

            triangles[t++] = i;
            triangles[t++] = next;
            triangles[t++] = segments + next;
            triangles[t++] = i;
            triangles[t++] = segments + next;
            triangles[t++] = segments + i;

            triangles[t++] = startCenter;
            triangles[t++] = next;
            triangles[t++] = i;

            triangles[t++] = endCenter;
            triangles[t++] = segments + i;
            triangles[t++] = segments + next;
        }

        return MakeMesh("Nacela cilíndrica", vertices, triangles, uv);
    }

    private static Mesh MakeMesh(
        string meshName, Vector3[] vertices, int[] triangles, Vector2[] uv = null)
    {
        Mesh mesh = new Mesh
        {
            name = meshName,
            indexFormat = vertices.Length > 65535
                ? UnityEngine.Rendering.IndexFormat.UInt32
                : UnityEngine.Rendering.IndexFormat.UInt16
        };

        mesh.vertices = vertices;
        mesh.triangles = triangles;

        if (uv != null && uv.Length == vertices.Length)
            mesh.uv = uv;

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    private static string SafeName(string value)
    {
        return value.Replace(" ", "_")
            .Replace("ã", "a").Replace("á", "a").Replace("é", "e")
            .Replace("í", "i").Replace("ó", "o").Replace("ú", "u")
            .Replace("ç", "c").Replace("—", "_");
    }

#if UNITY_EDITOR
    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path))
            return;

        string parent = System.IO.Path.GetDirectoryName(path)?.Replace((char)92, '/');
        string folder = System.IO.Path.GetFileName(path);

        if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
            EnsureFolder(parent);

        if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(path))
            AssetDatabase.CreateFolder(parent, folder);
    }
#endif
}
