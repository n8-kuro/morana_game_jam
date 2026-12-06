using UnityEngine;

public class StartMenuOverlay : MonoBehaviour
{
    public GameObject menuPanel;
    public GameObject questGoalObject;
    public PlayerMovement playerMovement;

    private void Start()
    {
        if (menuPanel != null) menuPanel.SetActive(true);
        if (questGoalObject != null) questGoalObject.SetActive(false);

        if (playerMovement != null) playerMovement.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void StartGame()
    {
        if (menuPanel != null) menuPanel.SetActive(false);
        if (questGoalObject != null) questGoalObject.SetActive(true);

        if (playerMovement != null) playerMovement.enabled = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
