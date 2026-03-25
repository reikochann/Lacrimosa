using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInput))]
public class PlayerController_InputSystem : MonoBehaviour
{
    public float moveSpeed = 4f;
    public float sprintSpeed = 7f;
    public float mouseSensitivity = 0.08f;
    public Transform cameraPivot;

    CharacterController cc;
    PlayerInput playerInput;
    PlayerStats stats;

    InputAction moveAction;
    InputAction lookAction;
    InputAction sprintAction;

    float yVelocity;
    float pitch;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        playerInput = GetComponent<PlayerInput>();
        stats = GetComponent<PlayerStats>();

        moveAction = playerInput.actions["Move"];
        lookAction = playerInput.actions["Look"];
        sprintAction = playerInput.actions["Sprint"];

        Cursor.lockState = CursorLockMode.Locked;

        if (cameraPivot == null && Camera.main != null)
            cameraPivot = Camera.main.transform;
    }

    void Update()
    {
        Vector2 moveInput = moveAction.ReadValue<Vector2>();
        Vector2 lookInput = lookAction.ReadValue<Vector2>();

        float yaw = lookInput.x * mouseSensitivity;
        float lookY = lookInput.y * mouseSensitivity;

        transform.Rotate(0, yaw, 0);
        pitch = Mathf.Clamp(pitch - lookY, -80f, 80f);

        if (cameraPivot != null)
            cameraPivot.localEulerAngles = new Vector3(pitch, 0, 0);

        bool wantsToSprint = sprintAction != null && sprintAction.IsPressed() && moveInput.y > 0.1f;
        bool canSprint = stats != null && stats.HasStamina();

        float currentSpeed = moveSpeed;

        if (wantsToSprint && canSprint)
        {
            currentSpeed = sprintSpeed;
            stats.DrainStamina(Time.deltaTime);
        }
        else
        {
            if (stats != null)
                stats.RecoverStamina(Time.deltaTime);
        }

        Vector3 move = (transform.right * moveInput.x + transform.forward * moveInput.y) * currentSpeed;

        if (cc.isGrounded)
            yVelocity = -1f;

        yVelocity += Physics.gravity.y * Time.deltaTime;

        cc.Move((move + Vector3.up * yVelocity) * Time.deltaTime);
    }
}
