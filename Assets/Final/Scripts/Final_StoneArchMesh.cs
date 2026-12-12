using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_StoneArchMesh : MonoBehaviour
{
    [Range(2, 20)] public int segments = 9;
    public float innerRadius = 1.6f;
    public float outerRadius = 2.2f;
    public float width = 1.6f;
    [Range(0f, 0.05f)] public float gap = 0.01f;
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
            mesh.name = "StoneArch";
        }

        vertices.Clear();
        uvs.Clear();
        triangles.Clear();

        float step = Mathf.PI / segments;
        float xl = -width * 0.5f;
        float xr = width * 0.5f;

        for (int i = 0; i < segments; i++)
        {
            float a0 = i * step + gap;
            float a1 = (i + 1) * step - gap;
            Vector2 offset = new Vector2(i * 0.37f, i * 0.61f);

            Vector3 i0L = P(innerRadius, a0, xl);
            Vector3 i0R = P(innerRadius, a0, xr);
            Vector3 i1L = P(innerRadius, a1, xl);
            Vector3 i1R = P(innerRadius, a1, xr);
            Vector3 o0L = P(outerRadius, a0, xl);
            Vector3 o0R = P(outerRadius, a0, xr);
            Vector3 o1L = P(outerRadius, a1, xl);
            Vector3 o1R = P(outerRadius, a1, xr);

            AddQuad(o0L, o1L, o1R, o0R, offset);
            AddQuad(i0L, i0R, i1R, i1L, offset);
            AddQuad(i0R, o0R, o1R, i1R, offset);
            AddQuad(i0L, i1L, o1L, o0L, offset);
            AddQuad(i0L, o0L, o0R, i0R, offset);
            AddQuad(i1L, i1R, o1R, o1L, offset);
        }

        mesh.Clear();
        mesh.SetVertices(vertices);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateTangents();
        mesh.RecalculateBounds();
        GetComponent<MeshFilter>().sharedMesh = mesh;
    }

    Vector3 P(float r, float a, float x)
    {
        return new Vector3(x, Mathf.Sin(a) * r, -Mathf.Cos(a) * r);
    }

    void AddQuad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector2 offset)
    {
        int n = vertices.Count;
        vertices.Add(a);
        vertices.Add(b);
        vertices.Add(c);
        vertices.Add(d);

        float u = Vector3.Distance(a, b) * uvScale;
        float v = Vector3.Distance(a, d) * uvScale;
        uvs.Add(offset);
        uvs.Add(offset + new Vector2(u, 0f));
        uvs.Add(offset + new Vector2(u, v));
        uvs.Add(offset + new Vector2(0f, v));

        triangles.Add(n);
        triangles.Add(n + 1);
        triangles.Add(n + 2);
        triangles.Add(n);
        triangles.Add(n + 2);
        triangles.Add(n + 3);
    }
}