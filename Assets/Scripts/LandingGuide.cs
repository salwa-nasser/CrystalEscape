using UnityEngine;

/// <summary>A small ring below an airborne player makes depth easier to judge in third person.</summary>
public sealed class LandingGuide : MonoBehaviour
{
    public PlayerController player;
    public GameObject ring;

    private void LateUpdate()
    {
        if (Time.timeScale <= 0f) return;
        Vector3 feet = player.transform.position;
        // Start inside the controller, ignoring pickup and portal triggers.
        if (!player.IsGrounded && Physics.Raycast(feet + Vector3.up * 0.15f, Vector3.down,
            out RaycastHit hit, 4f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) &&
            hit.normal.y > 0.75f && hit.distance > 0.28f)
        {
            transform.position = hit.point + Vector3.up * 0.07f;
            ring.SetActive(true);
        }
        else ring.SetActive(false);
    }
}
