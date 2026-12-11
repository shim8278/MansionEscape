using UnityEngine;
using TMPro;
using System.Collections;

public class MessageUIManager : MonoBehaviour
{
    public static MessageUIManager Instance;

    public GameObject messagePanel;
    public TMP_Text messageText;
    public float displayTime = 3f;

    private Coroutine messageCoroutine;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        messageText.gameObject.SetActive(true);
        messagePanel.SetActive(false);
    }

    public void ShowMessage(string message)
    {
        if (messageCoroutine != null)
        {
            StopCoroutine(messageCoroutine);
        }

        messageCoroutine =
            StartCoroutine(DisplayMessage(message));
    }

    IEnumerator DisplayMessage(string message)
    {
        messageText.text = message;

        // 배경과 글자 표시
        messagePanel.SetActive(true);

        yield return new WaitForSeconds(displayTime);

        // 배경과 글자 숨기기
        messagePanel.SetActive(false);

        messageCoroutine = null;
    }
}