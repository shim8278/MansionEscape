using UnityEngine;

public class PlayerFootstep : MonoBehaviour
{
    [Header("플레이어 연결")]
    public CharacterController controller;
    public PlayerMovement playerMovement;

    [Header("발자국 소리")]
    public AudioSource footstepAudio;

    [Header("발자국 설정")]
    public float minimumSpeed = 0.1f;
    public float volume = 0.45f;

    void Start()
    {
        if (controller == null)
            controller = GetComponent<CharacterController>();

        if (playerMovement == null)
            playerMovement = GetComponent<PlayerMovement>();

        if (footstepAudio == null)
            footstepAudio = GetComponent<AudioSource>();

        if (footstepAudio != null)
        {
            footstepAudio.loop = true;
            footstepAudio.playOnAwake = false;
            footstepAudio.volume = volume;
            footstepAudio.Stop();
        }
    }

    void Update()
    {
        if (controller == null || footstepAudio == null)
            return;

        // 실제 수평 이동 속도 확인
        Vector3 horizontalVelocity = controller.velocity;
        horizontalVelocity.y = 0f;

        bool isMoving =
            horizontalVelocity.magnitude > minimumSpeed;

        // 발자국 재생 조건
        bool canPlay =
            isMoving &&
            controller.isGrounded &&
            playerMovement != null &&
            playerMovement.enabled &&
            Time.timeScale > 0f;

        if (canPlay)
        {
            if (!footstepAudio.isPlaying)
            {
                footstepAudio.Play();
            }
        }
        else
        {
            if (footstepAudio.isPlaying)
            {
                footstepAudio.Stop();
            }
        }
    }

    void OnDisable()
    {
        if (footstepAudio != null)
        {
            footstepAudio.Stop();
        }
    }
}