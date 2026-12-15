using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    Playing,
    Paused,
    Won
}

/// <summary>
/// Controls the overall game state (playing / paused / won), the cursor and scene changes.
/// Time.timeScale = 0 freezes everything (movement, animations) while paused or won.
/// </summary>
public class GameManager : MonoBehaviour
{
    public const string MainMenuScene = "MainMenu";
    public const string GameScene = "GameScene";

    [Range(0, Adventure.Final)] public int level;
    public static GameManager Instance { get; private set; }

    /// <summary>Sent whenever the state changes. The UI listens to this.</summary>
    public static event Action<GameState> StateChanged;

    public GameState State { get; private set; } = GameState.Playing;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        SetState(GameState.Playing);
    }

    private void SetState(GameState newState)
    {
        State = newState;
        bool isPlaying = newState == GameState.Playing;

        Time.timeScale = isPlaying ? 1f : 0f;
        // Hide and lock the mouse while playing so it can rotate the camera.
        Cursor.lockState = isPlaying ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !isPlaying;

        StateChanged?.Invoke(newState);
    }

    public void PauseGame()
    {
        if (State == GameState.Playing) SetState(GameState.Paused);
    }

    public void ResumeGame()
    {
        if (State == GameState.Paused) SetState(GameState.Playing);
    }

    public void WinGame()
    {
        if (State != GameState.Playing || CrystalManager.Instance == null || !CrystalManager.Instance.AllCollected) return;
        Adventure.Complete(level);
        SetState(GameState.Won);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(Adventure.Scenes[level]);
    }

    public void NextLevel()
    {
        if (State != GameState.Won || !Adventure.Unlocked(level + 1)) return;
        Time.timeScale = 1f;
        SceneManager.LoadScene(Adventure.Scenes[level + 1]);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(MainMenuScene);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        Time.timeScale = 1f; // never leave the game frozen when a scene is unloaded
    }
}
