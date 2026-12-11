using UnityEngine;
using UnityEngine.InputSystem;
public class NewMonoBehaviourScript : MonoBehaviour
{
    public DialogueData dialogue;
    public GameObject prompt;

    private bool playerNear;
    void Update()
    {
        bool canTalk = playerNear && !DialogueManager.Instance.IsTalking;
        if (prompt) prompt.SetActive(canTalk);

        if (canTalk && Keyboard.current.eKey.wasPressedThisFrame)
            DialogueManager.Instance.StartDialogue(dialogue);
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) playerNear = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) playerNear = false;
    }
}
