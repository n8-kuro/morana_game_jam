using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 5f, -5f);

    private void LateUpdate()
    {
        if (target != null )
        {
            transform.position = target.position + offset;
            transform.LookAt(target);
        }
    }
}
