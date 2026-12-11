using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class SeasonPuzzleManager : MonoBehaviour
{
    public static SeasonPuzzleManager Instance;

    [Header("정답 순서")]
    public string[] correctOrder =
    {
        "가을", "겨울", "봄", "여름"
    };

    [Header("선택한 계절 순서")]
    public List<string> selectedSeasons = new List<string>();

    [Header("퍼즐 완료 여부")]
    public bool isSolved = false;

    [Header("선택 순서 UI")]
    public GameObject seasonOrderPanel;
    public TMP_Text orderText;

    [Header("퍼즐 보상")]
    public GameObject room2Key;
    public GameObject timeClue0915;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // 게임 시작 시 선택 순서 UI 숨기기
        seasonOrderPanel.SetActive(false);

        // 방2 열쇠 숨기기
        if (room2Key != null)
        {
            room2Key.SetActive(false);
        }

        // 09:15 시간 단서 숨기기
        if (timeClue0915 != null)
        {
            timeClue0915.SetActive(false);
        }

        UpdateOrderUI();
    }

    public void SelectSeason(string season)
    {
        // 이미 완료된 퍼즐은 선택 불가능
        if (isSolved)
            return;

        if (selectedSeasons.Count >= correctOrder.Length)
            return;

        // 선택한 계절 저장
        selectedSeasons.Add(season);

        // 선택 순서 UI 표시
        seasonOrderPanel.SetActive(true);

        // 실시간 선택 순서 업데이트
        UpdateOrderUI();

        Debug.Log("현재 순서: " +
            string.Join(" → ", selectedSeasons));

        // 모든 계절을 선택하면 정답 판정
        if (selectedSeasons.Count == correctOrder.Length)
        {
            CheckAnswer();
        }
    }

    void UpdateOrderUI()
    {
        string[] displayOrder =
        {
            "?", "?", "?", "?"
        };

        for (int i = 0; i < selectedSeasons.Count; i++)
        {
            displayOrder[i] = selectedSeasons[i];
        }

        orderText.text =
            string.Join(" → ", displayOrder);
    }

    void CheckAnswer()
    {
        for (int i = 0; i < correctOrder.Length; i++)
        {
            // 오답 처리
            if (selectedSeasons[i] != correctOrder[i])
            {
                if (MessageUIManager.Instance != null)
                {
                    MessageUIManager.Instance.ShowMessage(
                        "잘못된 순서입니다. 다시 시도하세요."
                    );
                }

                ResetPuzzle();
                return;
            }
        }

        // 퍼즐 완료 처리
        isSolved = true;

        // 선택 순서 UI 숨기기
        seasonOrderPanel.SetActive(false);

        // 정답 연출 실행
        MessageUIManager.Instance.StartCoroutine(SuccessSequence());
    }

    IEnumerator SuccessSequence()
    {
        // 첫 번째 안내 메시지
        if (MessageUIManager.Instance != null)
        {
            MessageUIManager.Instance.ShowMessage(
                "올바른 순서입니다."
            );
        }

        // 메시지 표시 시간만큼 대기
        float waitTime = MessageUIManager.Instance != null
            ? MessageUIManager.Instance.displayTime
            : 3f;

        yield return new WaitForSeconds(waitTime);

        // 방2 열쇠 등장
        if (room2Key != null)
        {
            room2Key.SetActive(true);
        }

        // 09:15 시간 단서 등장
        if (timeClue0915 != null)
        {
            timeClue0915.SetActive(true);
        }

        // 두 번째 안내 메시지
        if (MessageUIManager.Instance != null)
        {
            MessageUIManager.Instance.ShowMessage(
                "방 안 어딘가에서 열쇠가 떨어진 소리가 난다."
            );
        }
    }

    public void ResetPuzzle()
    {
        // 선택한 계절 초기화
        selectedSeasons.Clear();

        // 선택 순서 UI 초기화
        UpdateOrderUI();
    }
}