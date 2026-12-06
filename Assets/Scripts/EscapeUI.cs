using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// FASE 4 - Final: Tela de "Você Escapou".
/// Quando o Kaue abre a Porta do Sótão com a chave, aparece:
/// "Você escapou!" com o texto da fuga e uma contagem de 4 segundos.
/// Depois volta sozinho para o menu, e o save é apagado.
/// Coloque este script num GameObject vazio na cena Game, chamado EscapeUI.
/// Arraste o painel para escapePanel, com título, texto e contagem.
/// Ligue o botão Voltar ao Menu no método BackToMenuNow().
/// Compatível com Unity 2022.3 LTS.
/// Depende de StoryManager.cs.
/// </summary>
public class EscapeUI : MonoBehaviour
{
    public static EscapeUI Instance { get; private set; }

    [Header("Painel de fuga (UI)")]
    public GameObject escapePanel;
    public Text titleText;
    public Text bodyText;
    public Text countdownText;

    [Header("Tempo até voltar ao menu")]
    public float escapeDelay = 4f;

    public bool IsShowing { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (escapePanel != null) escapePanel.SetActive(false);
    }

    // Chamado pelo StoryManager quando o Kaue abre a Porta do Sótão.
    public void ShowEscape()
    {
        if (IsShowing) return;
        IsShowing = true;

        if (titleText != null) titleText.text = "Você escapou!";
        if (bodyText != null)
        {
            bodyText.text = "Você descobriu a verdade sobre a família, pegou a Chave do Sótão e fugiu da casa amaldiçoada antes que O Vigia te encontrasse.";
        }
        if (escapePanel != null) escapePanel.SetActive(true);

        StartCoroutine(EscapeRoutine());
    }

    private IEnumerator EscapeRoutine()
    {
        float timeLeft = escapeDelay;
        while (timeLeft > 0f)
        {
            if (countdownText != null)
            {
                countdownText.text = "Voltando ao menu em " + Mathf.CeilToInt(timeLeft) + "...";
            }
            yield return new WaitForSecondsRealtime(1f);
            timeLeft -= 1f;
        }

        BackToMenuNow();
    }

    // Ligue este método no botão Voltar ao Menu da tela de fuga.
    public void BackToMenuNow()
    {
        StopAllCoroutines();
        IsShowing = false;
        SaveSystem.Delete();
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
