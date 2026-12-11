using UnityEngine;
using TMPro;
using System.Collections;

public class ClockUIManager : MonoBehaviour
{
    public static ClockUIManager Instance;

    [Header("시계 UI")]
    public GameObject clockPanel;
    public TMP_Text timeText;

    [Header("시계 바늘")]
    public RectTransform hourHand;
    public RectTransform minuteHand;

    [Header("현재 시간")]
    public int currentHour = 12;
    public int currentMinute = 0;

    [Header("시간 판정 상태")]
    public string confirmedTime = "";
    public bool isCorrectTime = false;

    [Header("시계 전용 안내 문구")]
    public TMP_Text clockMessageText;
    public float messageDisplayTime = 3f;

    private Coroutine clockMessageCoroutine;

    [Header("플레이어")]
    public PlayerMovement playerMovement;
    public PlayerInteraction playerInteraction;

    public bool IsOpen { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        clockPanel.SetActive(false);

        ClearClockMessage();
        UpdateClock();
    }

    void Update()
    {
        if (IsOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseUI();
        }
    }

    // 시계 UI 열기
    public void OpenUI()
    {
        if (IsOpen)
            return;

        IsOpen = true;

        ClearClockMessage();

        clockPanel.SetActive(true);
        UpdateClock();

        if (playerMovement != null)
        {
            playerMovement.enabled = false;
        }

        if (playerInteraction != null)
        {
            playerInteraction.enabled = false;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // 시계 UI 닫기
    public void CloseUI()
    {
        if (!IsOpen)
            return;

        ClearClockMessage();

        clockPanel.SetActive(false);

        IsOpen = false;

        StartCoroutine(RestorePlayer());
    }

    // 플레이어 조작 복구
    IEnumerator RestorePlayer()
    {
        yield return null;

        while (Input.GetKey(KeyCode.Escape))
        {
            yield return null;
        }

        if (IsOpen)
            yield break;

        if (playerMovement != null)
        {
            playerMovement.enabled = true;
        }

        if (playerInteraction != null)
        {
            playerInteraction.enabled = true;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // 시침 1시간 증가
    public void HourPlus()
    {
        currentHour++;

        if (currentHour > 12)
        {
            currentHour = 1;
        }

        UpdateClock();
    }

    // 시침 1시간 감소
    public void HourMinus()
    {
        currentHour--;

        if (currentHour < 1)
        {
            currentHour = 12;
        }

        UpdateClock();
    }

    // 분침 5분 증가
    public void MinutePlus()
    {
        currentMinute += 5;

        if (currentMinute >= 60)
        {
            currentMinute = 0;

            currentHour++;

            if (currentHour > 12)
            {
                currentHour = 1;
            }
        }

        UpdateClock();
    }

    // 분침 5분 감소
    public void MinuteMinus()
    {
        currentMinute -= 5;

        if (currentMinute < 0)
        {
            currentMinute = 55;

            currentHour--;

            if (currentHour < 1)
            {
                currentHour = 12;
            }
        }

        UpdateClock();
    }

    // 시계 바늘 및 시간 표시 갱신
    void UpdateClock()
    {
        timeText.text =
            $"{currentHour:00} : {currentMinute:00}";

        // 시침 회전
        float hourAngle =
            currentHour * 30f + currentMinute * 0.5f;

        hourHand.localRotation =
            Quaternion.Euler(0f, 0f, -hourAngle);

        // 분침 회전
        float minuteAngle =
            currentMinute * 6f;

        minuteHand.localRotation =
            Quaternion.Euler(0f, 0f, -minuteAngle);
    }

    // 시간 설정 및 정답 판정
    public void ConfirmTime()
    {
        if (!IsOpen || GameManager.Instance == null)
            return;

        string selectedTime =
            $"{currentHour:00}:{currentMinute:00}";

        isCorrectTime = false;
        confirmedTime = "";

        // 시간 단서 획득 여부 확인
        switch (selectedTime)
        {
            case "08:20":

                isCorrectTime =
                    GameManager.Instance.hasTime0820;

                break;

            case "09:15":

                isCorrectTime =
                    GameManager.Instance.hasTime0915;

                break;

            case "10:45":

                isCorrectTime =
                    GameManager.Instance.hasTime1045;

                break;

            case "11:30":

                isCorrectTime =
                    GameManager.Instance.hasTime1130;

                break;
        }

        // 잘못된 시간이거나 시간 단서가 없는 경우
        if (!isCorrectTime)
        {
            ClearClockMessage();

            if (clockMessageText != null)
            {
                clockMessageCoroutine =
                    StartCoroutine(ShowClockMessage());
            }

            return;
        }

        // 이전 녹음을 확인했는지 검사
        if (!CanPlayRecording(selectedTime))
        {
            isCorrectTime = false;

            ClearClockMessage();

            if (clockMessageText != null)
            {
                clockMessageCoroutine =
                    StartCoroutine(ShowOrderMessage());
            }

            return;
        }

        // 전화기 연결 확인
        if (PhoneInteraction.Instance == null)
        {
            isCorrectTime = false;

            Debug.LogWarning(
                "PhoneInteraction이 연결되지 않았습니다."
            );

            return;
        }

        // 정답 시간 저장
        confirmedTime = selectedTime;

        // 시계 UI 종료
        CloseUI();

        // 전화벨 재생
        PhoneInteraction.Instance.StartRinging(
            confirmedTime
        );

        // 안내 문구 표시
        if (MessageUIManager.Instance != null)
        {
            MessageUIManager.Instance.ShowMessage(
                "어디선가 전화벨이 울린다."
            );
        }

        Debug.Log(
            "정확한 시간 설정: " + confirmedTime
        );
    }

    // 녹음 순서 제한
    bool CanPlayRecording(string time)
    {
        if (PhoneUIManager.Instance == null)
            return false;

        switch (time)
        {
            // 첫 번째 녹음
            case "08:20":

                return true;

            // 두 번째 녹음
            case "09:15":

                return PhoneUIManager.Instance.hasRecording0820;

            // 세 번째 녹음
            case "10:45":

                return
                    PhoneUIManager.Instance.hasRecording0820 &&
                    PhoneUIManager.Instance.hasRecording0915;

            // 네 번째 녹음
            case "11:30":

                return
                    PhoneUIManager.Instance.hasRecording0820 &&
                    PhoneUIManager.Instance.hasRecording0915 &&
                    PhoneUIManager.Instance.hasRecording1045;

            default:

                return false;
        }
    }

    // 잘못된 시간 안내 문구
    IEnumerator ShowClockMessage()
    {
        clockMessageText.text =
            "아무런 변화도 일어나지 않는다.";

        yield return new WaitForSeconds(
            messageDisplayTime
        );

        clockMessageText.text = "";

        clockMessageCoroutine = null;
    }

    // 녹음 순서가 잘못된 경우 안내 문구
    IEnumerator ShowOrderMessage()
    {
        clockMessageText.text =
            "이전 시간의 기록부터 확인해야 할 것 같다.";

        yield return new WaitForSeconds(
            messageDisplayTime
        );

        clockMessageText.text = "";

        clockMessageCoroutine = null;
    }

    // 안내 문구 초기화
    void ClearClockMessage()
    {
        if (clockMessageCoroutine != null)
        {
            StopCoroutine(clockMessageCoroutine);

            clockMessageCoroutine = null;
        }

        if (clockMessageText != null)
        {
            clockMessageText.text = "";
        }
    }

    // 테스트용
    [ContextMenu("시계 UI 테스트")]
    public void TestClockUI()
    {
        OpenUI();
    }
}