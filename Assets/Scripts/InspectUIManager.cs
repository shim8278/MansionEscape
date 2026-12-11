using UnityEngine;
using System.Collections;
using TMPro;

public class InspectUIManager : MonoBehaviour
{
    public static InspectUIManager Instance;

    [Header("조사 UI")]
    public GameObject inspectPanel;
    public TMP_Text titleText;
    public TMP_Text contentText;

    [Header("플레이어")]
    public PlayerMovement playerMovement;

    public bool IsOpen { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        inspectPanel.SetActive(false);
        IsOpen = false;
    }

    void Update()
    {
        if (IsOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseUI();
        }
    }

    public void OpenUI(string title, string content)
    {
        if (IsOpen)
            return;

        titleText.text = title;
        contentText.text = content;

        IsOpen = true;
        inspectPanel.SetActive(true);

        // 플레이어 조작 정지
        playerMovement.enabled = false;

        // 책을 읽는 동안 마우스 숨기기
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void CloseUI()
    {
        if (!IsOpen)
            return;

        inspectPanel.SetActive(false);
        IsOpen = false;

        // UI를 닫은 다음 조작 복구
        StartCoroutine(RestorePlayer());
    }

    IEnumerator RestorePlayer()
    {
        // ESC 입력이 끝날 때까지 대기
        yield return null;

        while (Input.GetKey(KeyCode.Escape))
        {
            yield return null;
        }

        // 클릭형 UI가 열려 있다면 조작을 복구하지 않음
        if (IsOpen ||
            (PasswordUIManager.Instance != null &&
             PasswordUIManager.Instance.IsOpen))
        {
            yield break;
        }

        // 마우스 잠금 및 숨기기
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // 플레이어 조작 복구
        playerMovement.enabled = true;
    }
}