using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingsMenuController : MonoBehaviour
{
    [Header("设置页打开方式（二选一）")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private string settingsSceneName = "";

    [Header("可选：当前页面根节点（打开设置时隐藏）")]
    [SerializeField] private GameObject currentPageRoot;

    [Header("可选：设置入口按钮（不填则自动按名称查找）")]
    [SerializeField] private Button settingsEntryButton;
    [SerializeField] private string autoFindEntryObjectName = "Image1";
    [SerializeField] private bool toggleSettingsOnEntryButton = true;

    [Header("可选：难度按钮高亮")]
    [SerializeField] private Image normalButtonImage;
    [SerializeField] private Image advancedButtonImage;
    [SerializeField] private Image hardButtonImage;
    [SerializeField] private Color selectedColor = new Color(1f, 1f, 1f, 1f);
    [SerializeField] private Color unselectedColor = new Color(0.8f, 0.8f, 0.8f, 1f);

    [Header("可选：全局音效控制")]
    [SerializeField] private Slider sfxVolumeSlider;
    [SerializeField] private bool initSliderOnStart = true;

    private void Start()
    {
        SfxManager.EnsureInstance();
        BindSfxSlider();
        AutoBindSettingsEntryButton();

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }

        if (currentPageRoot != null)
        {
            currentPageRoot.SetActive(true);
        }

        RefreshDifficultyUI();
        RefreshSfxUI();
    }

    private void BindSfxSlider()
    {
        if (sfxVolumeSlider == null) return;
        sfxVolumeSlider.onValueChanged.RemoveListener(OnSfxVolumeChanged);
        sfxVolumeSlider.onValueChanged.AddListener(OnSfxVolumeChanged);
    }

    private void AutoBindSettingsEntryButton()
    {
        Button targetButton = settingsEntryButton;

        if (targetButton == null && !string.IsNullOrWhiteSpace(autoFindEntryObjectName))
        {
            GameObject entryObject = GameObject.Find(autoFindEntryObjectName);
            if (entryObject != null)
            {
                targetButton = entryObject.GetComponent<Button>();
            }
        }

        if (targetButton == null)
        {
            Debug.LogWarning("SettingsMenuController: 未找到可用的设置按钮，请在 Inspector 绑定 settingsEntryButton。");
            return;
        }

        targetButton.onClick.RemoveListener(OnSettingsButtonClicked);
        targetButton.onClick.AddListener(OnSettingsButtonClicked);
    }

    public void OnSettingsButtonClicked()
    {
        if (settingsPanel != null)
        {
            if (toggleSettingsOnEntryButton && settingsPanel.activeSelf)
            {
                OnCloseSettingsClicked();
                return;
            }

            bool panelIsChildOfRoot = currentPageRoot != null
                && settingsPanel.transform.IsChildOf(currentPageRoot.transform);

            if (currentPageRoot != null && !panelIsChildOfRoot)
            {
                currentPageRoot.SetActive(false);
            }

            settingsPanel.SetActive(true);
            RefreshDifficultyUI();
            return;
        }

        if (!string.IsNullOrWhiteSpace(settingsSceneName))
        {
            SceneManager.LoadScene(settingsSceneName);
            return;
        }

        Debug.LogWarning("SettingsMenuController: 未配置 settingsPanel 或 settingsSceneName。");
    }

    public void OnCloseSettingsClicked()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }

        if (currentPageRoot != null)
        {
            currentPageRoot.SetActive(true);
        }
    }

    public void OnSelectNormalDifficulty()
    {
        ApplyDifficulty(GameDifficulty.Normal);
    }

    public void OnSelectAdvancedDifficulty()
    {
        ApplyDifficulty(GameDifficulty.Advanced);
    }

    public void OnSelectHardDifficulty()
    {
        ApplyDifficulty(GameDifficulty.Hard);
    }

    private void ApplyDifficulty(GameDifficulty difficulty)
    {
        DifficultyConfig.SetDifficulty(difficulty);
        RefreshDifficultyUI();
    }

    private void RefreshDifficultyUI()
    {
        GameDifficulty current = DifficultyConfig.GetDifficulty();
        SetButtonState(normalButtonImage, current == GameDifficulty.Normal);
        SetButtonState(advancedButtonImage, current == GameDifficulty.Advanced);
        SetButtonState(hardButtonImage, current == GameDifficulty.Hard);
    }

    private void RefreshSfxUI()
    {
        if (sfxVolumeSlider == null || !initSliderOnStart) return;

        SfxManager sfx = SfxManager.EnsureInstance();
        sfxVolumeSlider.SetValueWithoutNotify(sfx.IsMuted ? 0f : sfx.MasterVolume);
    }

    public void OnSfxVolumeChanged(float volume)
    {
        SfxManager sfx = SfxManager.EnsureInstance();
        sfx.SetMasterVolume(volume);
        sfx.SetMuted(volume <= 0f);
    }

    public void ToggleAllSfx()
    {
        SfxManager sfx = SfxManager.EnsureInstance();
        sfx.ToggleMute();
        RefreshSfxUI();
    }

    public void SetAllSfxMute(bool muted)
    {
        SfxManager sfx = SfxManager.EnsureInstance();
        sfx.SetMuted(muted);
        RefreshSfxUI();
    }

    private void SetButtonState(Image image, bool selected)
    {
        if (image == null) return;
        image.color = selected ? selectedColor : unselectedColor;
    }
}
