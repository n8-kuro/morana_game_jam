using UnityEngine;
using UnityEngine.SceneManagement;

public class SpringEnding : MonoBehaviour
{
    public string startSceneName = "Winter Village";

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.BackQuote) || Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.M))
        {
            SceneManager.LoadScene(startSceneName);
        }
    }
}
