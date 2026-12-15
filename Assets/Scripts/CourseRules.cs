using System;

/// <summary>Shared by the in-game hazards and the timing checks. All times are in game seconds.</summary>
public static class CourseRules
{
    public enum Heat { Cool, Warning, Burning }
    public const float WarningTime = 1.1f;
    public const float BurnTime = 1.8f;
    public static Heat Fire(float elapsed, float safe)
    {
        float t = elapsed % (safe + WarningTime + BurnTime);
        return t < safe ? Heat.Cool : t < safe + WarningTime ? Heat.Warning : Heat.Burning;
    }
    // Zero velocity at the ends leaves a boarding window at both docks.
    public static float Travel(float seconds, float period) =>
        0.5f - 0.5f * (float)Math.Cos(seconds * 2 * Math.PI / period);
}

[Serializable]
public class PatrolBrain
{
    public enum Mode { Patrol, Pursuit, Return }
    public float speed = 1, sprint = 2, detection = 3, duration = 1;
    public Mode State { get; private set; }
    public int Target { get; private set; } = 1;
    private float remaining;

    public void Tick(float dt, float distance, bool arrived, int count)
    {
        remaining -= dt;
        if (State == Mode.Pursuit)
        {
            if (remaining <= 0 || distance > detection * 1.8f)
                State = Mode.Return;
            return;
        }
        if (arrived)
        {
            Target = (Target + 1) % count;
            if (State == Mode.Return)
            {
                remaining = 1.6f;
                State = Mode.Patrol;
            }
        }
        if (State == Mode.Patrol && remaining <= 0 && distance < detection)
        {
            State = Mode.Pursuit;
            remaining = duration;
        }
    }
}
