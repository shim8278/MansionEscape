using UnityEngine;

public class GramophoneInteraction : MonoBehaviour
{
    [Header("축음기 설정")]
    public AudioSource audioSource;
    public bool isPlaying = true;

    void Start()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (audioSource == null)
        {
            Debug.LogError("축음기 Audio Source가 연결되지 않았습니다.");
            return;
        }

        isPlaying = audioSource.isPlaying;
    }

    public string GetInteractionText()
    {
        if (isPlaying)
            return "[E] 축음기 끄기";

        return "[E] 축음기 켜기";
    }

    public void Interact()
    {
        if (audioSource == null)
            return;

        if (isPlaying)
        {
            audioSource.Pause();
            isPlaying = false;
        }
        else
        {
            audioSource.UnPause();

            if (!audioSource.isPlaying)
            {
                audioSource.Play();
            }

            isPlaying = true;
        }
    }
}