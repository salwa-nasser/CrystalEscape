using UnityEngine;

/// <summary>Wide checkpoints cover the whole landing and are only committed on solid ground.</summary>
public sealed class TrailMarker : MonoBehaviour
{
    public PlayerController player;
    public int number;
    public Vector2 size;
    public string hint;
    public Renderer[] beacons;
    public Material lit;
    private bool visited;

    private void Update()
    {
        if (visited || Time.timeScale == 0) return;
        Vector3 p = player.transform.position - transform.position;
        if (Mathf.Abs(p.z) > size.y * 0.5f || Mathf.Abs(p.x) > size.x * 0.5f ||
            Mathf.Abs(p.y) > 0.35f || !player.IsGrounded) return;
        visited = true;
        bool saved = number > 0 && player.SetCheckpoint(number, transform.position);
        if (saved) foreach (var beacon in beacons) beacon.sharedMaterial = lit;
        UIManager.Instance.ShowNotification((saved ? "Checkpoint   /   " : "") + hint, 4f);
    }
}
