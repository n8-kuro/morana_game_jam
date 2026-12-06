using UnityEngine;
using TMPro;

public class NPCDialogue : MonoBehaviour
{
    [Header("Dialogue text")]
    public string npcName = "Старейшина";
    [TextArea(2, 5)]
    public string[] lines;

    [Header("UI Links")]
    public GameObject interactPromt;
    public GameObject dialoguePanel;
    public TMP_Text nameText;
    public TMP_Text bodyText;

    [Header("Control")]
    public KeyCode interactKey = KeyCode.E;
    public PlayerMovement playerMovement;

    private bool isPlayerNear = false;
    private bool isTalking = false;
    private int currentIndex = 0;

    public TMP_Text questGoalText;
    public string nextGoal = "Цель: войдите в портал у древнего алтаря";

    private void Start()
    {
        if(interactPromt  != null) interactPromt.SetActive(false);
        if(dialoguePanel != null) dialoguePanel.SetActive(false);
    }

    private void Update()
    {
        if(!isPlayerNear) return;
        if (Input.GetKeyDown(interactKey))
        {
            if (!isTalking)
                StartDialogue();
            else
                NextLine();
        }
    }

    public void StartDialogue()
    {
        if(lines == null || lines.Length == 0) return;

        isTalking = true;
        currentIndex = 0;

        if(interactPromt != null) interactPromt.SetActive(false);
        if(dialoguePanel != null) dialoguePanel.SetActive(true);
        if (nameText != null) nameText.text = npcName;
        if (bodyText != null) bodyText.text = lines[currentIndex];

        SetPlayerControl(false);
    }

    public void NextLine()
    {
        currentIndex++;
        if(currentIndex < lines.Length)
        {
            if (bodyText != null) bodyText.text = lines[currentIndex];
        }
        else
        {
            EndDialogue();
        }
    }

    public void EndDialogue()
    {
        isTalking = false;
        if(dialoguePanel != null) dialoguePanel.SetActive(false);
        if (isPlayerNear && interactPromt != null) interactPromt.SetActive(true);
        if (questGoalText != null) questGoalText.text = nextGoal;


        SetPlayerControl(true);
    }

    private void SetPlayerControl(bool enabled)
    {
        if(playerMovement != null) 
            playerMovement.enabled = enabled;   

        Cursor.lockState = enabled ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !enabled;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(!other.CompareTag("Player")) return;
        isPlayerNear = true;
        if(!isTalking && interactPromt != null)
            interactPromt.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        isPlayerNear = false;
        if (interactPromt != null) interactPromt.SetActive(false);
        if (isTalking) EndDialogue();

    }
}
