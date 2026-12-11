using UnityEngine;

public class ExitTrigger : MonoBehaviour
{
    [Header("현관문 연결")]
    public ExitDoorInteraction exitDoor;

    private bool hasTriggered = false;

    void OnTriggerEnter(Collider other)
    {
        TryStartEnding(other);
    }

    void OnTriggerStay(Collider other)
    {
        TryStartEnding(other);
    }

    void TryStartEnding(Collider other)
    {
        if (hasTriggered)
            return;

        // 플레이어인지 확인
        if (other.GetComponentInParent<PlayerMovement>() == null)
            return;

        // 비밀번호를 맞혔는지 확인
        if (ExitPasswordUIManager.Instance == null ||
            !ExitPasswordUIManager.Instance.isSolved)
            return;

        // 현관문이 열렸는지 확인
        if (exitDoor == null || !exitDoor.isOpen)
            return;

        if (EndingManager.Instance == null)
            return;

        hasTriggered = true;

        EndingManager.Instance.StartEnding();
    }
}