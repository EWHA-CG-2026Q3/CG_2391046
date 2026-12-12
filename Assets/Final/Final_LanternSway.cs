using UnityEngine;

public class Final_LanternSway : MonoBehaviour
{
    public float angle = 6f;
    public float speed = 1.2f;
    public float timeOffset = 0f;

    void Update()
    {
        float t = Time.time * speed + timeOffset;
        transform.localRotation = Quaternion.Euler(Mathf.Sin(t) * angle, 0f, Mathf.Sin(t * 0.7f) * angle * 0.6f);
    }
}