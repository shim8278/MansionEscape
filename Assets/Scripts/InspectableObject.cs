using UnityEngine;

public class InspectableObject : MonoBehaviour
{
    [Header("물체 이름")]
    public string objectName = "물체";

    [Header("조사 UI 제목")]
    public string inspectTitle = "물체 조사";

    [Header("조사 UI 내용")]
    [TextArea(5, 15)]
    public string inspectContent = "물체의 내용입니다.";

    [Header("시간 단서 설정")]
    public bool containsTimeClue = false;
    public string timeClue = "";

    public string GetInteractionText()
    {
        return "[E] " + objectName + " 조사하기";
    }

    public void Interact()
    {
        if (InspectUIManager.Instance == null)
            return;

        // 조사 UI 표시
        InspectUIManager.Instance.OpenUI(
            inspectTitle,
            inspectContent
        );

        // 시간 단서 획득
        if (containsTimeClue &&
            GameManager.Instance != null)
        {
            GameManager.Instance.CollectTimeClue(
                timeClue
            );
        }
    }
}