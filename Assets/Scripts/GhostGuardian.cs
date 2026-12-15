using UnityEngine;

/// <summary>Patrol points are in world space at deck height. The ghost never flies off its island.</summary>
public sealed class GhostGuardian : MonoBehaviour
{
    public PatrolBrain brain = new PatrolBrain();
    public Vector3[] route;
    public Vector2 minXZ, maxXZ;
    public PlayerController player;
    public Transform cloak;
    public Renderer[] fabric;
    public Material calm, alert, returning;
    public float prediction;
    private Vector3 previous;
    private float baseY;

    private void Start()
    {
        previous = player.transform.position;
        baseY = route[0].y;
    }

    private void LateUpdate()
    {
        if (Time.deltaTime <= 0) return;
        Vector3 position = transform.position;
        Vector3 feet = player.transform.position;
        Vector3 flat = new Vector3(feet.x, baseY, feet.z);
        float distance = Vector3.Distance(position, flat);
        var before = brain.State;
        bool arrived = Vector3.Distance(position, route[brain.Target]) < 0.04f;
        brain.Tick(Time.deltaTime, player.Protected ? float.MaxValue : distance, arrived, route.Length);
        bool hunting = brain.State == PatrolBrain.Mode.Pursuit;
        bool retreat = brain.State == PatrolBrain.Mode.Return;
        if (brain.State != before)
            foreach (var piece in fabric) piece.sharedMaterial = hunting ? alert : retreat ? returning : calm;

        Vector3 target = route[brain.Target];
        if (hunting)
        {
            Vector3 lead = Vector3.ClampMagnitude((feet - previous) / Time.deltaTime, player.moveSpeed);
            target.x = Mathf.Clamp(flat.x + lead.x * prediction, minXZ.x, maxXZ.x);
            target.z = Mathf.Clamp(flat.z + lead.z * prediction, minXZ.y, maxXZ.y);
        }
        previous = feet;
        float speed = hunting ? brain.sprint : brain.speed;
        transform.position = Vector3.MoveTowards(position, target, speed * Time.deltaTime);
        cloak.localPosition = Vector3.up * (1f + Mathf.Sin(Time.time * 3f) * 0.13f);
        Vector3 gaze = flat - position;
        if (gaze.sqrMagnitude > 0.001f)
            cloak.rotation = Quaternion.RotateTowards(cloak.rotation, Quaternion.LookRotation(gaze), 360 * Time.deltaTime);
        // Slightly forgiving contact volume. A returning guardian is harmless.
        if (!retreat && distance < 0.86f && feet.y < baseY + 1.45f && feet.y > baseY - 0.9f)
            player.Respawn("Caught by the guardian");
    }
}
