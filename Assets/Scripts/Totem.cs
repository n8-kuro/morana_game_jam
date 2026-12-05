using UnityEditor.Build.Content;
using UnityEngine;

public class Totem : MonoBehaviour
{
    public GameManager gameManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            gameManager.TotemCollected();
            Destroy(gameObject);
        }
    }
}
