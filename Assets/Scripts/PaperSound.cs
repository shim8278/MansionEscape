using UnityEngine;

public class PaperSound : MonoBehaviour
{
    [Header("종이 효과음")]
    public AudioSource paperAudio;

    void OnEnable()
    {
        if (paperAudio == null)
        {
            paperAudio = GetComponent<AudioSource>();
        }

        if (paperAudio != null)
        {
            paperAudio.time = 0.2f;
            paperAudio.Play();
        }
    }

    void OnDisable()
    {
        if (paperAudio != null)
        {
            paperAudio.Stop();
        }
    }
}