using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// ESC toggles pause. Connects the Resume / Restart / Main Menu buttons of the pause panel.
/// </summary>
public class PauseMenu : MonoBehaviour
{
    public Button resumeButton;
    public Button restartButton;
    public Button mainMenuButton;

    private void Start()
    {
        Hook(resumeButton, () => GameManager.Instance.ResumeGame());
        Hook(restartButton, () => GameManager.Instance.RestartGame());
        Hook(mainMenuButton, () => GameManager.Instance.LoadMainMenu());
    }

    private void Update()
    {
        if (GameManager.Instance == null || !GameInput.PausePressed) return;

        if (GameManager.Instance.State == GameState.Playing) GameManager.Instance.PauseGame();
        else if (GameManager.Instance.State == GameState.Paused) GameManager.Instance.ResumeGame();
    }

    private static void Hook(Button button, UnityAction action)
    {
        if (button == null)
        {
            Debug.LogWarning("PauseMenu: a button reference is missing.");
            return;
        }
        button.onClick.AddListener(action);
    }
}
