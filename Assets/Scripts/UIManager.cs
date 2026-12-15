using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Updates the in-game UI: crystal counter, objective, portal status, notifications,
/// and shows/hides the pause panel and the winning screen.
/// All references are assigned by the scene builder (Crystal Escape menu in the Unity Editor).
/// </summary>
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("HUD texts")]
    public Text crystalCounterText;
    public Text objectiveText;
    public Transform player;
    public CrystalCollectible[] crystals;
    private CrystalCollectible missed;
    public Text portalStatusText;
    public Text notificationText;

    [Header("Panels")]
    public GameObject hudPanel;
    public GameObject pausePanel;
    public GameObject winPanel;

    [Header("Winning screen buttons")]
    public Button nextButton;
    public GameObject toast;
    public AudioSource audioFeedback;
    private AudioClip pickup, victory;
    public Button winRestartButton;
    public Button winMainMenuButton;

    private static readonly Color LockedColor = new Color(1f, 0.4f, 0.4f);
    private static readonly Color UnlockedColor = new Color(0.4f, 1f, 0.6f);

    private float notificationTimer;

    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        CrystalManager.CrystalCountChanged += UpdateCrystalCounter;
        CrystalManager.AllCrystalsCollected += OnAllCrystalsCollected;
        GameManager.StateChanged += OnStateChanged;
    }

    private void OnDisable()
    {
        CrystalManager.CrystalCountChanged -= UpdateCrystalCounter;
        CrystalManager.AllCrystalsCollected -= OnAllCrystalsCollected;
        GameManager.StateChanged -= OnStateChanged;
    }

    private void Start()
    {
        if (nextButton != null) Hook(nextButton, () => GameManager.Instance.NextLevel());
        pickup = Chime(0.44f, 659, 988);
        victory = Chime(1.7f, 523, 659, 784, 988, 1047);
        Hook(winRestartButton, () => { if (GameManager.Instance != null) GameManager.Instance.RestartGame(); });
        Hook(winMainMenuButton, () => { if (GameManager.Instance != null) GameManager.Instance.LoadMainMenu(); });

        UpdateCrystalCounter(0, 5);
        SetText(objectiveText, "Find all 5 crystals to unlock the portal.");
        SetPortalStatus(false);
        toast.SetActive(false);
        OnStateChanged(GameState.Playing);
    }

    private void Update()
    {
        // Tell players before they take a long one-way ride past a missed pickup.
        if (Time.timeScale > 0 && !CrystalManager.Instance.AllCollected)
        {
            CrystalCollectible behind = null;
            foreach (var gem in crystals)
                if (gem != null && gem.transform.position.z < player.position.z - 2.7f)
                {
                    behind = gem;
                    break;
                }
            if (!ReferenceEquals(missed, behind))
            {
                missed = behind;
                SetText(objectiveText, behind == null ? "Find all 5 crystals to unlock the portal." :
                    "You passed a crystal. Turn back to collect it.");
            }
        }
        // Unscaled time, so messages still disappear even while the game is paused.
        if (notificationTimer > 0f)
        {
            notificationTimer -= Time.unscaledDeltaTime;
            if (notificationTimer <= 0f) toast.SetActive(false);
        }
    }

    /// <summary>Shows a short message at the top of the screen.</summary>
    public void ShowNotification(string message, float seconds = 3f)
    {
        toast.SetActive(true);
        SetText(notificationText, message);
        notificationTimer = seconds;
    }

    private void UpdateCrystalCounter(int collected, int required)
    {
        if (collected > 0) audioFeedback.PlayOneShot(pickup);
        SetText(crystalCounterText, "Crystals Collected: " + collected + " / " + required);
    }

    private void OnAllCrystalsCollected()
    {
        SetPortalStatus(true);
        SetText(objectiveText, "Go to the glowing portal to escape!");
        ShowNotification("PORTAL UNLOCKED! Enter the portal to escape!", 5f);
    }

    private void SetPortalStatus(bool unlocked)
    {
        SetText(portalStatusText, unlocked ? "Portal: UNLOCKED" : "Portal: LOCKED");
        if (portalStatusText != null) portalStatusText.color = unlocked ? UnlockedColor : LockedColor;
    }

    private void OnStateChanged(GameState state)
    {
        if (hudPanel != null) hudPanel.SetActive(state == GameState.Playing);
        if (state == GameState.Won) audioFeedback.PlayOneShot(victory);
        if (pausePanel != null) pausePanel.SetActive(state == GameState.Paused);
        if (winPanel != null) winPanel.SetActive(state == GameState.Won);
    }

    // ---- small helpers that protect against missing references ----

    private static void SetText(Text textComponent, string value)
    {
        if (textComponent != null) textComponent.text = value;
    }

    private static void Hook(Button button, UnityAction action)
    {
        if (button != null) button.onClick.AddListener(action);
        else Debug.LogWarning("UIManager: a button reference is missing.");
    }

    private static AudioClip Chime(float seconds, params float[] notes)
    {
        const int rate = 22050;
        float[] samples = new float[(int)(rate * seconds)];
        for (int n = 0; n < notes.Length; n++)
        {
            int start = n * samples.Length / (notes.Length + 2);
            for (int i = start; i < samples.Length; i++)
            {
                float t = (i-start)/(float)rate;
                float env = Mathf.Min(Mathf.Min(1, t*120), (samples.Length-i)/500f) * Mathf.Exp(-8*t);
                samples[i] += 0.22f * env * Mathf.Sin(2*Mathf.PI*notes[n]*t);
            }
        }
        var clip = AudioClip.Create("Crystal chime", samples.Length, 1, rate, false);
        clip.SetData(samples,0);
        return clip;
    }

    private void OnDestroy()
    {
        Destroy(pickup);
        Destroy(victory);
        if (Instance == this) Instance = null;
    }
}
