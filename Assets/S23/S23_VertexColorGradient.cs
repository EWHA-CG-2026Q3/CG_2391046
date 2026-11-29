using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
public class S23_VertexColorGradient : MonoBehaviour
{
    public Color bottomColor = new Color(0.2f, 0.5f, 1f);
    public Color topColor = new Color(1f, 0.4f, 0.6f);

    void Start()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        Vector3[] vertices = mesh.vertices;
        Color[] colors = new Color[vertices.Length];

        for (int i = 0; i < vertices.Length; i++)
        {
            float t = vertices[i].y + 0.5f;
            colors[i] = Color.Lerp(bottomColor, topColor, t);
        }

        mesh.colors = colors;
    }
}