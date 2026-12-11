using UnityEngine;

public class KeyItem : MonoBehaviour
{
    public enum KeyType
    {
        Room1,
        Room2
    }

    [Header("열쇠 설정")]
    public string keyName = "방1 열쇠";
    public KeyType keyType = KeyType.Room1;

    public string GetInteractionText()
    {
        return "[E] " + keyName + " 획득";
    }

    public void Interact()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager가 없습니다.");
            return;
        }

        switch (keyType)
        {
            case KeyType.Room1:
                GameManager.Instance.GetRoom1Key();
                break;

            case KeyType.Room2:
                GameManager.Instance.GetRoom2Key();
                break;
        }

        // 열쇠 획득 메시지 표시
        if (MessageUIManager.Instance != null)
        {
            MessageUIManager.Instance.ShowMessage(
                keyName + " 획득"
            );
        }

        Debug.Log(keyName + " 획득");

        gameObject.SetActive(false);
    }
}