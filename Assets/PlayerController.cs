using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public PlayerInput playerInput;
    public Health playerHealthComponent;

    private InputAction moveAction;
    private InputAction lookAction;
    private InputAction sprintAction;
    private InputAction jumpAction;

    private CharacterController controller;

    // Camera
    public Transform camTransform;
    private float pitch;
    private float yaw;
    public float bobAmplitude = 1f;
    public float bobSprintFrequency = 1f;
    public float bobWalkFrequency = 1f;
    public Vector3 defaultCamTransform;

    // Movement
    public float walkSpeed = 2.5f;
    public float sprintSpeed = 5f;
    public float targetMoveSpeed;
    public bool moving;
    public float airTime;

    public float currentPlayerWeight;
    public int maxPlayerWeight = 150;

    public float gravity = -9.81f;
    public float jumpForce = 5f;

    private float verticalVelocity;

    private bool sprinting;
    private bool grounded;

    // Mouse
    public float sensitivity = 0.15f;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        playerInput = GetComponent<PlayerInput>();

        moveAction = playerInput.actions.FindAction("Move");
        lookAction = playerInput.actions.FindAction("Look");
        sprintAction = playerInput.actions.FindAction("Sprint");
        jumpAction = playerInput.actions.FindAction("Jump");

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        defaultCamTransform = camTransform.localPosition;
        currentPlayerWeight = 0f;
        verticalVelocity = 0f;
    }

    void Update()
    {
        MovePlayer();
        HandleFallDamage();
    }

    void MovePlayer()
    {
        // Input
        Vector2 moveDirection = moveAction.ReadValue<Vector2>();
        Vector2 mouseDelta = lookAction.ReadValue<Vector2>();

        if (moveDirection.x > 0f || moveDirection.y > 0f)
        {
            moving = true;
        }
        else
        {
            moving = false;
        }

        sprinting = sprintAction.IsPressed();

        // Mouse look
        yaw += mouseDelta.x * sensitivity;
        pitch -= mouseDelta.y * sensitivity;
        pitch = Mathf.Clamp(pitch, -85f, 85f);

        camTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);

        // Ground check
        grounded = controller.isGrounded;

        if (grounded && verticalVelocity < 0f)
        {
            // Small downward force keeps player grounded
            verticalVelocity = -2f;
        }

        // Jump
        if (jumpAction.WasPressedThisFrame() && grounded)
        {
            verticalVelocity = jumpForce;
        }

        // Gravity
        verticalVelocity += gravity * Time.deltaTime;

        // Speed calculation
        if (sprinting)
        {
            if (currentPlayerWeight >= maxPlayerWeight)
            {
                targetMoveSpeed = sprintSpeed - 2.48f;
            }
            else
            {
                targetMoveSpeed =
                    sprintSpeed -
                    (currentPlayerWeight / 30f) * 0.5f;
            }
        }
        else
        {
            targetMoveSpeed =
                walkSpeed -
                (currentPlayerWeight / 110f);
        }
        Debug.Log(moving);

        // Horizontal movement
        Vector3 move =
            transform.right * moveDirection.x +
            transform.forward * moveDirection.y;

        // Combine horizontal + vertical movement
        Vector3 finalMovement =
            move * targetMoveSpeed +
            Vector3.up * verticalVelocity;

        controller.Move(finalMovement * Time.deltaTime);

        //Apply headbob

        if (moving)
        {
            Vector3 pos = defaultCamTransform;

            if (sprinting)
            {
                pos.y += Mathf.Sin(Time.time * bobSprintFrequency) * bobAmplitude;
            }
            else
            {
                pos.y += Mathf.Sin(Time.time * bobWalkFrequency) * bobAmplitude;
            }

            camTransform.localPosition = pos;
        }
        else
        {
            camTransform.localPosition = Vector3.Lerp(
                camTransform.localPosition,
                defaultCamTransform,
                8f * Time.deltaTime
            );
        }
    }

    void HandleFallDamage()
    {
        if (controller.isGrounded)
        {
            airTime = 0f;
        }
        else
        {
            airTime += Time.deltaTime;
        }

        if (airTime > 0)
        {

        }
    }
}