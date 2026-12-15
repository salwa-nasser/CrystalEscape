using UnityEngine;

/// <summary>A full-width vent or a low sweeping ember. Graphics and contact use the same clock.</summary>
public sealed class TempleTrap : MonoBehaviour
{
    public PlayerController player;
    public float width, safeSeconds, period, offset;
    public Renderer grate;
    public Material cool, warn, hot;
    public Transform effect;
    private float age;
    private CourseRules.Heat last = CourseRules.Heat.Cool;

    private void LateUpdate()
    {
        if (Time.deltaTime <= 0) return;
        age += Time.deltaTime;
        Vector3 p = player.transform.position - transform.position;
        if (period > 0)
        {
            float x = (CourseRules.Travel(age + offset, period) - 0.5f) * width;
            effect.localPosition = new Vector3(x, 0.73f, 0);
            effect.Rotate(0, 100 * Time.deltaTime, 0);
            if ((p.x-x)*(p.x-x) + p.z*p.z < 1.05f && p.y < 1.34f && p.y > -1)
                player.Respawn("Hit by an ember");
            return;
        }
        var state = CourseRules.Fire(age + offset, safeSeconds);
        if (state != last)
        {
            grate.sharedMaterial = state == CourseRules.Heat.Cool ? cool :
                state == CourseRules.Heat.Warning ? warn : hot;
            last = state;
        }
        bool burning = state == CourseRules.Heat.Burning;
        effect.gameObject.SetActive(state != CourseRules.Heat.Cool);
        effect.localScale = new Vector3(1, (burning ? 1f : 0.09f) * (1f + 0.09f * Mathf.Sin(age * 21)), 1);
        if (burning && Mathf.Abs(p.x) < width / 2 + 0.32f && Mathf.Abs(p.z) < 1.12f && p.y > -1 && p.y < 3)
            player.Respawn("Caught in the flames");
    }
}
