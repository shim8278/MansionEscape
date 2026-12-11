using UnityEngine;
using TMPro;
using System;
using System.Collections;

public class DialogueUIManager : MonoBehaviour
{
    public static DialogueUIManager Instance;

    [Header("대화 UI")]
    public GameObject dialoguePanel;
    public TMP_Text speakerText;
    public TMP_Text dialogueText;
    public TMP_Text nextText;

    [Header("플레이어")]
    public PlayerMovement playerMovement;
    public PlayerInteraction playerInteraction;

    [Header("대화 진행 상태")]
    public bool isTalking = false;
    public int currentIndex = 0;

    private string[] dialogueLines;
    private Action onDialogueFinished;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        dialoguePanel.SetActive(false);
    }

    void Update()
    {
        if (!isTalking)
            return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            NextDialogue();
        }
    }

    public void StartDialogue(
        string[] lines,
        Action onFinished = null)
    {
        if (isTalking || lines == null || lines.Length == 0)
            return;

        dialogueLines = lines;
        currentIndex = 0;
        onDialogueFinished = onFinished;

        isTalking = true;

        dialoguePanel.SetActive(true);

        speakerText.text = "플레이어";

        if (playerMovement != null)
            playerMovement.enabled = false;

        if (playerInteraction != null)
            playerInteraction.enabled = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        ShowDialogue();
    }

    void ShowDialogue()
    {
        dialogueText.text = dialogueLines[currentIndex];

        if (currentIndex == dialogueLines.Length - 1)
        {
            nextText.text = "[SPACE] 대화 종료";
        }
        else
        {
            nextText.text = "[SPACE] 다음 대화";
        }
    }

    void NextDialogue()
    {
        currentIndex++;

        if (currentIndex >= dialogueLines.Length)
        {
            EndDialogue();
            return;
        }

        ShowDialogue();
    }

    void EndDialogue()
    {
        isTalking = false;

        dialoguePanel.SetActive(false);

        StartCoroutine(RestorePlayer());
    }

    IEnumerator RestorePlayer()
    {
        yield return null;

        while (Input.GetKey(KeyCode.Space))
        {
            yield return null;
        }

        if (playerMovement != null)
            playerMovement.enabled = true;

        if (playerInteraction != null)
            playerInteraction.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Action callback = onDialogueFinished;
        onDialogueFinished = null;

        callback?.Invoke();
    }

    [ContextMenu("대화 테스트")]
    public void TestDialogue()
    {
        StartDialogue(new string[]
        {
            "이름 없는 다섯 번째 찻잔.",
            "그날 밤, 이 자리에 초대받지 않은 사람이 있었다.",
            "마지막 손님은 누구였을까?"
        });
    }
}