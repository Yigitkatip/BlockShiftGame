using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;
using TMPro;

public class UIController : MonoBehaviour
{
    [Header("HUD (opsiyonel)")]
    public Text levelText;                 // UI Text kullanıyorsan
    public TextMeshProUGUI levelTextTMP;   // TMP kullanıyorsan
    public Button nextButton;              // HUD next (opsiyonel)
    public Button restartButton;           // HUD restart (opsiyonel)

    [Header("Win Panel")]
    public GameObject winPanel;
    public Button winNextButton;
    public Button winMainMenuButton;
    public GameObject dimOverlay;
    public Volume winBlurVolume;           // WinBlurVolume objesindeki Volume component
    public TextMeshProUGUI winTitleTMP;    // WinPanel içindeki başlık TMP (istersen boş bırak, otomatik bulur)

    private LevelLoader loader;
    private int maxLevel = 0;
    private int currentLevelShown = 1;

    private void Awake()
    {
        // Başlangıçta kapalı dursun
        if (winPanel != null) winPanel.SetActive(false);
        if (dimOverlay != null) dimOverlay.SetActive(false);
        if (winBlurVolume != null) winBlurVolume.weight = 0f;
    }

    public void BindLoader(LevelLoader levelLoader)
    {
        loader = levelLoader;

        // HUD butonları (opsiyonel)
        if (nextButton != null)
        {
            nextButton.onClick.RemoveAllListeners();
            nextButton.onClick.AddListener(() =>
            {
                if (loader != null) loader.NextLevel();
            });
        }

        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(() =>
            {
                if (loader != null) loader.ResetLevel();
            });
        }
    }

    public void SetMaxLevel(int max)
    {
        maxLevel = Mathf.Max(0, max);
        RefreshHudText();
    }

    public void SetLevel(int levelNumber1Based)
    {
        currentLevelShown = Mathf.Max(1, levelNumber1Based);
        RefreshHudText();
    }

    private void RefreshHudText()
    {
        string t = (maxLevel > 0) ? $"LEVEL {currentLevelShown}/{maxLevel}" : $"LEVEL {currentLevelShown}";

        if (levelText != null) levelText.text = t;
        if (levelTextTMP != null) levelTextTMP.text = t;
    }

    // ---------------- WIN PANEL ----------------

    public void HideWinUI()
    {
        if (winPanel != null) winPanel.SetActive(false);
        if (dimOverlay != null) dimOverlay.SetActive(false);
        if (winBlurVolume != null) winBlurVolume.weight = 0f;
    }

    // Normal level bitince
    public void ShowWin()
    {
        if (winPanel == null) return;

        winPanel.SetActive(true);
        if (dimOverlay != null) dimOverlay.SetActive(true);
        if (winBlurVolume != null) winBlurVolume.weight = 1f;

        var title = GetWinTitleTMP();
        if (title != null)
        {
            title.text = "LEVEL COMPLETED";
            title.alignment = TextAlignmentOptions.Center;
        }

        if (winNextButton != null)
            winNextButton.gameObject.SetActive(true);

        // Next Level
        if (winNextButton != null)
        {
            winNextButton.onClick.RemoveAllListeners();
            winNextButton.onClick.AddListener(() =>
            {
                HideWinUI();
                loader?.NextLevel();
            });
        }

        // Main Menu
        if (winMainMenuButton != null)
        {
            winMainMenuButton.onClick.RemoveAllListeners();
            winMainMenuButton.onClick.AddListener(() =>
            {
                loader?.GoToMainMenu();
            });
        }
    }

    // Son level bitince (Final ekran)
    public void ShowGameFinished()
    {
        if (winPanel == null) return;

        winPanel.SetActive(true);
        if (dimOverlay != null) dimOverlay.SetActive(true);
        if (winBlurVolume != null) winBlurVolume.weight = 1f;

        var title = GetWinTitleTMP();
        if (title != null)
        {
            title.text = "CONGRATULATIONS!\nYOU FINISHED THE GAME";
            title.alignment = TextAlignmentOptions.Center;
        }

        // Next butonunu tamamen gizle
        if (winNextButton != null)
            winNextButton.gameObject.SetActive(false);

        // Sadece Main Menu çalışsın
        if (winMainMenuButton != null)
        {
            winMainMenuButton.onClick.RemoveAllListeners();
            winMainMenuButton.onClick.AddListener(() =>
            {
                loader?.GoToMainMenu();
            });
        }
    }

    private TextMeshProUGUI GetWinTitleTMP()
    {
        if (winTitleTMP != null) return winTitleTMP;

        // Inspector'da boşsa WinPanel içinden bul
        if (winPanel != null)
            return winPanel.GetComponentInChildren<TextMeshProUGUI>(true);

        return null;
    }
}



