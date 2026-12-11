using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class IntroManager : MonoBehaviour
{
    [Header("오프닝 UI")]
    public GameObject introPanel;
    public CanvasGroup introCanvasGroup;
    public TMP_Text introText;

    [Header("눈 깜빡임 UI")]
    public Image eyeBlinkImage;

    private Material eyeMaterial;
    private Image backgroundImage;

    [Header("플레이어 연결")]
    public PlayerMovement playerMovement;
    public PlayerInteraction playerInteraction;

    [Header("오프닝 설정")]
    public bool playIntro = true;

    public float initialWaitTime = 0.3f;
    public float textFadeDuration = 0.3f;
    public float textDisplayTime = 1.2f;
    public float screenFadeDuration = 1f;

    [Header("첫 번째 눈 깜빡임")]
    public float firstOpenAmount = 0.45f;
    public float firstOpenDuration = 0.65f;
    public float firstHoldDuration = 0.3f;

    [Header("두 번째 눈 깜빡임")]
    public float secondOpenAmount = 0.8f;
    public float secondOpenDuration = 0.5f;
    public float secondHoldDuration = 0.45f;

    [Header("눈 감기 설정")]
    public float blinkCloseDuration = 0.25f;
    public float closedHoldDuration = 0.2f;

    [Header("눈꺼풀 표현")]
    [Range(0.01f, 0.3f)]
    public float edgeSoftness = 0.12f;

    [Range(0f, 1f)]
    public float eyeCurve = 0.3f;

    [Header("진행 상태")]
    public bool isIntroPlaying = false;

    [Header("검은 화면 독백")]
    [TextArea(2, 4)]
    public string[] introLines =
    {
        "……으윽.",
        "머리가 깨질 듯이 아파…….",
        "여긴…… 어디지?"
    };

    [Header("저택에서의 첫 대화")]
    [TextArea(2, 4)]
    public string[] dialogueLines =
    {
        "아무것도 기억나지 않아…….",
        "분명 무슨 일이 있었던 것 같은데.",
        "처음 보는 장소인데도 어쩐지 낯설지가 않아.",
        "대체 이곳에서 무슨 일이 있었던 거지?",
        "일단 주변을 조사해 보자.",
        "이곳에서 나갈 방법을 찾아야겠어."
    };

    void Start()
    {
        // 오프닝 생략
        if (!playIntro)
        {
            introPanel.SetActive(false);
            isIntroPlaying = false;
            return;
        }

        // UI 연결 확인
        if (eyeBlinkImage == null ||
            eyeBlinkImage.material == null ||
            !eyeBlinkImage.material.HasProperty("_OpenAmount"))
        {
            Debug.LogError(
                "EyeBlinkImage와 SoftEyeBlink Material을 확인해주세요."
            );

            introPanel.SetActive(false);
            return;
        }

        isIntroPlaying = true;

        // 플레이어 조작 제한
        playerMovement.enabled = false;
        playerInteraction.enabled = false;

        // 마우스 커서 숨기기
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // 오프닝 UI 활성화
        introPanel.transform.SetAsLastSibling();
        introPanel.SetActive(true);

        introCanvasGroup.alpha = 1f;
        introCanvasGroup.blocksRaycasts = true;
        introCanvasGroup.interactable = false;

        // 기존 검은 배경
        backgroundImage =
            introPanel.GetComponent<Image>();

        if (backgroundImage != null)
        {
            backgroundImage.enabled = true;
            backgroundImage.color = Color.black;
        }

        // 독백 텍스트 초기화
        introText.gameObject.SetActive(true);
        introText.text = "";
        introText.alpha = 0f;

        // Material 복제
        eyeMaterial = new Material(
            eyeBlinkImage.material
        );

        eyeBlinkImage.material = eyeMaterial;

        eyeMaterial.SetFloat(
            "_OpenAmount", 0f
        );

        eyeMaterial.SetFloat(
            "_Softness", edgeSoftness
        );

        eyeMaterial.SetFloat(
            "_Curve", eyeCurve
        );

        eyeBlinkImage.gameObject.SetActive(false);

        StartCoroutine(IntroSequence());
    }

    IEnumerator IntroSequence()
    {
        // 시작 전 대기
        yield return new WaitForSecondsRealtime(
            initialWaitTime
        );

        // 검은 화면 독백
        foreach (string line in introLines)
        {
            introText.text = line;

            yield return StartCoroutine(
                FadeText(0f, 1f)
            );

            yield return new WaitForSecondsRealtime(
                textDisplayTime
            );

            yield return StartCoroutine(
                FadeText(1f, 0f)
            );
        }

        introText.text = "";
        introText.gameObject.SetActive(false);

        yield return new WaitForSecondsRealtime(0.3f);

        // 눈꺼풀 UI 활성화
        eyeBlinkImage.gameObject.SetActive(true);

        eyeMaterial.SetFloat(
            "_OpenAmount", 0f
        );

        // 기존 검은 배경 숨기기
        if (backgroundImage != null)
        {
            backgroundImage.enabled = false;
        }

        // 자연스러운 눈 깜빡임
        yield return StartCoroutine(
            BlinkSequence()
        );

        // 오프닝 UI 종료
        eyeBlinkImage.gameObject.SetActive(false);

        introCanvasGroup.alpha = 0f;
        introCanvasGroup.blocksRaycasts = false;

        introPanel.SetActive(false);

        yield return new WaitForSecondsRealtime(0.3f);

        // 기존 대화 UI 실행
        if (DialogueUIManager.Instance != null)
        {
            DialogueUIManager.Instance.StartDialogue(
                dialogueLines,
                FinishIntro
            );
        }
        else
        {
            FinishIntro();
        }
    }

    // 독백 글씨 페이드 효과
    IEnumerator FadeText(
        float startAlpha,
        float endAlpha)
    {
        float elapsed = 0f;

        while (elapsed < textFadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(
                elapsed / textFadeDuration
            );

            t = Mathf.SmoothStep(0f, 1f, t);

            introText.alpha = Mathf.Lerp(
                startAlpha,
                endAlpha,
                t
            );

            yield return null;
        }

        introText.alpha = endAlpha;
    }

    // 눈 깜빡임 순서
    IEnumerator BlinkSequence()
    {
        // 첫 번째: 눈을 살짝 뜨기
        yield return StartCoroutine(
            AnimateEye(0f, 0.45f, 0.5f)
        );

        yield return new WaitForSecondsRealtime(0.2f);

        // 눈을 다시 감기
        yield return StartCoroutine(
            AnimateEye(0.45f, 0f, 0.18f)
        );

        yield return new WaitForSecondsRealtime(0.15f);

        // 두 번째: 천천히 눈을 완전히 뜨기
        yield return StartCoroutine(
            AnimateEye(0f, 1f, screenFadeDuration)
        );
    }

    // Shader를 이용한 눈꺼풀 움직임
    IEnumerator AnimateEye(
        float startAmount,
        float endAmount,
        float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(
                elapsed / duration
            );

            // 자연스러운 가속 및 감속
            t = Mathf.SmoothStep(0f, 1f, t);

            float amount = Mathf.Lerp(
                startAmount,
                endAmount,
                t
            );

            eyeMaterial.SetFloat(
                "_OpenAmount",
                amount
            );

            yield return null;
        }

        eyeMaterial.SetFloat(
            "_OpenAmount",
            endAmount
        );
    }

    // 오프닝 종료
    void FinishIntro()
    {
        StartCoroutine(RestorePlayer());
    }

    IEnumerator RestorePlayer()
    {
        // 대화 종료 직후 점프 방지
        while (Input.GetKey(KeyCode.Space))
        {
            yield return null;
        }

        yield return null;

        playerMovement.enabled = true;
        playerInteraction.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        isIntroPlaying = false;

        Debug.Log("오프닝 종료 - 게임 시작");
    }

    // 복제한 Material 정리
    void OnDestroy()
    {
        if (eyeMaterial != null)
        {
            Destroy(eyeMaterial);
        }
    }
}