using UnityEngine;

/// <summary>Horizontal ferry or reusable collapsing tile. Move before CharacterController.Move.</summary>
[DefaultExecutionOrder(-100)]
public sealed class RidePlatform : MonoBehaviour
{
    public Vector3 travel;
    public float period = 6f;
    public float collapseAfter;
    public Renderer deck;
    public Transform trim;
    public Material warning;
    public Vector3 Delta { get; private set; }
    public bool Solid => surface.enabled;
    private Vector3 dock;
    private Collider surface;
    private Material original;
    private float age, stepped = -1;

    private void Awake()
    {
        dock = transform.position;
        surface = GetComponent<Collider>();
        original = deck.sharedMaterial;
    }

    public void StepOn()
    {
        if (collapseAfter <= 0 || stepped >= 0) return;
        stepped = age;
        deck.sharedMaterial = warning;
    }

    private void Update()
    {
        if (Time.deltaTime <= 0) return;
        age += Time.deltaTime;
        if (collapseAfter <= 0)
        {
            Vector3 next = dock + travel * CourseRules.Travel(age, period);
            Delta = next - transform.position;
            transform.position = next;
            Physics.SyncTransforms();
            return;
        }
        if (stepped < 0) return;
        float t = age - stepped;
        if (t < collapseAfter)
        {
            trim.localPosition = Vector3.right * (0.055f * Mathf.Sin(t * 43));
        }
        else if (t < collapseAfter + 2.4f)
        {
            surface.enabled = false;
            transform.position = dock + Vector3.down * Mathf.Min(12f, 10 * (t - collapseAfter));
            if (t > collapseAfter + 0.4f)
            {
                deck.enabled = false;
                trim.gameObject.SetActive(false);
            }
        }
        else
        {
            transform.position = dock;
            trim.localPosition = Vector3.zero;
            trim.gameObject.SetActive(true);
            deck.sharedMaterial = original;
            surface.enabled = deck.enabled = true;
            stepped = -1;
        }
    }
}
