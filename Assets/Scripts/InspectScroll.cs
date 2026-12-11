using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class InspectScroll : MonoBehaviour
{
    [Header("스크롤 UI")]
    public ScrollRect scrollRect;

    [Header("스크롤 설정")]
    public float scrollSpeed = 80f;

    void OnEnable()
    {
        StartCoroutine(ResetScroll());
    }

    void Update()
    {
        if (scrollRect == null ||
            scrollRect.content == null ||
            scrollRect.viewport == null)
            return;

        // 마우스 휠 입력 확인
        float scroll = Input.mouseScrollDelta.y;

        if (scroll == 0f)
            return;

        // 실제 스크롤 가능한 길이 계산
        float scrollableHeight =
            scrollRect.content.rect.height -
            scrollRect.viewport.rect.height;

        // 내용이 짧으면 스크롤하지 않음
        if (scrollableHeight <= 0f)
            return;

        scrollRect.StopMovement();

        // 스크롤 위치 변경
        scrollRect.verticalNormalizedPosition =
            Mathf.Clamp01(
                scrollRect.verticalNormalizedPosition +
                scroll * scrollSpeed / scrollableHeight
            );
    }

    IEnumerator ResetScroll()
    {
        // UI의 텍스트 및 레이아웃 갱신 대기
        yield return null;

        if (scrollRect == null)
            yield break;

        Canvas.ForceUpdateCanvases();

        LayoutRebuilder.ForceRebuildLayoutImmediate(
            scrollRect.content
        );

        scrollRect.StopMovement();

        // 항상 맨 위에서 시작
        scrollRect.verticalNormalizedPosition = 1f;
    }
}