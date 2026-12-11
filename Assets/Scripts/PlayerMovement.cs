using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float mouseSensitivity = 2f;
    public Transform playerCamera;

    [Header("Jump Settings")]
    public float jumpHeight = 0.8f;
    public float gravity = -19.62f;

    [Header("Crouch Settings")]
    public float crouchSpeed = 1.5f;
    public float crouchHeight = 1f;
    public float crouchCameraHeight = 0.8f;
    public float crouchSmoothSpeed = 8f;

    private CharacterController controller;
    private float cameraRotationX = 0f;

    private float standingHeight;
    private float standingCameraHeight;
    private bool isCrouching = false;

    private float verticalVelocity = 0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        standingHeight = controller.height;
        standingCameraHeight = playerCamera.localPosition.y;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleCrouch();
        MovePlayer();
        RotateCamera();
    }

    void HandleCrouch()
    {
        isCrouching = Input.GetKey(KeyCode.C);

        float targetHeight = isCrouching
            ? crouchHeight
            : standingHeight;

        float targetCameraHeight = isCrouching
            ? crouchCameraHeight
            : standingCameraHeight;

        float newHeight = Mathf.Lerp(
            controller.height,
            targetHeight,
            Time.deltaTime * crouchSmoothSpeed
        );

        controller.height = newHeight;

        controller.center = new Vector3(
            0f,
            newHeight / 2f,
            0f
        );

        Vector3 cameraPosition = playerCamera.localPosition;

        cameraPosition.y = Mathf.Lerp(
            cameraPosition.y,
            targetCameraHeight,
            Time.deltaTime * crouchSmoothSpeed
        );

        playerCamera.localPosition = cameraPosition;
    }

    void MovePlayer()
    {
        // WASD 이동
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 direction =
            transform.right * horizontal +
            transform.forward * vertical;

        direction = Vector3.ClampMagnitude(direction, 1f);

        float currentSpeed = isCrouching
            ? crouchSpeed
            : moveSpeed;

        // 바닥에 닿았을 때 중력 초기화
        if (controller.isGrounded &&
            verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        // 스페이스바 점프
        if (Input.GetKeyDown(KeyCode.Space) &&
            controller.isGrounded &&
            !isCrouching)
        {
            verticalVelocity = Mathf.Sqrt(
                jumpHeight * -2f * gravity
            );
        }

        // 중력 적용
        verticalVelocity += gravity * Time.deltaTime;

        // 이동과 점프 합치기
        Vector3 movement = direction * currentSpeed;
        movement.y = verticalVelocity;

        CollisionFlags flags = controller.Move(
            movement * Time.deltaTime
        );

        // 천장에 부딪히면 상승 중지
        if ((flags & CollisionFlags.Above) != 0 &&
            verticalVelocity > 0f)
        {
            verticalVelocity = 0f;
        }
    }

    void RotateCamera()
    {
        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        float mouseX =
            Input.GetAxis("Mouse X") * mouseSensitivity;

        float mouseY =
            Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.Rotate(Vector3.up * mouseX);

        cameraRotationX -= mouseY;

        cameraRotationX = Mathf.Clamp(
            cameraRotationX,
            -80f,
            80f
        );

        playerCamera.localRotation =
            Quaternion.Euler(cameraRotationX, 0f, 0f);
    }
}