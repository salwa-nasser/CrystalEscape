using UnityEngine;

/// <summary>
/// Reusable animation: spins, bobs up and down and pulses in size.
/// Used by the crystals, the decorations and the main-menu crystal.
///
/// Graphics concepts shown here (all three 3D transformations):
///  - Rotation:    transform.Rotate()
///  - Translation: changing localPosition (bobbing)
///  - Scaling:     changing localScale (pulsing)
/// </summary>
public class SimpleAnimation : MonoBehaviour
{
    [Header("Rotation (degrees per second around each axis)")]
    public Vector3 rotationSpeed = new Vector3(0f, 45f, 0f);

    [Header("Bobbing (up and down)")]
    public float bobHeight = 0f;
    public float bobSpeed = 2f;

    [Header("Pulsing (size change)")]
    [Range(0f, 0.5f)] public float pulseAmount = 0f;
    public float pulseSpeed = 3f;

    private Vector3 startLocalPosition;
    private Vector3 startLocalScale;
    private float timeOffset;

    private void Start()
    {
        startLocalPosition = transform.localPosition;
        startLocalScale = transform.localScale;
        timeOffset = Random.Range(0f, Mathf.PI * 2f); // so objects do not all move in sync
    }

    private void Update()
    {
        // ROTATION
        transform.Rotate(rotationSpeed * Time.deltaTime, Space.Self);

        // TRANSLATION
        float t = Time.time + timeOffset;
        transform.localPosition = startLocalPosition + Vector3.up * (Mathf.Sin(t * bobSpeed) * bobHeight);

        // SCALING
        float scaleFactor = 1f + Mathf.Sin(t * pulseSpeed) * pulseAmount;
        transform.localScale = startLocalScale * scaleFactor;
    }
}
