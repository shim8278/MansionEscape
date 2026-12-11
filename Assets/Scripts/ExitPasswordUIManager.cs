using UnityEngine;
using TMPro;

public class ExitPasswordUIManager : MonoBehaviour
{
    public static ExitPasswordUIManager Instance;

    [Header("현관문 비밀번호 UI")]
    public GameObject exitPasswordPanel;
    public TMP_Text passwordText;

    [Header("비밀번호 설정")]
    public string correctPassword = "4172";
    public string currentPassword = "";

    [Header("퍼즐 진행 상태")]
    public bool isSolved = false;

    [Header("플레이어 연결")]
    public PlayerMovement playerMovement;
    public PlayerInteraction playerInteraction;

    public bool IsOpen
    {
        get
        {
            return exitPasswordPanel != null &&
                   exitPasswordPanel.activeSelf;
        }
    }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        exitPasswordPanel.SetActive(false);

        currentPassword = "";

        UpdatePasswordText();
    }

    void Update()
    {
        // ESC키로 UI 닫기
        if (IsOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseUI();
        }
    }

    // 비밀번호 UI 열기
    public void OpenUI()
    {
        if (IsOpen || isSolved)
            return;

        currentPassword = "";

        UpdatePasswordText();

        exitPasswordPanel.SetActive(true);

        // 플레이어 조작 정지
        playerMovement.enabled = false;
        playerInteraction.enabled = false;

        // 마우스 커서 표시
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // 비밀번호 UI 닫기
    public void CloseUI()
    {
        if (!IsOpen)
            return;

        exitPasswordPanel.SetActive(false);

        currentPassword = "";

        UpdatePasswordText();

        playerMovement.enabled = true;
        playerInteraction.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // 숫자 버튼 입력
    public void AddNumber(string number)
    {
        if (!IsOpen || isSolved)
            return;

        // 최대 4자리까지만 입력
        if (currentPassword.Length >= 4)
            return;

        // 숫자만 입력 가능
        if (string.IsNullOrEmpty(number) ||
            number.Length != 1 ||
            number[0] < '0' ||
            number[0] > '9')
            return;

        currentPassword += number;

        UpdatePasswordText();
    }

    // 입력한 비밀번호 초기화
    public void ResetPassword()
    {
        currentPassword = "";

        UpdatePasswordText();
    }

    // 입력한 숫자를 화면에 표시
    void UpdatePasswordText()
    {
        string[] display =
        {
            "_", "_", "_", "_"
        };

        for (int i = 0; i < currentPassword.Length; i++)
        {
            display[i] = currentPassword[i].ToString();
        }

        passwordText.text = string.Join("  ", display);
    }

    // 비밀번호 정답 판정
    public void ConfirmPassword()
    {
        if (!IsOpen || isSolved)
            return;

        // 네 자리 미만 입력
        if (currentPassword.Length != 4)
        {
            if (MessageUIManager.Instance != null)
            {
                MessageUIManager.Instance.ShowMessage(
                    "비밀번호 네 자리를 입력하세요."
                );
            }

            return;
        }

        // 정답 처리
        if (currentPassword == correctPassword)
        {
            isSolved = true;

            // 비밀번호 UI 닫기
            CloseUI();

            // 잠금 해제 안내 메시지
            if (MessageUIManager.Instance != null)
            {
                MessageUIManager.Instance.ShowMessage(
                    "현관문의 잠금이 해제되었다."
                );
            }

            Debug.Log("현관문 비밀번호 정답");
        }

        // 오답 처리
        else
        {
            if (MessageUIManager.Instance != null)
            {
                MessageUIManager.Instance.ShowMessage(
                    "비밀번호가 일치하지 않습니다."
                );
            }

            // 입력 초기화
            ResetPassword();

            Debug.Log("현관문 비밀번호 오답");
        }
    }
}