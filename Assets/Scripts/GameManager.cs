using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int totemsCollected = 0;
    public int totemsNeeded = 3;
    public string returnSceneName = "SpringVillage";

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }

    }

    public void TotemCollected()
    {
        totemsCollected++;
        Debug.Log("Тотемы: " +  totemsCollected + "/" + totemsNeeded);

        if (totemsCollected >= totemsNeeded)
        {
            SceneManager.LoadScene(returnSceneName);
        }
    }
}
