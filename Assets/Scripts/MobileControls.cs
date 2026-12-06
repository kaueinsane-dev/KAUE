using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// FASE 3 - Celular: Controles de toque para Android.
/// Coloque este script num GameObject vazio na cena Game, chamado MobileControls.
/// Arraste os botões da HUD para os campos. Se deixar vazio, o script
/// procura os botões pelo nome, na ordem: BotaoCorrer, BotaoLanterna,
/// BotaoAgachar, BotaoPausar, BotaoInteragir, Joystick.
/// 
/// Botões:
///   CORRER ..... segurar para correr. Botão grande, fácil de apertar.
///   LANTERNA ... tocar para ligar/desligar.
///   AGACHAR .... tocar para agachar/levantar.
///   PAUSAR ..... tocar para pausar (ESC no PC).
///   INTERAGIR .. aparece só quando olha para algo (InteractButton).
///   Joystick ... canto inferior esquerdo, para andar.
///   Olhar ...... arrastar na metade direita da tela, sem tocar em botão.
/// 
/// Em runtime, o script liga tela cheia, impede o celular de apagar
/// a tela e trava o jogo em 60 FPS.
/// Compatível com Unity 2022.3 LTS.
/// Depende de PlayerController.cs, FlashlightController.cs, HoldButton.cs.
/// </summary>
public class MobileControls : MonoBehaviour
{
    public static MobileControls Instance { get; private set; }

    [Header("Joystick")]
    public MobileJoystick joystick;

    [Header("Botões (UI)")]
    public Button runButton;
    public Button flashlightButton;
    public Button crouchButton;
    public Button pauseButton;
    public InteractButton interactButton;

    [Header("Sistemas")]
    public PlayerController player;
    public FlashlightController flashlight;
    public PauseMenu pauseMenu;

    [Header("Botão CORRER - fácil de apertar")]
    public float runButtonPressedScale = 1.15f;

    private HoldButton runHoldButton;
    private Vector3 runButtonBaseScale = Vector3.one;
    private Text flashlightButtonText;
    private Text crouchButtonText;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Tela cheia, sem apagar a tela e com 60 FPS.
        Screen.fullScreen = true;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        Application.targetFrameRate = 60;
    }

    private void Start()
    {
        if (player == null) player = FindObjectOfType<PlayerController>();
        if (flashlight == null) flashlight = FindObjectOfType<FlashlightController>();
        if (pauseMenu == null) pauseMenu = FindObjectOfType<PauseMenu>();
        if (joystick == null) joystick = FindObjectOfType<MobileJoystick>();
        if (interactButton == null) interactButton = FindObjectOfType<InteractButton>();

        if (runButton == null) runButton = FindButtonByName("BotaoCorrer");
        if (flashlightButton == null) flashlightButton = FindButtonByName("BotaoLanterna");
        if (crouchButton == null) crouchButton = FindButtonByName("BotaoAgachar");
        if (pauseButton == null) pauseButton = FindButtonByName("BotaoPausar");

        // CORRER: segurar para correr. Usa HoldButton, não OnClick,
        // para correr só enquanto o dedo está apertado.
        if (runButton != null)
        {
            runButtonBaseScale = runButton.transform.localScale;
            runHoldButton = runButton.GetComponent<HoldButton>();
            if (runHoldButton == null)
            {
                runHoldButton = runButton.gameObject.AddComponent<HoldButton>();
            }
            runHoldButton.onDown.AddListener(OnRunDown);
            runHoldButton.onUp.AddListener(OnRunUp);
        }

        if (flashlightButton != null)
        {
            flashlightButton.onClick.AddListener(OnFlashlightClicked);
            flashlightButtonText = flashlightButton.GetComponentInChildren<Text>();
        }

        if (crouchButton != null)
        {
            crouchButton.onClick.AddListener(OnCrouchClicked);
            crouchButtonText = crouchButton.GetComponentInChildren<Text>();
        }

        if (pauseButton != null)
        {
            pauseButton.onClick.AddListener(OnPauseClicked);
        }

        UpdateButtonLabels();
    }

    private void Update()
    {
        // Atualiza o texto dos botões se a lanterna ou o agachar mudar por outro caminho.
        UpdateButtonLabels();
    }

    private Button FindButtonByName(string buttonName)
    {
        GameObject go = GameObject.Find(buttonName);
        if (go == null) return null;
        return go.GetComponent<Button>();
    }

    // Ligado no HoldButton do botão CORRER.
    public void OnRunDown()
    {
        if (player != null) player.SetRunHeld(true);
        if (runButton != null)
        {
            runButton.transform.localScale = runButtonBaseScale * runButtonPressedScale;
        }
    }

    public void OnRunUp()
    {
        if (player != null) player.SetRunHeld(false);
        if (runButton != null)
        {
            runButton.transform.localScale = runButtonBaseScale;
        }
    }

    // Ligado no botão LANTERNA.
    public void OnFlashlightClicked()
    {
        if (flashlight != null) flashlight.ToggleFlashlight();
        UpdateButtonLabels();
    }

    // Ligado no botão AGACHAR.
    public void OnCrouchClicked()
    {
        if (player != null) player.ToggleCrouch();
        UpdateButtonLabels();
    }

    // Ligado no botão PAUSAR.
    public void OnPauseClicked()
    {
        if (pauseMenu != null)
        {
            pauseMenu.OnPauseButtonClicked();
        }
        else if (GameManager.Instance != null)
        {
            GameManager.Instance.TogglePause();
        }
    }

    private void UpdateButtonLabels()
    {
        if (flashlightButtonText != null && flashlight != null)
        {
            flashlightButtonText.text = flashlight.IsOn ? "LANTERNA\nON" : "LANTERNA\nOFF";
        }
        if (crouchButtonText != null && player != null)
        {
            crouchButtonText.text = player.IsCrouching ? "LEVANTAR" : "AGACHAR";
        }
    }
}
