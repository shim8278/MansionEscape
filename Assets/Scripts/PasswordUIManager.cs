using UnityEngine;
using TMPro;

public class PasswordUIManager : MonoBehaviour
{
    public static PasswordUIManager Instance;

    [Header("비밀번호 UI")]
    public GameObject passwordPanel;
    public TMP_Text passwordText;

    [Header("플레이어")]
    public PlayerMovement playerMovement;

    [Header("비밀번호 설정")]
    public string correctPassword = "1533";
    public bool isSolved = false;

    [Header("액자 퍼즐 연결")]
    public PaintingPuzzle paintingPuzzle;

    private string inputPassword = "";

    public bool IsOpen { get; private set; }

    private int closedFrame = -1;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        passwordPanel.SetActive(false);
        IsOpen = false;

        UpdatePasswordText();
    }

    void Update()
    {
        // ESC키로 UI 닫기
        if (IsOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseUI();
        }
        else if (Time.frameCount > closedFrame &&
                 closedFrame >= 0)
        {
            playerMovement.enabled = true;
            closedFrame = -1;
        }
    }

    // 비밀번호 UI 열기
    public void OpenUI()
    {
        if (IsOpen || isSolved)
            return;

        IsOpen = true;

        inputPassword = "";
        UpdatePasswordText();

        passwordPanel.SetActive(true);

        // 플레이어 이동, 점프, 시점 회전 정지
        playerMovement.enabled = false;

        closedFrame = -1;

        // 마우스 커서 표시
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // 비밀번호 UI 닫기
    public void CloseUI()
    {
        if (!IsOpen)
            return;

        IsOpen = false;

        passwordPanel.SetActive(false);

        playerMovement.enabled = true;

        closedFrame = -1;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // 숫자 버튼 입력
    public void AddNumber(string number)
    {
        if (!IsOpen || isSolved)
            return;

        // 최대 4자리까지만 입력
        if (inputPassword.Length >= 4)
            return;

        if (number.Length != 1 ||
            number[0] < '0' || number[0] > '9')
            return;

        inputPassword += number;

        UpdatePasswordText();
    }

    // 입력한 비밀번호 초기화
    public void ResetPassword()
    {
        inputPassword = "";

        UpdatePasswordText();
    }

    // 입력한 숫자를 화면에 표시
    void UpdatePasswordText()
    {
        string[] display =
        {
            "_", "_", "_", "_"
        };

        for (int i = 0; i < inputPassword.Length; i++)
        {
            display[i] = inputPassword[i].ToString();
        }

        passwordText.text = string.Join("  ", display);
    }

    // 비밀번호 정답 판정
    public void CheckPassword()
    {
        if (!IsOpen || isSolved)
            return;

        // 네 자리 미만 입력
        if (inputPassword.Length != 4)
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
        if (inputPassword == correctPassword)
        {
            // 액자 연결 확인
            if (paintingPuzzle == null)
            {
                Debug.LogError("Painting Puzzle이 연결되지 않았습니다.");
                return;
            }

            if (paintingPuzzle.paintingObject == null)
            {
                Debug.LogError("Painting Object가 연결되지 않았습니다.");
                return;
            }

            // 퍼즐 완료
            isSolved = true;

            // 비밀번호 UI 닫기
            CloseUI();

            // 잠금 해제 안내 메시지
            if (MessageUIManager.Instance != null)
            {
                MessageUIManager.Instance.ShowMessage(
                    "잠금이 해제되었습니다."
                );
            }

            // 액자 회전 실행
            paintingPuzzle.RotatePainting();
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
        }
    }
}