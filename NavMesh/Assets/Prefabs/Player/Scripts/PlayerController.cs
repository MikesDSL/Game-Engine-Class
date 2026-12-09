
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private float moveSpeed = 10.0f;
    [SerializeField]
    private float turnSpeed = 10.0f;
    [SerializeField]
    private float jumpSpeed = 10.0f;
    [SerializeField]
    private CapsuleCollider visibilityTarget = null;

    [SerializeField]
    private GroundCheck groundCheck = null;
    [SerializeField]
    private Animator animator = null;

    [SerializeField]
    private Camera camera = null;

    private Rigidbody rigidBody = null;
    private PlayerInput playerInput = null;
    private InputAction moveInput = null;
    private InputAction jumpInput = null;
    private InputAction crouchInput = null;

    private Vector3 checkpointPosition = Vector3.zero;

    private Vector3 moveVelocity = Vector3.zero;

    private float stunDuration = 0.0f;
    private bool isFalling = false;
    private bool isJumping = false;
    private bool isCrouching = false;

    void Awake()
    {
        rigidBody = GetComponent<Rigidbody>();
        playerInput = new PlayerInput();
        moveInput = playerInput.Player.Move;
        jumpInput = playerInput.Player.Jump;
        jumpInput.performed += OnJump;
        crouchInput = playerInput.Player.Crouch;
        crouchInput.performed += CrouchToggle;

        checkpointPosition = transform.position;

        Cursor.lockState = CursorLockMode.Locked;
    }

    private void OnEnable()
    {
        moveInput.Enable();
        jumpInput.Enable();
        crouchInput.Enable();
        jumpInput.performed += OnJump;
        crouchInput.performed += CrouchToggle;
        Cursor.lockState = CursorLockMode.Locked;
    }
    private void OnDisable()
    {
        moveInput.Disable();
        jumpInput.Disable();
        crouchInput.Disable();
        jumpInput.performed -= OnJump;
        crouchInput.performed -= CrouchToggle;
        Cursor.lockState = CursorLockMode.None;
    }

    void Update()
    {
        if (stunDuration > 0.0f)
        {
            stunDuration -= Time.deltaTime;
            return;
        }
        Vector2 move = moveInput.ReadValue<Vector2>();

        if (isCrouching)
        {
            move = Vector2.zero;
        }

        Vector3 fwd = camera.transform.forward;
        Vector3 right = camera.transform.right;
        fwd.y = 0.0f;
        right.y = 0.0f;
        moveVelocity = ((fwd * move.y) + (right * move.x)) * moveSpeed;

        if (moveVelocity.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(moveVelocity),
                Time.deltaTime * turnSpeed);
        }
        moveVelocity.y = rigidBody.linearVelocity.y;

        if (groundCheck.IsGrounded && rigidBody.linearVelocity.y <= 0.6)
        {
            isFalling = false;
            isJumping = false;
        }
        else if (!groundCheck.IsGrounded && rigidBody.linearVelocity.y < -0.1)
        {
            isFalling = true;
            isJumping = false;
        }
        animator.SetFloat("Speed", move.magnitude);
        animator.SetBool("IsJumping", isJumping);
        animator.SetBool("IsFalling", isFalling);
        animator.SetBool("IsCrouching", isCrouching);
    }

    private void FixedUpdate()
    {
        if (stunDuration <= 0.0f)
            rigidBody.linearVelocity = moveVelocity;
    }
    void CrouchToggle(InputAction.CallbackContext context)
    {
        isCrouching = !isCrouching;
        animator.SetBool("IsCrouching", isCrouching);
        visibilityTarget.enabled = !isCrouching;
    }
    void OnJump(InputAction.CallbackContext context)
    {
        if (isCrouching)
        {
            return;
        }
        if (!groundCheck.IsGrounded)
        {
            if (!groundCheck.CanCoyote())
            {
                return;
            }
        }
        if (rigidBody.linearVelocity.y <= 3.5f)
        {
            rigidBody.linearVelocity += new Vector3(0.0f, jumpSpeed, 0.0f);
            isJumping = true;
            isFalling = false;
        }
    }
    public void RespawnPlayer(bool bypass)
    {
        if (!isCrouching || isCrouching && bypass)
            transform.position = checkpointPosition;
    }
    public void SetCheckpoint(Vector3 pos)
    {
        checkpointPosition = pos;
    }
    public void StunPlayer(float duration)
    {
        stunDuration = duration;
    }
}