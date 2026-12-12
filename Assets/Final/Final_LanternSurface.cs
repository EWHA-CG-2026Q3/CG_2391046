using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_LanternSurface : MonoBehaviour
{
    [Range(3, 64)] public int uSegments = 24;
    [Range(2, 64)] public int vSegments = 16;
    public Vector2 p0 = new Vector2(0.12f, 0f);
    public Vector2 p1 = new Vector2(0.42f, 0.12f);
    public Vector2 p2 = new Vector2(0.40f, 0.55f);
    public Vector2 p3 = new Vector2(0.10f, 0.65f);

    Mesh mesh;

    void Start()
    {
        Build();
    }

    void OnValidate()
    {
        Build();
    }

    void Build()
    {
        if (mesh == null)
        {
            mesh = new Mesh();
            mesh.name = "LanternSurface";
        }

        int count = (uSegments + 1) * (vSegments + 1);
        Vector3[] vertices = new Vector3[count];
        Vector3[] normals = new Vector3[count];
        Vector2[] uvs = new Vector2[count];
        int[] triangles = new int[uSegments * vSegments * 6];

        for (int i = 0; i <= vSegments; i++)
        {
            float t = (float)i / vSegments;
            Vector2 c = Bezier(t);
            Vector2 d = BezierDerivative(t);
            for (int j = 0; j <= uSegments; j++)
            {
                float u = (float)j / uSegments;
                float angle = u * Mathf.PI * 2f;
                float cos = Mathf.Cos(angle);
                float sin = Mathf.Sin(angle);
                int k = i * (uSegments + 1) + j;
                vertices[k] = new Vector3(c.x * cos, c.y, c.x * sin);
                normals[k] = new Vector3(d.y * cos, -d.x, d.y * sin).normalized;
                uvs[k] = new Vector2(u, t);
            }
        }

        int n = 0;
        for (int i = 0; i < vSegments; i++)
        {
            for (int j = 0; j < uSegments; j++)
            {
                int a = i * (uSegments + 1) + j;
                int b = a + uSegments + 1;
                triangles[n++] = a;
                triangles[n++] = b;
                triangles[n++] = b + 1;
                triangles[n++] = a;
                triangles[n++] = b + 1;
                triangles[n++] = a + 1;
            }
        }

        mesh.Clear();
        mesh.vertices = vertices;
        mesh.normals = normals;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateTangents();
        mesh.RecalculateBounds();
        GetComponent<MeshFilter>().sharedMesh = mesh;
    }

    Vector2 Bezier(float t)
    {
        float s = 1f - t;
        return s * s * s * p0 + 3f * s * s * t * p1 + 3f * s * t * t * p2 + t * t * t * p3;
    }

    Vector2 BezierDerivative(float t)
    {
        float s = 1f - t;
        return 3f * s * s * (p1 - p0) + 6f * s * t * (p2 - p1) + 3f * t * t * (p3 - p2);
    }
}