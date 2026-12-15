using UnityEngine;

/// <summary>
/// Third-person player movement (WASD / arrows + Space to jump).
/// Uses Unity's CharacterController, which handles collisions with walls,
/// obstacles and platforms for us.
///
/// Graphics concepts shown here:
///  - Translation: CharacterController.Move() moves the player every frame.
///  - Rotation:    the player turns smoothly to face the direction of movement.
///  - Scaling:     the body squashes/stretches slightly when jumping and landing.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float rotationSpeed = 720f;   // degrees per second
    public float jumpHeight = 1.8f;      // metres
    public float gravity = -20f;

    [Header("References")]
    [Tooltip("Camera used to decide which way is 'forward'. Found automatically if empty.")]
    public Transform cameraTransform;
    [Tooltip("Visual child object that bobs and squashes. Optional.")]
    public Transform bodyVisual;

    [Header("Safety")]
    [Tooltip("If the player ever falls below this height, they are put back at the start.")]
    public float fallRespawnHeight = -10f;

    private CharacterController controller;
    private float verticalVelocity;
    private Vector2 moveInput;
    private Vector3 spawnPosition;
    private Quaternion spawnRotation;
    private Vector3 bodyStartPosition;
    private Vector3 bodyStartScale = Vector3.one;
    private float walkTimer;
    private float grace, buffered, protectedUntil;
    private RidePlatform support;
    private int checkpoint;
    public bool IsGrounded => controller.isGrounded;
    public bool Protected => Time.time < protectedUntil;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        spawnPosition = transform.position;
        spawnRotation = transform.rotation;

        if (bodyVisual != null)
        {
            bodyStartPosition = bodyVisual.localPosition;
            bodyStartScale = bodyVisual.localScale;
        }
    }

    private void Start()
    {
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
        if (cameraTransform == null)
        {
            Debug.LogWarning("PlayerController: no camera found, movement will use world directions.");
        }
    }

    private void Update()
    {
        // Do nothing while the game is paused or finished (Time.timeScale = 0).
        if (Time.timeScale == 0f) return;

        HandleMovement();
        AnimateBody();
        RespawnIfFallen();
    }

    /// <summary>Reads input, applies gravity/jump and moves the player.</summary>
    private void HandleMovement()
    {
        moveInput = GameInput.Move;

        // "Forward" and "right" come from the camera, flattened onto the ground.
        Vector3 forward = Vector3.forward;
        Vector3 right = Vector3.right;
        if (cameraTransform != null)
        {
            forward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
            right = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;
        }
        Vector3 moveDirection = forward * moveInput.y + right * moveInput.x;

        // Gravity and jumping.
        float dt = Time.deltaTime;
        bool isGrounded = controller.isGrounded;
        if (isGrounded && verticalVelocity <= 0f) grace = 0.095f;
        else grace -= dt;
        buffered = GameInput.JumpPressed ? 0.13f : buffered - dt;
        if (isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f; // small push keeps the player stuck to the ground
        }
        if (grace > 0f && buffered > 0f)
        {
            grace = buffered = 0f;
            // v = sqrt(h * -2 * g) gives exactly the requested jump height.
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
        verticalVelocity += gravity * Time.deltaTime;

        // TRANSLATION: move the player.
        Vector3 velocity = moveDirection * moveSpeed + Vector3.up * verticalVelocity;
        // The last ground contact owns the ride. Do not parent or scale the player.
        Vector3 carry = support != null && isGrounded && support.Solid ? support.Delta : Vector3.zero;
        support = null;
        controller.Move(velocity * dt + carry);

        // ROTATION: turn smoothly toward the movement direction.
        if (moveDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    /// <summary>Simple movement animation: walking bob and jump squash/stretch.</summary>
    private void AnimateBody()
    {
        if (bodyVisual == null) return;

        bool isWalking = moveInput.sqrMagnitude > 0.01f && controller.isGrounded;
        walkTimer += Time.deltaTime * (isWalking ? 12f : 0f);
        float bob = isWalking ? Mathf.Abs(Mathf.Sin(walkTimer)) * 0.08f : 0f;

        bodyVisual.localPosition = Vector3.Lerp(
            bodyVisual.localPosition,
            bodyStartPosition + Vector3.up * bob,
            20f * Time.deltaTime);

        // SCALING: stretch tall while rising, squash while falling.
        float airVelocity = controller.isGrounded ? 0f : verticalVelocity;
        float stretch = 1f + Mathf.Clamp(airVelocity * 0.015f, -0.15f, 0.2f);
        float squash = 1f / Mathf.Sqrt(stretch);
        bodyVisual.localScale = new Vector3(
            bodyStartScale.x * squash, bodyStartScale.y * stretch, bodyStartScale.z * squash);
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.normal.y < 0.65f || verticalVelocity > 0f) return;
        support = hit.collider.GetComponent<RidePlatform>();
        if (support != null) support.StepOn();
    }

    public bool SetCheckpoint(int number, Vector3 feet)
    {
        if (number <= checkpoint || !IsGrounded) return false;
        checkpoint = number;
        spawnPosition = feet + Vector3.up * 0.08f;
        spawnRotation = Quaternion.identity;
        return true;
    }

    private void RespawnIfFallen()
    {
        if (transform.position.y < fallRespawnHeight) Respawn("Missed the landing");
    }

    public void Respawn(string reason)
    {
        if (Time.timeScale == 0f || (Protected && transform.position.y >= fallRespawnHeight)) return;
        protectedUntil = Time.time + 1.25f;
        support = null;
        grace = buffered = 0f;

        // The CharacterController must be switched off to teleport it.
        controller.enabled = false;
        transform.SetPositionAndRotation(spawnPosition, spawnRotation);
        controller.enabled = true;
        verticalVelocity = 0f;
        if (cameraTransform != null && cameraTransform.TryGetComponent(out CameraController view))
            view.ResetView();
        if (UIManager.Instance != null)
            UIManager.Instance.ShowNotification(reason + "   /   Crystals kept", 1.8f);
    }
}
