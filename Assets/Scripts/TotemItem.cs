using UnityEngine;

public class TotemItem : MonoBehaviour
{
    public TotemGameManager gameManager;
    public float rotateSpeed = 60f;

    private bool isCollected = false;

    private void Update()
    {
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isCollected || !other.CompareTag("Player")) return;
        isCollected = true;
        if(gameManager != null)
        {
            gameManager.CollectTotem();
        }
        Destroy(gameObject);
    }
}
