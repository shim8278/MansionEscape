using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-100)]
public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance;

    [Header("일시정지 UI")]
    public GameObject pausePanel;
    public GameObject pauseWindow;
    public GameObject pauseGuidePanel;

    [Header("플레이어 연결")]
    public PlayerMovement playerMovement;
    public PlayerInteraction playerInteraction;

    [Header("연출 매니저")]
    public IntroManager introManager;
    public EndingManager endingManager;

    [Header("메인 화면 씬")]
    public string mainMenuSceneName = "MainMenu";

    [Header("진행 상태")]
    public bool isPaused = false;

    private bool resumePending = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        isPaused = false;

        pausePanel.SetActive(false);
        pauseWindow.SetActive(true);
        pauseGuidePanel.SetActive(false);

        Time.timeScale = 1f;
    }

    void Update()
    {
        // ESC키를 놓은 뒤 플레이어 조작 복구
        if (resumePending)
        {
            if (!Input.GetKey(KeyCode.Escape))
            {
                resumePending = false;

                playerMovement.enabled = true;
                playerInteraction.enabled = true;

                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }

            return;
        }

        if (!Input.GetKeyDown(KeyCode.Escape))
            return;

        // 이미 일시정지 상태인 경우
        if (isPaused)
        {
            // 조작 방법 화면이면 이전 메뉴로
            if (pauseGuidePanel.activeSelf)
            {
                CloseGuide();
            }
            else
            {
                ResumeGame();
            }

            return;
        }

        // 다른 UI가 열려 있으면 일시정지 금지
        if (IsOtherUIOpen())
            return;

        PauseGame();
    }

    bool IsOtherUIOpen()
    {
        // 오프닝 진행 중
        if (introManager != null &&
            introManager.isIntroPlaying)
            return true;

        // 엔딩 진행 중
        if (endingManager != null &&
            endingManager.isEnding)
            return true;

        // 책 및 일반 물체 조사
        if (InspectUIManager.Instance != null &&
            InspectUIManager.Instance.IsOpen)
            return true;

        // 액자 비밀번호
        if (PasswordUIManager.Instance != null &&
            PasswordUIManager.Instance.IsOpen)
            return true;

        // 찻잔 조사
        if (TeaCupUIManager.Instance != null &&
            TeaCupUIManager.Instance.IsOpen)
            return true;

        // 시계 퍼즐
        if (ClockUIManager.Instance != null &&
            ClockUIManager.Instance.IsOpen)
            return true;

        // 전화기 녹음
        if (PhoneUIManager.Instance != null &&
            PhoneUIManager.Instance.IsOpen)
            return true;

        // 플레이어 대화
        if (DialogueUIManager.Instance != null &&
            DialogueUIManager.Instance.isTalking)
            return true;

        // 현관문 비밀번호
        if (ExitPasswordUIManager.Instance != null &&
            ExitPasswordUIManager.Instance.IsOpen)
            return true;

        // 다른 연출로 플레이어 조작이 제한된 경우
        if (!playerMovement.enabled ||
            !playerInteraction.enabled)
            return true;

        return false;
    }

    // 게임 일시정지
    public void PauseGame()
    {
        if (isPaused || IsOtherUIOpen())
            return;

        isPaused = true;

        pausePanel.transform.SetAsLastSibling();

        pausePanel.SetActive(true);
        pauseWindow.SetActive(true);
        pauseGuidePanel.SetActive(false);

        playerMovement.enabled = false;
        playerInteraction.enabled = false;

        Time.timeScale = 0f;
        AudioListener.pause = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // 게임 계속하기
    public void ResumeGame()
    {
        if (!isPaused)
            return;

        isPaused = false;

        pausePanel.SetActive(false);
        pauseGuidePanel.SetActive(false);
        pauseWindow.SetActive(true);

        Time.timeScale = 1f;
        AudioListener.pause = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // ESC키 충돌 방지
        resumePending = true;
    }

    // 조작 방법 열기
    public void OpenGuide()
    {
        pauseWindow.SetActive(false);
        pauseGuidePanel.SetActive(true);
    }

    // 조작 방법 닫기
    public void CloseGuide()
    {
        pauseGuidePanel.SetActive(false);
        pauseWindow.SetActive(true);
    }

    // 메인 화면으로 돌아가기
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene(mainMenuSceneName);
    }

    // 게임 종료
    public void QuitGame()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
            Instance = null;
        }
    }
}