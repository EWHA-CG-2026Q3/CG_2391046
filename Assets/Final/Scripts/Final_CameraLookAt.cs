using UnityEngine;

public class Final_CameraLookAt : MonoBehaviour
{
    public Transform target;

    void LateUpdate()
    {
        if (target != null) transform.LookAt(target);
    }
}