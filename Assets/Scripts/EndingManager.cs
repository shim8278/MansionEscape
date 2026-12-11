using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class EndingManager : MonoBehaviour
{
    public static EndingManager Instance;

    [Header("엔딩 UI")]
    public GameObject endingPanel;
    public CanvasGroup endingCanvasGroup;

    public TMP_Text endingDialogueText;
    public TMP_Text titleText;
    public TMP_Text subtitleText;
    public TMP_Text clearText;
    public GameObject mainMenuButton;

    [Header("플레이어 연결")]
    public PlayerMovement playerMovement;
    public PlayerInteraction playerInteraction;

    [Header("연출 설정")]
    public float fadeDuration = 3f;
    public float titleFadeDuration = 2f;
    public float finalWaitTime = 2f;

    [Header("엔딩 크레딧 설정")]
    public float scrollSpeed = 70f;
    public float scrollPadding = 50f;

    [Header("메인 화면 씬")]
    public string mainMenuSceneName = "MainMenu";

    [Header("엔딩 진행 상태")]
    public bool isEnding = false;

    [Header("엔딩 독백")]
    [TextArea(5, 20)]
    public string endingCredits =
        "나는 마침내 저택을 벗어났다.\n\n" +
        "모든 진실을 알게 된 지금,\n" +
        "더 이상 도망칠 수는 없다.\n\n\n" +
        "그날 밤,\n" +
        "초대받지 않았던 다섯 번째 손님.\n\n\n" +
        "그리고 이 저택의 마지막 손님은….\n\n\n" +
        "바로 나였다.";

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        isEnding = false;

        endingCanvasGroup.alpha = 0f;
        endingCanvasGroup.interactable = false;
        endingCanvasGroup.blocksRaycasts = false;

        endingDialogueText.text = "";
        endingDialogueText.gameObject.SetActive(true);

        titleText.gameObject.SetActive(false);
        subtitleText.gameObject.SetActive(false);
        clearText.gameObject.SetActive(false);
        mainMenuButton.SetActive(false);

        endingPanel.SetActive(false);
    }

    public void StartEnding()
    {
        if (isEnding)
            return;

        isEnding = true;

        playerMovement.enabled = false;
        playerInteraction.enabled = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        StartCoroutine(EndingSequence());
    }

    IEnumerator EndingSequence()
    {
        endingPanel.transform.SetAsLastSibling();
        endingPanel.SetActive(true);

        endingCanvasGroup.blocksRaycasts = true;

        // 1. 화면 서서히 암전
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            endingCanvasGroup.alpha =
                Mathf.Clamp01(elapsed / fadeDuration);

            yield return null;
        }

        endingCanvasGroup.alpha = 1f;

        // 2. 엔딩 크레딧 재생
        yield return StartCoroutine(ScrollCredits());

        // 3. 크레딧 종료
        endingDialogueText.gameObject.SetActive(false);

        yield return new WaitForSecondsRealtime(
            finalWaitTime
        );

        // 4. 게임 제목 페이드인
        titleText.alpha = 0f;
        subtitleText.alpha = 0f;

        titleText.gameObject.SetActive(true);
        subtitleText.gameObject.SetActive(true);

        elapsed = 0f;

        while (elapsed < titleFadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float alpha = Mathf.Clamp01(
                elapsed / titleFadeDuration
            );

            titleText.alpha = alpha;
            subtitleText.alpha = alpha;

            yield return null;
        }

        titleText.alpha = 1f;
        subtitleText.alpha = 1f;

        // 5. 탈출 성공 및 버튼 표시
        clearText.gameObject.SetActive(true);
        mainMenuButton.SetActive(true);

        endingCanvasGroup.interactable = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("저택 탈출 성공!");
    }

    // 영화 크레딧처럼 텍스트 이동
    IEnumerator ScrollCredits()
    {
        endingDialogueText.gameObject.SetActive(true);
        endingDialogueText.text = endingCredits;

        endingDialogueText.ForceMeshUpdate();

        RectTransform creditRect =
            endingDialogueText.rectTransform;

        RectTransform panelRect =
            endingPanel.GetComponent<RectTransform>();

        // 실제 텍스트 길이에 맞춰 높이 설정
        float textHeight =
            endingDialogueText.preferredHeight;

        creditRect.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Vertical,
            textHeight
        );

        // 화면 아래와 위의 위치 자동 계산
        float startY =
            -panelRect.rect.height / 2f
            - textHeight / 2f
            - scrollPadding;

        float endY =
            panelRect.rect.height / 2f
            + textHeight / 2f
            + scrollPadding;

        creditRect.anchoredPosition =
            new Vector2(0f, startY);

        // 아래에서 위로 일정한 속도로 이동
        while (creditRect.anchoredPosition.y < endY)
        {
            float nextY = Mathf.MoveTowards(
                creditRect.anchoredPosition.y,
                endY,
                Mathf.Max(scrollSpeed, 1f) *
                Time.unscaledDeltaTime
            );

            creditRect.anchoredPosition =
                new Vector2(0f, nextY);

            yield return null;
        }
    }

    // 메인 화면으로 돌아가기
    public void GoToMainMenu()
    {
        if (!Application.CanStreamedLevelBeLoaded(
            mainMenuSceneName))
        {
            Debug.LogWarning(
                "메인 화면 씬이 아직 등록되지 않았습니다."
            );

            return;
        }

        Time.timeScale = 1f;

        SceneManager.LoadScene(mainMenuSceneName);
    }
}