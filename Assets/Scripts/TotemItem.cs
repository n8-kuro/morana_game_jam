using UnityEngine;

public class TotemItem : MonoBehaviour
{
    public TotemGameManager gameManager;
    public HackMinigame hackMinigame;
    public float rotateSpeed = 60f;

    private bool isCollected = false;

    private void Update()
    {
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isCollected || !other.CompareTag("Player")) return;

        if (hackMinigame != null)
        {
            hackMinigame.StartHack(this);
        }
        else
        {
            CompletePurification();
        }
    }

    public void CompletePurification()
    {
        if (isCollected) return;
        isCollected = true;
        if (gameManager != null) gameManager.CollectTotem();
        Destroy(gameObject);
    }
}
