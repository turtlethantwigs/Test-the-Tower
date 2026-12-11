using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    public GameObject panel;
    public TMP_Text nameText;
    public TMP_Text dialogueText;
    public Transform choiceContainer;
    public Button choiceButtonPrefab;
    public float typeSpeed = 0.03f;

    public bool IsTalking { get; private set; }

    private DialogueData current;
    private int index;
    private bool typing;
    private bool choosing;

    private void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    void Update()
    {
        if (!IsTalking || choosing) return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (typing) SkipTyping();
            else NextLine();
        }
    }

    public void StartDialogue(DialogueData data)
    {
        StopAllCoroutines();
        current = data;
        index = 0;
        IsTalking = true;
        panel.SetActive(true);
        nameText.text = data.speakerName;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        typing = true;
        dialogueText.text = "";

        foreach (char c in current.lines[index])
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(typeSpeed);
        }

        FinishLine();
    }

    void FinishLine()
    {
        typing = false;
        if (index == current.lines.Length - 1) ShowChoices();
    }
    void SkipTyping()
    {
        StopAllCoroutines();
        dialogueText.text = current.lines[index];
        FinishLine();
    }

    void ShowChoices()
    {
        if (current.choices == null || current.choices.Length == 0) return;
        choosing = true;

        foreach(Choice choice in current.choices)
        {
            Button button = Instantiate(choiceButtonPrefab, choiceContainer);
            button.GetComponentInChildren<TMP_Text>().text = choice.text;
            button.onClick.AddListener(() => PickChoice(choice));
        }
    }

    void PickChoice(Choice choice)
    {
        foreach (Transform child in choiceContainer) Destroy(child.gameObject);
        choosing = false;

        if (choice.text != null) StartDialogue(choice.next);
        else EndDialogue();
    }
    
    void EndDialogue()
    {
        IsTalking = false;
        panel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    void NextLine()
    {
        index++;
        if (index < current.lines.Length) StartCoroutine(TypeLine());
        else EndDialogue();
    }
}
