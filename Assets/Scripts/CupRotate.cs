using UnityEngine;
using UnityEngine.EventSystems;

public class CupRotate : MonoBehaviour, IDragHandler
{
    [Header("회전 설정")]
    public Camera inspectCamera;
    public float rotateSpeed = 0.4f;

    [Header("시간 단서 설정")]
    public Transform clueCup;
    public Transform timeClueText;

    public float revealThreshold = 0.6f;

    private Transform targetCup;
    private Quaternion initialRotation;

    public void SetTarget(Transform newTarget)
    {
        targetCup = newTarget;

        if (targetCup != null)
        {
            initialRotation = targetCup.rotation;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (targetCup == null || inspectCamera == null)
            return;

        float mouseX = eventData.delta.x;
        float mouseY = eventData.delta.y;

        targetCup.Rotate(
            inspectCamera.transform.up,
            -mouseX * rotateSpeed,
            Space.World
        );

        targetCup.Rotate(
            inspectCamera.transform.right,
            mouseY * rotateSpeed,
            Space.World
        );

        CheckTimeClue();
    }

    void CheckTimeClue()
    {
        if (targetCup != clueCup)
            return;

        if (GameManager.Instance == null ||
            timeClueText == null)
            return;

        if (GameManager.Instance.hasTime1130)
            return;

        Vector3 textDirection = -timeClueText.forward;

        Vector3 cameraDirection =
            (inspectCamera.transform.position -
            timeClueText.position).normalized;

        float dot = Vector3.Dot(
            textDirection,
            cameraDirection
        );

        Debug.Log("시간 단서 확인 값: " + dot);

        if (dot >= revealThreshold)
        {
            GameManager.Instance.CollectTimeClue("11:30");

            Debug.Log("11:30 시간 단서 획득 완료");
        }
    }

    public void ResetRotation()
    {
        if (targetCup != null)
        {
            targetCup.rotation = initialRotation;
        }
    }
}