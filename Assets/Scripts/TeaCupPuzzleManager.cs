using UnityEngine;

public class TeaCupPuzzleManager : MonoBehaviour
{
    public static TeaCupPuzzleManager Instance;

    [Header("찻잔 조사 여부")]
    public bool[] inspectedCups = new bool[5];

    [Header("조사한 찻잔 개수")]
    public int inspectedCount = 0;

    [Header("퍼즐 진행 상태")]
    public bool isSelectionMode = false;
    public bool isSolved = false;

    [Header("질문 UI")]
    public GameObject questionPanel;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        questionPanel.SetActive(false);
    }

    public void InspectCup(int cupNumber)
    {
        if (cupNumber < 1 || cupNumber > 5)
            return;

        if (isSolved || isSelectionMode)
            return;

        int index = cupNumber - 1;

        if (inspectedCups[index])
            return;

        inspectedCups[index] = true;
        inspectedCount++;

        Debug.Log("조사한 찻잔: " + inspectedCount + "/5");
    }

    public void CheckAllCups()
    {
        if (isSolved || isSelectionMode)
            return;

        if (inspectedCount >= 5)
        {
            isSelectionMode = true;

            // 질문창 계속 표시
            questionPanel.SetActive(true);
        }
    }

    public void SelectCup(int cupNumber)
    {
        if (!isSelectionMode || isSolved)
            return;

        if (DialogueUIManager.Instance == null)
            return;

        if (DialogueUIManager.Instance.isTalking)
            return;

        // 대화 중 질문창 숨기기
        questionPanel.SetActive(false);

        if (cupNumber == 5)
        {
            // 정답 처리
            isSolved = true;
            isSelectionMode = false;

            DialogueUIManager.Instance.StartDialogue(
                new string[]
                {
                    "이름 없는 다섯 번째 찻잔.",
                    "비서가 마련했다는 초대받지 않은 손님의 자리인가?",
                    "액자 뒤에 숨겨져 있던 기록에서도 그 사람에 관한 이야기가 나왔었지.",
                    "가족의 억울한 죽음 때문에 저택을 찾아온 사람….",
                    "그런데 왜 이 이야기가 이렇게 익숙하게 느껴지는 거지?",
                    "이상하네. 머리가 아파 온다.",
                    "일단 지금까지 발견한 기록들을 다시 생각해 보자.",
                    "시계가 가리키는 시간에 따라 전화기에 녹음된 내용이 달라진다고 했었지.",
                    "어쩌면 전화기 녹음에 그날 밤의 진실이 남아 있을지도 몰라.",
                    "한번 자세히 확인해 봐야겠다."
                }
            );
        }
        else
        {
            // 오답 처리
            DialogueUIManager.Instance.StartDialogue(
                new string[]
                {
                    "이 찻잔에는 초대된 손님의 이름이 적혀 있다.",
                    "다른 찻잔을 확인해 봐야 할 것 같다."
                },
                () =>
                {
                    // 대화 종료 후 질문 다시 표시
                    questionPanel.SetActive(true);
                }
            );
        }
    }
}