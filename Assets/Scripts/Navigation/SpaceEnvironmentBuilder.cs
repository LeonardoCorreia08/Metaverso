#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public static class SpaceEnvironmentBuilder
{
    private const string SkyboxFolder = "Assets/Real Stars Skybox/StarSkybox04";
    private static readonly string[] FaceFiles =
    {
        "StarSkybox041.png", // +Z
        "StarSkybox042.png", // -Z
        "StarSkybox043.png", // +X
        "StarSkybox044.png", // -X
        "StarSkybox045.png", // +Y
        "StarSkybox046.png"  // -Y
    };

    public static bool CreateStarfieldCube(string objectName, float halfSize, string assetKey)
    {
        Texture2D[] faces = new Texture2D[FaceFiles.Length];
        for (int i = 0; i < FaceFiles.Length; i++)
        {
            string path = SkyboxFolder + "/" + FaceFiles[i];
            faces[i] = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (faces[i] == null)
            {
                Debug.LogWarning("Fundo espacial não carregado. Recurso ausente: " + path +
                    ". Importe Metaverso_Skybox_Estelar.zip na raiz do projeto.");
                return false;
            }
        }

        EnsureFolder("Assets/Materials/SpaceEnvironment");
        EnsureFolder("Assets/Models/Journey");

        string safeKey = string.IsNullOrWhiteSpace(assetKey) ? "Space" : assetKey.Replace(" ", "");
        Mesh skyMesh = CreateOrUpdateMesh(
            "Assets/Models/Journey/StarfieldCube_" + safeKey + ".asset",
            halfSize);

        // O projeto está no URP High Fidelity. Shader HDRP renderiza magenta no URP.
        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null)
            shader = Shader.Find("Unlit/Texture");
        if (shader == null)
        {
            Debug.LogError("Não foi encontrado um shader compatível para o fundo espacial.");
            return false;
        }

        Material[] materials = new Material[faces.Length];
        for (int i = 0; i < faces.Length; i++)
        {
            string materialPath = "Assets/Materials/SpaceEnvironment/Starfield_" +
                safeKey + "_Face_" + (i + 1).ToString("00") + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if (material == null)
            {
                material = new Material(shader);
                material.name = Path.GetFileNameWithoutExtension(materialPath);
                AssetDatabase.CreateAsset(material, materialPath);
            }
            else if (material.shader != shader)
            {
                material.shader = shader;
            }

            if (material.HasProperty("_UnlitColorMap"))
                material.SetTexture("_UnlitColorMap", faces[i]);
            if (material.HasProperty("_BaseColorMap"))
                material.SetTexture("_BaseColorMap", faces[i]);
            if (material.HasProperty("_MainTex"))
                material.SetTexture("_MainTex", faces[i]);
            if (material.HasProperty("_BaseMap"))
                material.SetTexture("_BaseMap", faces[i]);
            if (material.HasProperty("_UnlitColor"))
                material.SetColor("_UnlitColor", Color.white);
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", Color.white);
            if (material.HasProperty("_Color"))
                material.SetColor("_Color", Color.white);
            // O skybox é uma malha vista de dentro: desativa o back-face culling no URP.
            if (material.HasProperty("_Cull"))
                material.SetFloat("_Cull", 0f);
            if (material.HasProperty("_CullMode"))
                material.SetFloat("_CullMode", 0f);
            if (material.HasProperty("_DoubleSidedEnable"))
                material.SetFloat("_DoubleSidedEnable", 1f);
            material.doubleSidedGI = true;
            material.renderQueue = (int)RenderQueue.Geometry;
            EditorUtility.SetDirty(material);
            materials[i] = material;
        }

        GameObject existing = GameObject.Find(objectName);
        if (existing != null)
            Object.DestroyImmediate(existing);

        var background = new GameObject(objectName);
        background.transform.position = Vector3.zero;
        background.transform.rotation = Quaternion.identity;
        background.transform.localScale = Vector3.one;

        MeshFilter filter = background.AddComponent<MeshFilter>();
        filter.sharedMesh = skyMesh;
        MeshRenderer renderer = background.AddComponent<MeshRenderer>();
        renderer.sharedMaterials = materials;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        renderer.lightProbeUsage = LightProbeUsage.Off;
        renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
        renderer.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;

        Camera[] cameras = Object.FindObjectsByType<Camera>(FindObjectsSortMode.None);
        foreach (Camera camera in cameras)
        {
            if (camera.CompareTag("MainCamera"))
            {
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = Color.black;
                camera.farClipPlane = Mathf.Max(camera.farClipPlane, halfSize * 2.5f);
            }
        }

        EditorUtility.SetDirty(background);
        return true;
    }

    private static Mesh CreateOrUpdateMesh(string path, float halfSize)
    {
        Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (mesh == null)
        {
            mesh = new Mesh { name = Path.GetFileNameWithoutExtension(path) };
            AssetDatabase.CreateAsset(mesh, path);
        }
        else
        {
            mesh.Clear();
        }

        float h = halfSize;
        Vector3[][] faceVertices =
        {
            // +Z, viewed from inside
            new[] { new Vector3(-h, -h, h), new Vector3(-h, h, h), new Vector3(h, h, h), new Vector3(h, -h, h) },
            // -Z
            new[] { new Vector3(h, -h, -h), new Vector3(h, h, -h), new Vector3(-h, h, -h), new Vector3(-h, -h, -h) },
            // +X
            new[] { new Vector3(h, -h, h), new Vector3(h, h, h), new Vector3(h, h, -h), new Vector3(h, -h, -h) },
            // -X
            new[] { new Vector3(-h, -h, -h), new Vector3(-h, h, -h), new Vector3(-h, h, h), new Vector3(-h, -h, h) },
            // +Y
            new[] { new Vector3(-h, h, h), new Vector3(-h, h, -h), new Vector3(h, h, -h), new Vector3(h, h, h) },
            // -Y
            new[] { new Vector3(-h, -h, -h), new Vector3(-h, -h, h), new Vector3(h, -h, h), new Vector3(h, -h, -h) }
        };

        var vertices = new Vector3[24];
        var uvs = new Vector2[24];
        mesh.subMeshCount = 6;
        for (int face = 0; face < 6; face++)
        {
            int start = face * 4;
            for (int vertex = 0; vertex < 4; vertex++)
                vertices[start + vertex] = faceVertices[face][vertex];

            uvs[start] = new Vector2(0f, 0f);
            uvs[start + 1] = new Vector2(0f, 1f);
            uvs[start + 2] = new Vector2(1f, 1f);
            uvs[start + 3] = new Vector2(1f, 0f);
        }

        mesh.vertices = vertices;
        mesh.uv = uvs;
        for (int face = 0; face < 6; face++)
        {
            int start = face * 4;
            mesh.SetTriangles(new[]
            {
                start, start + 1, start + 2,
                start, start + 2, start + 3
            }, face);
        }
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        EditorUtility.SetDirty(mesh);
        return mesh;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path))
            return;

        string parent = Path.GetDirectoryName(path)?.Replace("\\", "/");
        string folder = Path.GetFileName(path);
        if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
            EnsureFolder(parent);
        if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(path))
            AssetDatabase.CreateFolder(parent, folder);
    }
}
#endif
