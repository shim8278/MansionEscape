using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("메인 화면 UI")]
    public GameObject mainMenuPanel;
    public GameObject guidePanel;

    [Header("게임 씬 이름")]
    public string gameSceneName = "EscapeRoom_Main";

    void Start()
    {
        Time.timeScale = 1f;

        mainMenuPanel.SetActive(true);
        guidePanel.SetActive(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        // ESC키로 조작 방법 창 닫기
        if (guidePanel.activeSelf &&
            Input.GetKeyDown(KeyCode.Escape))
        {
            CloseGuide();
        }
    }

    // 게임 시작
    public void StartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(gameSceneName);
    }

    // 조작 방법 열기
    public void OpenGuide()
    {
        mainMenuPanel.SetActive(false);
        guidePanel.SetActive(true);
    }

    // 조작 방법 닫기
    public void CloseGuide()
    {
        guidePanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    // 게임 종료
    public void QuitGame()
    {
        Debug.Log("게임을 종료합니다.");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}