using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// FASE 1 - Arquivo 5: Menu Inicial (só na cena MainMenu).
/// JOGAR começa um jogo novo (apaga o save antigo).
/// CONTINUAR só fica ativo se houver save, e volta exatamente de onde parou.
/// Configurações: qualidade Baixo/Médio/Alto, sensibilidade, volume e apagar save.
/// Textos em pt-BR. Compatível com Unity 2022.3 LTS.
/// Depende só de SaveSystem.cs e de GameManager.cs (pelo flag ShouldLoadSave).
/// </summary>
public class MainMenuController : MonoBehaviour
{
    [Header("Cenas")]
    public string gameSceneName = "Game";

    [Header("Título assustador - Fase 4")]
    public Text titleText;
    public Text subtitleText;

    [Header("Botões principais")]
    public Button playButton;
    public Button continueButton;
    public Button settingsButton;
    public Button backButton;
    public Button deleteSaveButton;

    [Header("Painel de configurações")]
    public GameObject settingsPanel;
    public Button qualityLowButton;
    public Button qualityMediumButton;
    public Button qualityHighButton;
    public Slider sensitivitySlider;
    public Slider volumeSlider;
    public Text settingsInfoText;

    private readonly string[] qualityNames = { "Baixo", "Médio", "Alto" };
    private int selectedQuality = 1;
    private float selectedSensitivity = 1.0f;
    private float selectedVolume = 0.8f;

    private void Start()
    {
        // Fase 4: título KAUE bem assustador, vermelho sangue.
        // O piscar é do ScaryTitle, se ele estiver no mesmo Text.
        if (titleText != null)
        {
            titleText.text = "KAUE";
            titleText.color = new Color(0.8f, 0.05f, 0.05f);
        }
        if (subtitleText != null)
        {
            subtitleText.text = "A casa não te deixa sair...";
        }

        SaveData data = SaveSystem.Load();
        if (data != null)
        {
            selectedQuality = Mathf.Clamp(data.qualityLevel, 0, 2);
            selectedSensitivity = data.sensitivity;
            selectedVolume = data.volume;
        }

        if (continueButton != null)
        {
            continueButton.interactable = SaveSystem.HasSave();
        }
        if (settingsPanel != null) settingsPanel.SetActive(false);

        if (playButton != null) playButton.onClick.AddListener(OnPlayClicked);
        if (continueButton != null) continueButton.onClick.AddListener(OnContinueClicked);
        if (settingsButton != null) settingsButton.onClick.AddListener(OnSettingsClicked);
        if (backButton != null) backButton.onClick.AddListener(OnBackClicked);
        if (deleteSaveButton != null) deleteSaveButton.onClick.AddListener(OnDeleteSaveClicked);

        if (qualityLowButton != null) qualityLowButton.onClick.AddListener(() => SetQuality(0));
        if (qualityMediumButton != null) qualityMediumButton.onClick.AddListener(() => SetQuality(1));
        if (qualityHighButton != null) qualityHighButton.onClick.AddListener(() => SetQuality(2));

        if (sensitivitySlider != null)
        {
            sensitivitySlider.minValue = 0.2f;
            sensitivitySlider.maxValue = 3f;
            sensitivitySlider.value = selectedSensitivity;
            sensitivitySlider.onValueChanged.AddListener((v) => { selectedSensitivity = v; UpdateInfo(); });
        }
        if (volumeSlider != null)
        {
            volumeSlider.minValue = 0f;
            volumeSlider.maxValue = 1f;
            volumeSlider.value = selectedVolume;
            volumeSlider.onValueChanged.AddListener((v) => { selectedVolume = v; UpdateInfo(); });
        }

        ApplyQualityToPreview();
        UpdateInfo();
    }

    private void OnPlayClicked()
    {
        // Jogo novo: apaga o save antigo.
        SaveSystem.Delete();
        GameManager.ShouldLoadSave = false;
        SceneManager.LoadScene(gameSceneName);
    }

    private void OnContinueClicked()
    {
        if (!SaveSystem.HasSave()) return;
        GameManager.ShouldLoadSave = true;
        SceneManager.LoadScene(gameSceneName);
    }

    // Fase 4: atualiza o botão CONTINUAR. Ele só fica ativo se houver save.
    // Chame este método ao voltar para o menu, depois de um Game Over.
    public void RefreshContinueButton()
    {
        if (continueButton != null)
        {
            continueButton.interactable = SaveSystem.HasSave();
        }
        UpdateInfo();
    }

    private void OnEnable()
    {
        RefreshContinueButton();
    }

    private void OnSettingsClicked()
    {
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    private void OnBackClicked()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        // Salva as preferências de configuração, sem apagar o progresso.
        SaveData data = SaveSystem.Load() ?? new SaveData();
        // Se não havia save de jogo, não marca como save válido só por configurar.
        bool hadSave = data.hasSave;
        data.qualityLevel = selectedQuality;
        data.sensitivity = selectedSensitivity;
        data.volume = selectedVolume;
        if (hadSave)
        {
            SaveSystem.Save(data);
        }
        else
        {
            PlayerPrefs.SetInt("Quality", selectedQuality);
            PlayerPrefs.SetFloat("Sensitivity", selectedSensitivity);
            PlayerPrefs.SetFloat("Volume", selectedVolume);
            PlayerPrefs.Save();
        }
    }

    private void OnDeleteSaveClicked()
    {
        SaveSystem.Delete();
        if (continueButton != null) continueButton.interactable = false;
        UpdateInfo();
    }

    private void SetQuality(int level)
    {
        selectedQuality = Mathf.Clamp(level, 0, 2);
        ApplyQualityToPreview();
        UpdateInfo();
    }

    private void ApplyQualityToPreview()
    {
        QualitySettings.SetQualityLevel(selectedQuality + 1, true);
    }

    private void UpdateInfo()
    {
        if (settingsInfoText == null) return;
        string q = qualityNames[Mathf.Clamp(selectedQuality, 0, 2)];
        string saveText = SaveSystem.HasSave() ? "existe" : "não existe";
        SaveData data = SaveSystem.Load();
        if (data != null && data.hasSave && !string.IsNullOrEmpty(data.saveTime))
        {
            saveText = "existe (" + data.saveTime + ")";
        }
        settingsInfoText.text = "Qualidade: " + q
            + "\nSensibilidade: " + selectedSensitivity.ToString("F1")
            + "\nVolume: " + Mathf.RoundToInt(selectedVolume * 100f) + "%"
            + "\nSave: " + saveText;
    }
}
