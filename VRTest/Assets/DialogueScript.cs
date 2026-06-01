using UnityEngine;

public class DialogueUI : MonoBehaviour
{
    public GameObject dialoguePanel;

    void Start()
    {
        dialoguePanel.SetActive(false);
    }

    public void ShowDialogue()
    {
        dialoguePanel.SetActive(true);
    }

    public void HideDialogue()
    {
        dialoguePanel.SetActive(false);
    }
}