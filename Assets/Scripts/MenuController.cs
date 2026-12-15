using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Main menu: Start Game, How to Play, Exit Game.
/// </summary>
public class MenuController : MonoBehaviour
{
    public GameObject mainPanel;
    public GameObject howToPlayPanel;
    public GameObject selectionPanel;
    public Button selectButton, selectionBack;
    public Button[] levelButtons;
    public Text[] levelStatus;
    public Button startButton;
    public Button howToPlayButton;
    public Button exitButton;
    public Button backButton;

    private void Awake()
    {
        // Coming back from the game: make sure time runs and the mouse is visible.
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Start()
    {
        Hook(startButton, StartGame);
        Hook(selectButton, () => ShowSelection(true));
        Hook(selectionBack, () => ShowSelection(false));
        for (int i = 0; i < levelButtons.Length; i++)
        {
            int index = i;
            bool available = Adventure.Unlocked(i);
            levelButtons[i].interactable = available;
            levelStatus[i].text = Adventure.Completed(i) ? "COMPLETED   /   Replay" :
                available ? "UNLOCKED   /   Play" : "LOCKED   /   Finish level " + i;
            Hook(levelButtons[i], () => {
                if (Adventure.Unlocked(index)) SceneManager.LoadScene(Adventure.Scenes[index]);
            });
        }
        ShowSelection(false);
        Hook(howToPlayButton, () => ShowHowToPlay(true));
        Hook(backButton, () => ShowHowToPlay(false));
        Hook(exitButton, ExitGame);
        ShowHowToPlay(false);
    }

    private void ShowSelection(bool show)
    {
        mainPanel.SetActive(!show);
        selectionPanel.SetActive(show);
    }

    public void StartGame()
    {
        SceneManager.LoadScene(GameManager.GameScene);
    }

    public void ShowHowToPlay(bool show)
    {
        if (mainPanel != null) mainPanel.SetActive(!show);
        if (howToPlayPanel != null) howToPlayPanel.SetActive(show);
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Application.Quit does nothing in the editor
#else
        Application.Quit();
#endif
    }

    private static void Hook(Button button, UnityAction action)
    {
        if (button == null)
        {
            Debug.LogWarning("MenuController: a button reference is missing.");
            return;
        }
        button.onClick.AddListener(action);
    }
}
