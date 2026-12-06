using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// FASE 2 - Arquivo 4 (CORRIGIDO na revisão da Fase 2): Tela de leitura do bilhete.
/// Quando o Kaue pega um bilhete, o texto aparece na tela para ler.
/// O jogo pausa enquanto ele lê. O botão Fechar (ou E no PC) fecha.
/// Coloque este script num GameObject vazio na cena Game, chamado NoteReader.
/// Arraste o painel de leitura para notePanel, com título e texto.
/// Correção: ao fechar pelo botão Fechar, o NoteInteractable que abriu
/// o bilhete é avisado (OnReaderClosed). Antes, o IsReading dele ficava
/// preso em true e o prompt ficava "Fechar bilhete" para sempre.
/// Compatível com Unity 2022.3 LTS.
/// Depende de PlayerController.cs e InteractionController.cs.
/// </summary>
public class NoteReaderUI : MonoBehaviour
{
    public static NoteReaderUI Instance { get; private set; }

    [Header("Painel de leitura (UI)")]
    public GameObject notePanel;
    public Text titleText;
    public Text bodyText;

    public bool IsReading { get; private set; }

    private PlayerController playerController;
    private InteractionController interactionController;
    private float previousTimeScale = 1f;
    private NoteInteractable currentSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (notePanel != null) notePanel.SetActive(false);
    }

    private void Update()
    {
        if (!IsReading) return;
        if (Input.GetKeyDown(KeyCode.E))
        {
            CloseNote();
        }
    }

    public void ShowNote(string title, string body)
    {
        ShowNote(title, body, null);
    }

    public void ShowNote(string title, string body, NoteInteractable source)
    {
        IsReading = true;
        currentSource = source;
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        playerController = FindObjectOfType<PlayerController>();
        interactionController = FindObjectOfType<InteractionController>();
        if (playerController != null) playerController.enabled = false;
        if (interactionController != null) interactionController.enabled = false;

        if (!Application.isMobilePlatform)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (titleText != null) titleText.text = title;
        if (bodyText != null) bodyText.text = body;
        if (notePanel != null) notePanel.SetActive(true);
    }

    // Ligue este método no botão Fechar do painel.
    public void CloseNote()
    {
        if (!IsReading) return;

        IsReading = false;
        Time.timeScale = previousTimeScale;

        if (playerController != null) playerController.enabled = true;
        if (interactionController != null) interactionController.enabled = true;

        if (!Application.isMobilePlatform)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (notePanel != null) notePanel.SetActive(false);

        if (currentSource != null)
        {
            NoteInteractable source = currentSource;
            currentSource = null;
            source.OnReaderClosed();
        }
    }
}
