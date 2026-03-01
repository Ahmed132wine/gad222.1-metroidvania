using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class Signboard : MonoBehaviour
{
    [Header("Dialogue Settings")]
    [TextArea(2, 3)]
    public string[] dialogueLines = new string[]
    {
        "Welcome to the forest!",
        "Press SPACE to continue..."
    };

    public float textRevealSpeed = 0.05f;

    [Header("References")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;

    [Header("Prompt Settings")]
    public GameObject promptCanvas; // Drag your PromptCanvas here
    public TextMeshProUGUI promptText; // Optional: if you want to change text dynamically
    public string promptMessage = "Press SPACE";
    public bool showPromptWhenNearby = true;

    private bool playerInRange = false;
    private bool isDialogueActive = false;
    private int currentLineIndex = 0;
    private Coroutine typingCoroutine;

    void Start()
    {
        // Find references if not assigned
        if (dialoguePanel == null)
            dialoguePanel = GameObject.Find("SignPanel");

        if (dialogueText == null && dialoguePanel != null)
            dialogueText = dialoguePanel.GetComponentInChildren<TextMeshProUGUI>();

        // Make sure panel is hidden at start
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        // Find prompt canvas if not assigned
        if (promptCanvas == null)
            promptCanvas = GameObject.Find("PromptCanvas");

        // Make sure prompt is hidden at start
        if (promptCanvas != null)
            promptCanvas.SetActive(false);

        // Set prompt text if we have a reference
        if (promptText != null)
            promptText.text = promptMessage;
    }

    void Update()
    {
        // Check if space is pressed using Input System
        if (playerInRange && Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (!isDialogueActive)
            {
                StartDialogue();
                // Hide prompt when dialogue starts
                if (promptCanvas != null)
                    promptCanvas.SetActive(false);
            }
            else
            {
                NextLine();
            }
        }
    }

    void StartDialogue()
    {
        isDialogueActive = true;
        currentLineIndex = 0;
        dialoguePanel.SetActive(true);
        ShowLine(currentLineIndex);
    }

    void ShowLine(int index)
    {
        if (index < dialogueLines.Length)
        {
            // Stop any existing typing coroutine
            if (typingCoroutine != null)
                StopCoroutine(typingCoroutine);

            // Start new typing effect
            typingCoroutine = StartCoroutine(TypeLine(dialogueLines[index]));
        }
    }

    System.Collections.IEnumerator TypeLine(string line)
    {
        dialogueText.text = "";

        foreach (char c in line.ToCharArray())
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(textRevealSpeed);
        }

        typingCoroutine = null;
    }

    void NextLine()
    {
        currentLineIndex++;

        if (currentLineIndex < dialogueLines.Length)
        {
            ShowLine(currentLineIndex);
        }
        else
        {
            EndDialogue();
            // Show prompt again after dialogue ends
            if (showPromptWhenNearby && playerInRange && promptCanvas != null)
                promptCanvas.SetActive(true);
        }
    }

    void EndDialogue()
    {
        isDialogueActive = false;
        dialoguePanel.SetActive(false);
        currentLineIndex = 0;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;

            // Show prompt when player enters range
            if (showPromptWhenNearby && promptCanvas != null && !isDialogueActive)
                promptCanvas.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;

            // Hide prompt when player leaves
            if (promptCanvas != null)
                promptCanvas.SetActive(false);

            // Force close dialogue if player walks away
            if (isDialogueActive)
            {
                EndDialogue();
            }
        }
    }

    // Optional: Make the prompt bounce or animate
    void LateUpdate()
    {
        if (promptCanvas != null && promptCanvas.activeSelf)
        {
            // Simple floating animation
            float bounceHeight = Mathf.Sin(Time.time * 3f) * 0.1f;
            promptCanvas.transform.localPosition = new Vector3(0, 1.5f + bounceHeight, 0);
        }
    }
}