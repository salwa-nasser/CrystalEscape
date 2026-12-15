using UnityEngine;

/// <summary>
/// One collectible crystal. The spinning/bobbing/pulsing animation comes from the
/// SimpleAnimation component on the same object.
/// The crystal has a trigger collider: when the player touches it, it is collected once and removed.
/// </summary>
[RequireComponent(typeof(SimpleAnimation))]
[RequireComponent(typeof(Collider))]
public class CrystalCollectible : MonoBehaviour
{
    // Makes sure a crystal can never be counted twice.
    private bool isCollected;

    private void Reset()
    {
        // Crystals must be triggers so the player walks "into" them instead of bumping.
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isCollected) return;
        if (other.GetComponentInParent<PlayerController>() == null) return; // only the player collects

        isCollected = true;

        if (CrystalManager.Instance != null)
        {
            CrystalManager.Instance.CollectCrystal();
        }
        else
        {
            Debug.LogWarning("CrystalCollectible: no CrystalManager in the scene.");
        }

        Destroy(gameObject); // remove the crystal from the scene
    }
}
