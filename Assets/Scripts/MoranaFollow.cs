using UnityEngine;

public class MoranaFollow : MonoBehaviour
{
    public Transform player;
    public float speed = 3f;
    public Vector3 offset = new Vector3(1.5f, 1.5f, 0f);

    private void Update()
    {
        if (player != null)
        {
            Vector3 targetPosition = player.position + offset;
            transform.position = Vector3.Lerp(transform.position, targetPosition, speed * Time.deltaTime);
        }
    }
}
