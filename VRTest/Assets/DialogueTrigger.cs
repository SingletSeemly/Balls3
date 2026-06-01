using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    public DialogueUI dialogueUI;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered)
            return;

        if (other.CompareTag("Player"))
        {
            hasTriggered = true;

            dialogueUI.ShowDialogue();

            Debug.Log("Dialogue Triggered");
        }
    }
}