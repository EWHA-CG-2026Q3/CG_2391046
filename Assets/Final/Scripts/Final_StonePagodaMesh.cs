using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_StonePagodaMesh : MonoBehaviour
{
    [Range(1, 9)] public int stories = 5;
    public float baseWidth = 2.4f;
    public float baseHeight = 0.6f;
    public float bodyHeight = 0.7f;
    public float roofHeight = 0.35f;
    public float roofOverhang = 0.35f;
    [Range(0.6f, 1f)] public float shrink = 0.85f;
    public float uvScale = 1f;

    Mesh mesh;
    List<Vector3> vertices = new List<Vector3>();
    List<Vector2> uvs = new List<Vector2>();
    List<int> triangles = new List<int>();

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
            mesh.name = "StonePagoda";
        }

        vertices.Clear();
        uvs.Clear();
        triangles.Clear();

        float half = baseWidth * 0.5f;
        float y = 0f;
        AddFrustum(y, y + baseHeight, half, half);
        y += baseHeight;
        AddFrustum(y, y + 0.15f, half + 0.1f, half + 0.1f);
        y += 0.15f;

        for (int i = 0; i < stories; i++)
        {
            float s = Mathf.Pow(shrink, i);
            float body = baseWidth * 0.3f * s;
            float h = bodyHeight * s;
            if (i == 0) h *= 1.3f;
            AddFrustum(y, y + h, body, body);
            y += h;

            float eave = body + roofOverhang * s;
            float r = roofHeight * s;
            AddFrustum(y, y + r * 0.3f, body, eave);
            y += r * 0.3f;
            AddFrustum(y, y + r * 0.7f, eave, body * 0.8f);
            y += r * 0.7f;
        }

        AddFrustum(y, y + 0.2f, 0.18f, 0.18f);
        y += 0.2f;
        for (int i = 0; i < 3; i++)
        {
            AddFrustum(y, y + 0.15f, 0.14f - i * 0.03f, 0.08f - i * 0.02f);
            y += 0.15f;
        }
        AddFrustum(y, y + 0.12f, 0.05f, 0f);

        mesh.Clear();
        mesh.SetVertices(vertices);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateTangents();
        mesh.RecalculateBounds();
        GetComponent<MeshFilter>().sharedMesh = mesh;
    }

    void AddFrustum(float y0, float y1, float h0, float h1)
    {
        for (int k = 0; k < 4; k++)
        {
            AddQuad(Corner(h0, y0, k), Corner(h1, y1, k), Corner(h1, y1, k + 1), Corner(h0, y0, k + 1));
        }
        AddQuad(Corner(h1, y1, 0), Corner(h1, y1, 3), Corner(h1, y1, 2), Corner(h1, y1, 1));
        AddQuad(Corner(h0, y0, 0), Corner(h0, y0, 1), Corner(h0, y0, 2), Corner(h0, y0, 3));
    }

    Vector3 Corner(float h, float y, int k)
    {
        k %= 4;
        float x = (k == 1 || k == 2) ? h : -h;
        float z = (k >= 2) ? h : -h;
        return new Vector3(x, y, z);
    }

    void AddQuad(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
    {
        int n = vertices.Count;
        vertices.Add(a);
        vertices.Add(b);
        vertices.Add(c);
        vertices.Add(d);

        float u = Vector3.Distance(a, d) * uvScale;
        float v = Vector3.Distance(a, b) * uvScale;
        uvs.Add(new Vector2(0f, 0f));
        uvs.Add(new Vector2(0f, v));
        uvs.Add(new Vector2(u, v));
        uvs.Add(new Vector2(u, 0f));

        triangles.Add(n);
        triangles.Add(n + 1);
        triangles.Add(n + 2);
        triangles.Add(n);
        triangles.Add(n + 2);
        triangles.Add(n + 3);
    }
}