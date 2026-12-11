using UnityEngine;
using TMPro;
using System.Collections;

public class PhoneUIManager : MonoBehaviour
{
    public static PhoneUIManager Instance;

    [Header("전화기 UI")]
    public GameObject phonePanel;
    public TMP_Text titleText;
    public TMP_Text subtitleText;
    public TMP_Text statusText;

    [Header("플레이어")]
    public PlayerMovement playerMovement;
    public PlayerInteraction playerInteraction;

    [Header("녹음 확인 여부")]
    public bool hasRecording0820 = false;
    public bool hasRecording0915 = false;
    public bool hasRecording1045 = false;
    public bool hasRecording1130 = false;

    [Header("전체 녹음 확인 여부")]
    public bool allRecordingsCompleted = false;

    [Header("최종 독백 상태")]
    public bool finalDialoguePlayed = false;
    public bool finalDialogueCompleted = false;

    [Header("현재 재생 상태")]
    public string currentTime = "";
    public int currentIndex = 0;

    public bool IsOpen { get; private set; }

    private string[] recordingLines;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        phonePanel.SetActive(false);
    }

    void Update()
    {
        if (!IsOpen)
            return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            NextRecording();
        }
    }

    // 시간별 녹음 열기
    public void OpenRecording(string time)
    {
        if (IsOpen)
            return;

        currentTime = time;
        currentIndex = 0;

        switch (time)
        {
            // 녹음 파일 01
            case "08:20":

                titleText.text =
                    "녹음 파일 01 — 확정된 초대 명단";

                recordingLines = new string[]
                {
                    "여기는 저택 관리실.",

                    "오늘 저녁 다과회에 참석할 손님 명단을 확인했습니다.",

                    "한지현 씨, 강민재 씨, 오혜린 씨, 백도윤 씨.",

                    "총 네 명의 손님이 초대되었습니다.",

                    "다만 최근 주인님을 찾아오는 정체불명의 인물이 있다는 이야기를 들었습니다.",

                    "오래전에 발생했던 사고와 관련하여 주인님께 여러 차례 편지를 보냈다고 합니다.",

                    "주인님께서는 그 편지를 읽으시고는 몹시 불쾌해하셨습니다.",

                    "이미 오래전에 끝난 일이라며, 다시는 그 사람을 저택에 들이지 말라고 지시하셨습니다.",

                    "오늘 저녁에는 초대 명단에 기재된 손님 외에는 누구도 출입할 수 없습니다.",

                    "명단은 최종 확정되었습니다.",

                    "…녹음 종료."
                };

                break;

            // 녹음 파일 02
            case "09:15":

                titleText.text =
                    "녹음 파일 02 — 준비되지 않은 자리";

                recordingLines = new string[]
                {
                    "집사 기록, 오후 아홉 시 십오 분.",

                    "손님들이 도착하기 전 다과회실을 확인했습니다.",

                    "그런데 이상합니다.",

                    "분명 준비된 의자는 네 개였는데, 식탁 끝에 의자가 하나 더 놓여 있습니다.",

                    "추가된 의자는 단 하나.",

                    "그 자리에는 손님의 이름도, 별도의 초대장도 준비되어 있지 않았습니다.",

                    "다만 별 문양이 새겨진 찻잔이 놓여 있었습니다.",

                    "비서에게 이 사실을 물었더니, 한동안 아무런 대답도 하지 않았습니다.",

                    "그러고는 오늘 밤 주인님께서 오래전의 잘못에 대한 대가를 치르게 될지도 모른다고 말했습니다.",

                    "최근 비서는 주인님 몰래 오래된 서류와 기록을 조사하고 있었습니다.",

                    "평소에는 사용하지 않던 서재에도 자주 드나들었고, 무언가를 저택 곳곳에 숨기는 모습도 보았습니다.",

                    "비서는 자신에게 무슨 일이 생기더라도 기록만큼은 반드시 누군가에게 발견되어야 한다고 했습니다.",

                    "대체 무엇을 알고 있는 것일까요.",

                    "…녹음 종료."
                };

                break;

            // 녹음 파일 03
            case "10:45":

                titleText.text =
                    "녹음 파일 03 — 초대받지 않은 방문객";

                recordingLines = new string[]
                {
                    "집사 기록, 오후 열 시 사십오 분.",

                    "다과회가 끝나 갈 무렵 누군가 저택의 현관문을 두드렸습니다.",

                    "하나, 둘, 셋…",

                    "총 일곱 번.",

                    "주인님의 지시에 따라 저는 문을 열지 않았습니다.",

                    "하지만 잠시 후 비서가 그 사람을 저택 안으로 들였습니다.",

                    "그 사람은 수년 전 발생한 사고의 유가족이라고 했습니다.",

                    "사고의 책임을 뒤집어쓴 채 세상을 떠난 가족의 억울함을 밝히기 위해 찾아왔다고 했습니다.",

                    "비서는 그동안 모아 온 증거를 방문객에게 건넸습니다.",

                    "그 서류에는 주인님께서 자신의 잘못을 감추기 위해 무고한 사람에게 모든 책임을 떠넘겼다는 사실이 기록되어 있었습니다.",

                    "방문객은 주인님께 직접 사과하고 모든 진실을 밝히라고 요구했습니다.",

                    "하지만 주인님께서는 비웃으며 이미 죽은 사람을 위해 무엇을 할 수 있겠느냐고 말씀하셨습니다.",

                    "두 사람 사이에 격렬한 언쟁이 벌어졌습니다.",

                    "다른 손님들이 돌아간 이후에도 그 방문객은 저택을 떠나지 않았습니다.",

                    "결국 주인님과 방문객은 다과회실에 단둘이 남았습니다.",

                    "그때부터였습니다.",

                    "저택의 분위기가 완전히 달라진 것은.",

                    "…녹음 종료."
                };

                break;

            // 녹음 파일 04
            case "11:30":

                titleText.text =
                    "녹음 파일 04 — 마지막 손님";

                recordingLines = new string[]
                {
                    "집사 기록, 오후 열한 시 삼십 분에 발생한 사건에 대한 추가 기록.",

                    "주인님께서 다과회실에서 쓰러진 채 발견되었습니다.",

                    "식탁 위에는 마시다 남긴 차와 이름 없는 찻잔이 놓여 있었습니다.",

                    "별 문양이 새겨진 다섯 번째 찻잔.",

                    "초대받지 않은 방문객이 사용했던 찻잔입니다.",

                    "비서가 남긴 기록과 방문객에게 전달한 서류를 모두 확인했습니다.",

                    "오래전 사고의 진실은 분명했습니다.",

                    "주인님께서는 자신의 잘못을 은폐하기 위해 한 사람에게 누명을 씌웠고, 그 사람은 끝내 억울함을 풀지 못한 채 세상을 떠났습니다.",

                    "방문객은 그 사람의 가족이었습니다.",

                    "진실을 밝히고 사과를 받기 위해 저택을 찾아왔지만, 주인님께서는 끝까지 자신의 잘못을 인정하지 않으셨습니다.",

                    "방문객은 결국 복수를 선택했습니다.",

                    "저는 사건의 증거가 될 만한 두 장의 사진을 확보했습니다.",

                    "첫 번째 사진에는 초대받은 네 명의 손님이 찍혀 있습니다.",

                    "두 번째 사진에는 주인님의 찻잔에 정체불명의 물질을 넣고 있는 다섯 번째 손님이 찍혀 있습니다.",

                    "사진을 확인하던 중, 방문객과 마주쳤습니다.",

                    "제가 모든 사실을 알아냈다는 것을 깨달은 방문객은 저택 밖으로 도망치려 했습니다.",

                    "하지만 현관문은 이미 잠겨 있었습니다.",

                    "방문객은 다급하게 다른 출구를 찾다가 계단에서 굴러떨어졌습니다.",

                    "의식을 잃었지만 아직 살아 있었습니다.",

                    "저는 혹시 모를 상황에 대비해 모든 기록을 남기기로 했습니다.",

                    "…지직…",

                    "이 녹음을 듣고 계신다면, 아마 지금쯤 저택을 돌아다니며 그날 밤의 흔적을 조사하고 계시겠지요.",

                    "비서의 일기장도 발견하셨을 겁니다.",

                    "숨겨진 기록도, 이름 없는 찻잔도 확인하셨겠지요.",

                    "처음 보는 장소인데도 모든 것이 이상하리만큼 익숙하지는 않으셨습니까?",

                    "그건 당연한 일입니다.",

                    "당신은 이미 그날 밤 이곳에 있었으니까요.",

                    "가족의 억울한 죽음에 대한 진실을 밝히기 위해 찾아온 사람.",

                    "초대 명단에 존재하지 않았던 다섯 번째 손님.",

                    "그리고 주인님을 죽인 범인.",

                    "……",

                    "그 사람은 바로 당신입니다.",

                    "…녹음 종료."
                };

                break;

            default:
                return;
        }

        IsOpen = true;

        phonePanel.SetActive(true);

        // 플레이어 이동 제한
        if (playerMovement != null)
        {
            playerMovement.enabled = false;
        }

        // 다른 물체 상호작용 제한
        if (playerInteraction != null)
        {
            playerInteraction.enabled = false;
        }

        // 마우스 커서 숨기기
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        ShowRecording();
    }

    // 현재 녹음 내용 표시
    void ShowRecording()
    {
        subtitleText.text =
            recordingLines[currentIndex];

        if (currentIndex == recordingLines.Length - 1)
        {
            statusText.text = "[SPACE] 녹음 종료";
        }
        else
        {
            statusText.text = "[SPACE] 다음";
        }
    }

    // 다음 녹음 내용
    void NextRecording()
    {
        currentIndex++;

        if (currentIndex >= recordingLines.Length)
        {
            FinishRecording();
            return;
        }

        ShowRecording();
    }

    // 녹음 확인 완료 처리
    void FinishRecording()
    {
        switch (currentTime)
        {
            case "08:20":
                hasRecording0820 = true;
                break;

            case "09:15":
                hasRecording0915 = true;
                break;

            case "10:45":
                hasRecording1045 = true;
                break;

            case "11:30":
                hasRecording1130 = true;
                break;
        }

        CheckAllRecordings();

        Debug.Log(
            currentTime + " 녹음 확인 완료"
        );

        CloseUI();
    }

    // 모든 녹음을 확인했는지 검사
    void CheckAllRecordings()
    {
        if (allRecordingsCompleted)
            return;

        if (hasRecording0820 &&
            hasRecording0915 &&
            hasRecording1045 &&
            hasRecording1130)
        {
            allRecordingsCompleted = true;

            Debug.Log("모든 녹음 확인 완료");
        }
    }

    // 전화기 UI 닫기
    void CloseUI()
    {
        phonePanel.SetActive(false);

        IsOpen = false;

        StartCoroutine(RestorePlayer());
    }

    // 플레이어 조작 복구
    IEnumerator RestorePlayer()
    {
        yield return null;

        while (Input.GetKey(KeyCode.Space))
        {
            yield return null;
        }

        if (IsOpen)
            yield break;

        // 모든 녹음을 확인했다면 최종 독백 실행
        if (allRecordingsCompleted &&
            !finalDialoguePlayed &&
            DialogueUIManager.Instance != null &&
            !DialogueUIManager.Instance.isTalking)
        {
            PlayFinalDialogue();

            yield break;
        }

        // 일반적인 녹음 종료 시 플레이어 복구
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

    void PlayFinalDialogue()
    {
        finalDialoguePlayed = true;

        DialogueUIManager.Instance.StartDialogue(
            new string[]
            {
            "……내가 범인이라고?",

            "잠깐만…….",

            "그래, 이제야 기억이 난다.",

            "나는 그 사람을 만나기 위해 이 저택에 왔었다.",

            "가족의 억울한 죽음에 대한 진실을 밝히기 위해서.",

            "몇 번이고 편지를 보냈지만 그는 단 한 번도 답하지 않았지.",

            "그러던 중 비서에게 연락이 왔다.",

            "진실을 증명할 수 있는 기록을 찾았다고 했다.",

            "그날 밤, 나는 비서의 도움을 받아 저택에 들어왔어.",

            "가족에게 씌워진 누명을 벗겨 달라고 부탁했다.",

            "하지만 그는 마지막까지 자신의 잘못을 인정하지 않았어.",

            "오히려 내 가족의 죽음을 비웃었지.",

            "그 순간부터는 모든 것이 흐릿해.",

            "정신을 차렸을 때 그는 이미 쓰러져 있었고…….",

            "나는 이곳에서 도망치려 했다.",

            "그리고 계단에서 떨어졌던 거야.",

            "비서의 일기장도, 액자 뒤에 숨겨져 있던 기록도…….",

            "이름 없는 별 문양 찻잔도 모두 나와 관련된 것이었어.",

            "처음 보는 장소인데도 모든 것이 익숙했던 이유가 있었구나.",

            "내가 찾고 있던 범인은…….",

            "……처음부터 나였어.",

            "과거의 진실을 밝히고 싶었을 뿐인데.",

            "결국 나도 돌이킬 수 없는 일을 저질렀구나.",

            "이제 이곳에 계속 머물러 있을 이유는 없어.",

            "녹음 속에 남겨진 숫자들을 시간순으로 조합하면 현관문을 열 수 있을 거야.",

            "밖으로 나가야겠어.",

            "그리고 내가 저지른 일에 대한 책임을 마주해야겠지."
            },
            () =>
            {
                finalDialogueCompleted = true;

                Debug.Log("최종 플레이어 독백 완료");
            }
        );
    }

    // 테스트용
    [ContextMenu("08:20 녹음 테스트")]
    public void TestRecording0820()
    {
        OpenRecording("08:20");
    }

    [ContextMenu("09:15 녹음 테스트")]
    public void TestRecording0915()
    {
        OpenRecording("09:15");
    }

    [ContextMenu("10:45 녹음 테스트")]
    public void TestRecording1045()
    {
        OpenRecording("10:45");
    }

    [ContextMenu("11:30 녹음 테스트")]
    public void TestRecording1130()
    {
        OpenRecording("11:30");
    }
}