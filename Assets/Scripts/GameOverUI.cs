using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// FASE 4 - Final: Tela de Game Over.
/// Quando a criatura pega o Kaue, depois do jumpscare aparece esta tela:
/// "GAME OVER - A sombra te pegou".
/// Botões:
///   Tentar de Novo ... volta para o último save, na mesma cena.
///   Voltar ao Menu ... volta para o menu, sem apagar o save,
///   para o botão CONTINUAR funcionar depois.
/// Coloque este script num GameObject vazio na cena Game, chamado GameOverUI.
/// Arraste o painel para gameOverPanel, com título, texto e os dois botões.
/// Ligue o botão Tentar de Novo no método Retry() e o botão Menu no GoToMenu().
/// Compatível com Unity 2022.3 LTS.
/// Depende de GameManager.cs e JumpscareUI.cs.
/// </summary>
public class GameOverUI : MonoBehaviour
{
    public static GameOverUI Instance { get; private set; }

    [Header("Painel de Game Over (UI)")]
    public GameObject gameOverPanel;
    public Text titleText;
    public Text bodyText;

    public bool IsShowing { get; private set; }

    private Action retryAction;
    private PlayerController playerController;
    private InteractionController interactionController;
    private float previousTimeScale = 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    // Chamado pelo JumpscareUI depois do jumpscare.
    // retryAction é o que volta para o último save (GameManager.LoadGame).
    public void ShowGameOver(Action onRetry)
    {
        if (IsShowing) return;
        IsShowing = true;
        retryAction = onRetry;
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

        if (titleText != null) titleText.text = "GAME OVER";
        if (bodyText != null) bodyText.text = "A sombra te pegou.";
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    // Ligue este método no botão Tentar de Novo.
    public void Retry()
    {
        if (!IsShowing) return;
        IsShowing = false;
        Time.timeScale = previousTimeScale;

        if (playerController != null) playerController.enabled = true;
        if (interactionController != null) interactionController.enabled = true;

        if (!Application.isMobilePlatform)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        if (retryAction != null)
        {
            Action action = retryAction;
            retryAction = null;
            action.Invoke();
        }
        else if (GameManager.Instance != null)
        {
            GameManager.Instance.LoadGame();
        }
    }

    // Ligue este método no botão Voltar ao Menu.
    // Não apaga o save, para o CONTINUAR funcionar no menu.
    public void GoToMenu()
    {
        IsShowing = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
