using System;
using UnityEngine;

/// <summary>
/// Keeps count of the collected crystals and tells other scripts when the count changes.
/// The UI and the portal listen to the events below, so they update automatically.
/// </summary>
public class CrystalManager : MonoBehaviour
{
    public static CrystalManager Instance { get; private set; }

    /// <summary>Sent after every collection: (collected, required).</summary>
    public static event Action<int, int> CrystalCountChanged;

    /// <summary>Sent once, when the last crystal is collected.</summary>
    public static event Action AllCrystalsCollected;

    [SerializeField] private int requiredCrystals = 5;

    public int CollectedCount { get; private set; }
    public int RequiredCrystals => requiredCrystals;
    public bool AllCollected => CollectedCount >= requiredCrystals;

    private void Awake()
    {
        Instance = this;
        CollectedCount = 0;
    }

    private void Start()
    {
        // Safety check for whoever builds the level.
#if UNITY_6000_0_OR_NEWER
        int placed = FindObjectsByType<CrystalCollectible>(FindObjectsSortMode.None).Length;
#else
        int placed = FindObjectsOfType<CrystalCollectible>().Length;
#endif
        if (placed != requiredCrystals)
        {
            Debug.LogWarning("CrystalManager: expected " + requiredCrystals +
                             " crystals in the scene but found " + placed + ".");
        }
    }

    /// <summary>Called by a crystal when the player collects it.</summary>
    public void CollectCrystal()
    {
        if (AllCollected) return;

        CollectedCount++;
        CrystalCountChanged?.Invoke(CollectedCount, requiredCrystals);

        if (AllCollected)
        {
            AllCrystalsCollected?.Invoke();
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
