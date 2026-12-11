using UnityEngine;

public class PhoneInteraction : MonoBehaviour
{
    public static PhoneInteraction Instance;

    [Header("전화벨 설정")]
    public AudioSource ringAudioSource;

    [Header("전화기 상태")]
    public bool isRinging = false;
    public string currentTime = "";

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (ringAudioSource != null)
        {
            ringAudioSource.Stop();
        }
    }

    // 전화벨 울리기
    public void StartRinging(string time)
    {
        currentTime = time;
        isRinging = true;

        if (ringAudioSource != null)
        {
            ringAudioSource.Stop();
            ringAudioSource.Play();
        }

        Debug.Log("전화벨 울림: " + currentTime);
    }

    // 전화벨 멈추기
    public void StopRinging()
    {
        isRinging = false;

        if (ringAudioSource != null)
        {
            ringAudioSource.Stop();
        }
    }

    // E키 안내 문구
    public string GetInteractionText()
    {
        if (isRinging)
        {
            return "[E] 전화 받기";
        }

        return "[E] 전화기 조사하기";
    }

    // 전화기 상호작용
    public void Interact()
    {
        if (isRinging)
        {
            if (PhoneUIManager.Instance == null)
                return;

            PhoneUIManager.Instance.OpenRecording(
                currentTime
            );

            if (PhoneUIManager.Instance.IsOpen)
            {
                StopRinging();

                Debug.Log(
                    "전화 녹음 확인: " + currentTime
                );
            }
        }
        else
        {
            if (MessageUIManager.Instance != null)
            {
                MessageUIManager.Instance.ShowMessage(
                    "아무런 소리도 들리지 않는다."
                );
            }
        }
    }
}