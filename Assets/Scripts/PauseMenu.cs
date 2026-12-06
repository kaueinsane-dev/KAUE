using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// FASE 1 - Arquivo 5: Menu de pausa (só na cena Game).
/// O painel de pausa é controlado pelo GameManager.
/// Este script só liga os botões da UI ao GameManager.
/// Botão de pausa no celular: crie um Button na HUD e ligue o OnClick
/// dele no método OnPauseButtonClicked() deste script.
/// Botões do painel de pausa:
///   Continuar -> ResumeGame()
///   Salvar e sair -> SaveAndQuitToMenu() (salva e volta ao Menu Inicial)
/// ESC no PC também abre/fecha a pausa (GameManager).
/// Compatível com Unity 2022.3 LTS. Depende só de GameManager.cs.
/// </summary>
public class PauseMenu : MonoBehaviour
{
    [Header("Botões")]
    public Button pauseButton;
    public Button resumeButton;
    public Button saveAndQuitButton;

    private GameManager gameManager;

    private void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    private void Start()
    {
        if (pauseButton != null) pauseButton.onClick.AddListener(OnPauseButtonClicked);
        if (resumeButton != null) resumeButton.onClick.AddListener(OnResumeButtonClicked);
        if (saveAndQuitButton != null) saveAndQuitButton.onClick.AddListener(OnSaveAndQuitButtonClicked);
    }

    // Botão de pausa na HUD do celular.
    public void OnPauseButtonClicked()
    {
        if (gameManager != null)
        {
            gameManager.TogglePause();
        }
    }

    // Botão Continuar do painel de pausa.
    public void OnResumeButtonClicked()
    {
        if (gameManager != null)
        {
            gameManager.ResumeGame();
        }
    }

    // Botão Salvar e sair do painel de pausa.
    public void OnSaveAndQuitButtonClicked()
    {
        if (gameManager != null)
        {
            gameManager.SaveAndQuitToMenu();
        }
    }
}
