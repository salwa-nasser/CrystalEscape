using UnityEngine;

/// <summary>
/// The exit portal. It is LOCKED (red, slow) until all crystals are collected,
/// then UNLOCKED (green/cyan, fast and glowing). Entering the unlocked portal wins the game.
///
/// Animation: the ring spins (rotation), the disc and light pulse (scaling / brightness).
/// </summary>
public class PortalController : MonoBehaviour
{
    [Header("Parts (assigned by the scene builder)")]
    public Renderer portalSurface;   // the glowing disc
    public Transform ringRoot;       // parent of the spinning ring blocks
    public Light portalLight;

    [Header("Look")]
    public Color lockedColor = new Color(1f, 0.15f, 0.15f);
    public Color unlockedColor = new Color(0.2f, 1f, 0.7f);
    public float glowStrength = 2.5f;
    public float lockedSpinSpeed = 30f;
    public float unlockedSpinSpeed = 150f;

    public bool IsUnlocked { get; private set; }

    private Material glowMaterial;
    private Vector3 surfaceStartScale;
    private float lightStartIntensity;

    private void Awake()
    {
        if (portalSurface == null || ringRoot == null)
        {
            Debug.LogWarning("PortalController: portalSurface or ringRoot is missing.");
            return;
        }

        // One private copy of the material, shared by the disc and the ring,
        // so changing the colour never edits the material asset itself.
        glowMaterial = new Material(portalSurface.sharedMaterial);
        portalSurface.sharedMaterial = glowMaterial;
        foreach (Renderer ringPart in ringRoot.GetComponentsInChildren<Renderer>())
        {
            ringPart.sharedMaterial = glowMaterial;
        }

        surfaceStartScale = portalSurface.transform.localScale;
        if (portalLight != null) lightStartIntensity = portalLight.intensity;

        ApplyColor(lockedColor);
    }

    private void OnEnable()
    {
        CrystalManager.AllCrystalsCollected += Unlock;
    }

    private void OnDestroy()
    {
        if (glowMaterial != null) Destroy(glowMaterial);
    }

    private void OnDisable()
    {
        CrystalManager.AllCrystalsCollected -= Unlock;
    }

    private void Update()
    {
        if (ringRoot == null || portalSurface == null) return;

        // ROTATION: spin the ring around its own Z axis (the axis pointing out of the portal).
        float spinSpeed = IsUnlocked ? unlockedSpinSpeed : lockedSpinSpeed;
        ringRoot.Rotate(0f, 0f, spinSpeed * Time.deltaTime, Space.Self);

        // SCALING + light pulse.
        float pulse = Mathf.Sin(Time.time * (IsUnlocked ? 4f : 1.5f));
        float scaleAmount = IsUnlocked ? 0.06f : 0.02f;
        portalSurface.transform.localScale = surfaceStartScale * (1f + pulse * scaleAmount);

        if (portalLight != null)
        {
            portalLight.intensity = lightStartIntensity * (1f + 0.25f * pulse);
        }
    }

    /// <summary>Called automatically when the last crystal is collected.</summary>
    public void Unlock()
    {
        if (IsUnlocked) return;
        IsUnlocked = true;
        ApplyColor(unlockedColor); // appearance change tells the player the portal is open
    }

    private void ApplyColor(Color color)
    {
        if (glowMaterial != null)
        {
            glowMaterial.color = color;
            glowMaterial.EnableKeyword("_EMISSION");
            if (glowMaterial.HasProperty("_EmissionColor"))
            {
                glowMaterial.SetColor("_EmissionColor", color * glowStrength);
            }
        }
        if (portalLight != null) portalLight.color = color;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (IsUnlocked) return;
        if (other.GetComponentInParent<PlayerController>() == null) return;

        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowNotification("The portal is locked! Collect all 5 crystals first.", 3f);
        }
    }

    // OnTriggerStay also catches the case where the player is already standing in the portal
    // at the moment it unlocks.
    private void OnTriggerStay(Collider other)
    {
        if (!IsUnlocked) return;
        if (other.GetComponentInParent<PlayerController>() == null) return;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.WinGame();
        }
    }
}
