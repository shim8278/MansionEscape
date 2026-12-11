using UnityEngine;
using System.Collections;

public class ExitDoorInteraction : MonoBehaviour
{
    [Header("현관문 설정")]
    public Transform leftDoor;
    public Transform rightDoor;

    public float leftOpenAngle = -90f;
    public float rightOpenAngle = 90f;
    public float openSpeed = 2f;

    [Header("문 상태")]
    public bool isOpen = false;

    [Header("문 효과음")]
    public AudioSource doorAudio;

    private bool isMoving = false;

    private Quaternion leftClosedRotation;
    private Quaternion rightClosedRotation;

    private Quaternion leftOpenedRotation;
    private Quaternion rightOpenedRotation;

    void Start()
    {
        if (leftDoor == null || rightDoor == null)
        {
            Debug.LogError("왼쪽 문과 오른쪽 문을 연결해주세요.");
            enabled = false;
            return;
        }

        leftClosedRotation = leftDoor.localRotation;
        rightClosedRotation = rightDoor.localRotation;

        leftOpenedRotation = leftClosedRotation *
            Quaternion.Euler(0f, leftOpenAngle, 0f);

        rightOpenedRotation = rightClosedRotation *
            Quaternion.Euler(0f, rightOpenAngle, 0f);
    }

    public string GetInteractionText()
    {
        if (ExitPasswordUIManager.Instance != null &&
            ExitPasswordUIManager.Instance.isSolved)
        {
            return isOpen
                ? "[E] 현관문 닫기"
                : "[E] 현관문 열기";
        }

        return "[E] 현관문 조사하기";
    }

    public void Interact()
    {
        if (isMoving || !isActiveAndEnabled)
            return;

        if (ExitPasswordUIManager.Instance == null)
            return;

        // 비밀번호를 맞힌 경우 문 열기
        if (ExitPasswordUIManager.Instance.isSolved)
        {
            StartCoroutine(RotateDoors());
            return;
        }

        // 마지막 대화 완료 여부 확인
        if (PhoneUIManager.Instance == null ||
            !PhoneUIManager.Instance.finalDialogueCompleted)
        {
            if (MessageUIManager.Instance != null)
            {
                MessageUIManager.Instance.ShowMessage(
                    "아직 현관문을 열기 위한 단서가 부족하다."
                );
            }

            return;
        }

        // 현관문 비밀번호 UI 열기
        ExitPasswordUIManager.Instance.OpenUI();
    }

    IEnumerator RotateDoors()
    {
        isMoving = true;

        // 현관문 효과음 재생
        if (doorAudio != null)
        {
            doorAudio.Play();
        }

        Quaternion leftStart = leftDoor.localRotation;
        Quaternion rightStart = rightDoor.localRotation;

        Quaternion leftTarget = isOpen
            ? leftClosedRotation
            : leftOpenedRotation;

        Quaternion rightTarget = isOpen
            ? rightClosedRotation
            : rightOpenedRotation;

        float elapsed = 0f;

        float duration =
            1f / Mathf.Max(openSpeed, 0.01f);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);
            t = t * t * (3f - 2f * t);

            leftDoor.localRotation = Quaternion.Slerp(
                leftStart, leftTarget, t
            );

            rightDoor.localRotation = Quaternion.Slerp(
                rightStart, rightTarget, t
            );

            yield return null;
        }

        leftDoor.localRotation = leftTarget;
        rightDoor.localRotation = rightTarget;

        isOpen = !isOpen;
        isMoving = false;
    }
}