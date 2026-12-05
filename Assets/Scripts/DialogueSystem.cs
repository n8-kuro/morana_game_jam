using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
public class DialogueSystem : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;
    public string[] sentences;
    private int index = 0;
    public float typingSpeed = 0.05f;
    public float delayBetweenSentences = 3f;

    private void Start()
    {
        StartCoroutine(PlayDialogue());
    }
    IEnumerator PlayDialogue()
    {
        foreach(string sentence in sentences)
        {
            dialogueText.text = "";
            foreach (char letter in sentence.ToCharArray())
            {
                dialogueText.text += letter;
                yield return new WaitForSeconds(typingSpeed);
            }
            yield return new WaitForSeconds(delayBetweenSentences);
            dialogueText.text = "";
        }
    }
}
