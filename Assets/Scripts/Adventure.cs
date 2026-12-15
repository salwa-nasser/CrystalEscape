using UnityEngine;

/// <summary>Build order, labels and persistent progress share a single level index, starting at zero.</summary>
public static class Adventure
{
    public static readonly string[] Scenes = { GameManager.GameScene, "EnchantedForest", "AncientLavaTemple" };
    public static readonly string[] Names = { "Crystal Caverns", "Enchanted Forest", "Ancient Lava Temple" };
    public static readonly string[] Difficulty = { "EASY", "MEDIUM", "HARD" };
    public const int Final = 2;
    private const string SaveKey = "CrystalEscape.completed.v1";

    // A bit per portal, so replaying the first world never relocks the later worlds.
    public static bool Completed(int level) => (PlayerPrefs.GetInt(SaveKey, 0) & (1 << level)) != 0;
    public static bool Unlocked(int level) => level >= 0 && level <= Final && (level == 0 || Completed(level - 1));
    public static void Complete(int level)
    {
        if (!Unlocked(level)) return;
        PlayerPrefs.SetInt(SaveKey, PlayerPrefs.GetInt(SaveKey, 0) | (1 << level));
        PlayerPrefs.Save();
    }
}
