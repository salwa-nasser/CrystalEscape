using UnityEngine;

/// <summary>
/// Third-person orbit camera that follows the player and is rotated with the mouse.
///
/// Graphics concepts shown here:
///  - View transformation: every frame we compute the camera's position and rotation.
///    Unity turns that into the View matrix (world space -> camera space).
///  - Projection: ConfigureProjection() sets a PERSPECTIVE projection with a field of view,
///    so far objects look smaller. Unity builds the Projection matrix from these values.
/// </summary>
[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    [Header("Target")]
    public Transform target;
    [Tooltip("Point the camera looks at, relative to the player's feet (about head height).")]
    public Vector3 pivotOffset = new Vector3(0f, 1.6f, 0f);

    [Header("Orbit")]
    public float distance = 6f;
    public float minDistance = 1.5f;
    public float mouseSensitivity = 3f;
    public float minPitch = -10f;
    public float maxPitch = 55f;
    public float startPitch = 20f;

    [Header("Wall collision")]
    public float collisionRadius = 0.3f;
    public float zoomOutSpeed = 6f;

    [Header("Projection")]
    public float fieldOfView = 60f;
    public float nearClip = 0.3f;
    public float farClip = 200f;

    private Camera cam;
    private float yaw;
    private float pitch;
    private float currentDistance;
    private readonly RaycastHit[] hitBuffer = new RaycastHit[16];

    private void Awake()
    {
        cam = GetComponent<Camera>();
        ConfigureProjection();
    }

    private void Start()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) target = player.transform;
        }
        if (target == null)
        {
            Debug.LogWarning("CameraController: no target assigned and no object tagged 'Player' found.");
            return;
        }

        ResetView();
    }

    public void ResetView()
    {
        yaw = target.eulerAngles.y;
        pitch = startPitch;
        currentDistance = distance;
    }

    /// <summary>Sets up the perspective projection of the camera.</summary>
    private void ConfigureProjection()
    {
        cam.orthographic = false;          // perspective, not orthographic
        cam.fieldOfView = fieldOfView;     // vertical field of view in degrees
        cam.nearClipPlane = nearClip;
        cam.farClipPlane = farClip;
    }

    // LateUpdate runs after the player has moved, so the camera never lags behind.
    private void LateUpdate()
    {
        if (target == null) return;

        // Mouse input rotates the camera (not while paused).
        if (Time.timeScale > 0f)
        {
            Vector2 look = GameInput.Look;
            yaw += look.x * mouseSensitivity;
            pitch -= look.y * mouseSensitivity;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch); // avoids unwanted angles
        }

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 pivot = target.position + pivotOffset;
        Vector3 directionToCamera = rotation * Vector3.back;

        // Pull the camera closer if a wall or obstacle is between it and the player.
        float wantedDistance = GetFreeDistance(pivot, directionToCamera);
        if (wantedDistance < currentDistance)
        {
            currentDistance = wantedDistance; // snap in so we never see through walls
        }
        else
        {
            currentDistance = Mathf.MoveTowards(currentDistance, wantedDistance, zoomOutSpeed * Time.deltaTime);
        }

        // VIEW TRANSFORM: place and rotate the camera.
        transform.position = pivot + directionToCamera * currentDistance;
        transform.rotation = rotation;
    }

    /// <summary>Returns how far the camera can be placed behind the player without hitting anything.</summary>
    private float GetFreeDistance(Vector3 pivot, Vector3 direction)
    {
        float freeDistance = distance;
        int hitCount = Physics.SphereCastNonAlloc(
            pivot, collisionRadius, direction, hitBuffer, distance,
            ~0, QueryTriggerInteraction.Ignore);

        for (int i = 0; i < hitCount; i++)
        {
            RaycastHit hit = hitBuffer[i];
            if (hit.distance <= 0f) continue;                       // started inside something
            if (hit.collider.transform.IsChildOf(target)) continue; // ignore the player itself
            freeDistance = Mathf.Min(freeDistance, hit.distance);
        }
        return Mathf.Max(minDistance, freeDistance);
    }
}
