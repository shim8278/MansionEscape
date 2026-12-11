using UnityEngine;
using System.Collections;

public class PaintingPuzzle : MonoBehaviour
{
    [Header("액자 회전 설정")]
    public Transform paintingObject;

    public Vector3 rotationAmount =
        new Vector3(0f, 0f, -45f);

    public float rotateDuration = 1.5f;

    [Header("액자 상태")]
    public bool isRotated = false;

    private bool isRotating = false;

    [Header("시간 단서")]
    public GameObject timeClue1045;

    void Start()
    {
        // 게임 시작 시 종이 숨기기
        if (timeClue1045 != null)
        {
            timeClue1045.SetActive(false);
        }
    }

    public string GetInteractionText()
    {
        if (PasswordUIManager.Instance != null &&
            PasswordUIManager.Instance.isSolved)
        {
            return "";
        }

        return "[E] 액자 조사하기";
    }

    public void Interact()
    {
        if (PasswordUIManager.Instance != null)
        {
            PasswordUIManager.Instance.OpenUI();
        }
    }

    public void RotatePainting()
    {
        if (isRotated || isRotating)
            return;

        if (paintingObject == null)
        {
            Debug.LogError("액자가 연결되지 않았습니다.");
            return;
        }

        StartCoroutine(RotateSequence());
    }

    IEnumerator RotateSequence()
    {
        isRotating = true;

        Quaternion startRotation =
            paintingObject.localRotation;

        Quaternion targetRotation =
            startRotation *
            Quaternion.Euler(rotationAmount);

        float elapsed = 0f;
        float duration = Mathf.Max(rotateDuration, 0.01f);

        // 액자 회전
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / duration
            );

            t = Mathf.SmoothStep(0f, 1f, t);

            paintingObject.localRotation =
                Quaternion.Slerp(
                    startRotation,
                    targetRotation,
                    t
                );

            yield return null;
        }

        paintingObject.localRotation = targetRotation;

        isRotated = true;
        isRotating = false;

        // 회전이 끝나면 종이 등장
        if (timeClue1045 != null)
        {
            timeClue1045.SetActive(true);
        }

        // 기존 잠금 해제 메시지가 끝날 때까지 대기
        float messageTime = MessageUIManager.Instance != null
            ? MessageUIManager.Instance.displayTime
            : 3f;

        float remainingTime = Mathf.Max(
            0f, messageTime - elapsed
        );

        yield return new WaitForSeconds(remainingTime);

        // 두 번째 안내 메시지
        if (MessageUIManager.Instance != null)
        {
            MessageUIManager.Instance.ShowMessage(
                "액자 뒤에서 무언가 떨어지는 소리가 난다."
            );
        }
    }
}