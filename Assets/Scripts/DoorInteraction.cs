using UnityEngine;
using System.Collections;

public class DoorInteraction : MonoBehaviour
{
    public enum RequiredKey
    {
        None,
        Room1,
        Room2
    }

    [Header("문 설정")]
    public Transform doorObject;
    public float openAngle = 90f;
    public float openSpeed = 2f;

    [Header("잠금 설정")]
    public bool isLocked = false;
    public RequiredKey requiredKey = RequiredKey.None;

    [Header("문 효과음")]
    public AudioSource doorAudio;
    public AudioClip lockedDoorSound;

    private bool isOpen = false;
    private bool isMoving = false;

    private Quaternion closedRotation;
    private Quaternion openedRotation;

    void Start()
    {
        if (doorObject == null)
        {
            Debug.LogError("Door Object가 연결되지 않았습니다.");
            enabled = false;
            return;
        }

        // Audio Source 자동 연결
        if (doorAudio == null)
        {
            doorAudio = GetComponent<AudioSource>();
        }

        // 문 회전 설정
        closedRotation = doorObject.localRotation;

        openedRotation = closedRotation *
            Quaternion.Euler(0f, openAngle, 0f);
    }

    public string GetInteractionText()
    {
        if (isLocked && !HasRequiredKey())
            return "[E] 잠긴 문";

        if (isOpen)
            return "[E] 문 닫기";

        return "[E] 문 열기";
    }

    // 필요한 열쇠를 가지고 있는지 확인
    bool HasRequiredKey()
    {
        if (GameManager.Instance == null)
            return false;

        switch (requiredKey)
        {
            case RequiredKey.Room1:
                return GameManager.Instance.hasRoom1Key;

            case RequiredKey.Room2:
                return GameManager.Instance.hasRoom2Key;

            default:
                return false;
        }
    }

    // E키 상호작용
    public void Interact()
    {
        if (isMoving)
            return;

        // 잠긴 문 확인
        if (isLocked)
        {
            if (!HasRequiredKey())
            {
                // 잠긴 문 효과음 재생
                if (doorAudio != null &&
                    lockedDoorSound != null &&
                    !doorAudio.isPlaying)
                {
                    doorAudio.PlayOneShot(lockedDoorSound);
                }

                // 잠긴 문 안내 메시지
                if (MessageUIManager.Instance != null)
                {
                    MessageUIManager.Instance.ShowMessage(
                        "문이 잠겨 있습니다. 열쇠가 필요합니다."
                    );
                }

                return;
            }

            // 열쇠가 있으면 잠금 해제
            isLocked = false;
        }

        StartCoroutine(RotateDoor());
    }

    // 문 열기 및 닫기
    IEnumerator RotateDoor()
    {
        isMoving = true;

        // 기존 문 열기 및 닫기 효과음
        if (doorAudio != null)
        {
            doorAudio.Stop();
            doorAudio.Play();
        }

        Quaternion startRotation =
            doorObject.localRotation;

        Quaternion targetRotation =
            isOpen ? closedRotation : openedRotation;

        float elapsed = 0f;

        float duration =
            1f / Mathf.Max(openSpeed, 0.01f);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t =
                Mathf.Clamp01(elapsed / duration);

            t = t * t * (3f - 2f * t);

            doorObject.localRotation =
                Quaternion.Slerp(
                    startRotation,
                    targetRotation,
                    t
                );

            yield return null;
        }

        doorObject.localRotation = targetRotation;

        isOpen = !isOpen;
        isMoving = false;
    }
}