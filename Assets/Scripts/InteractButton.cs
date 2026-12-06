using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// FASE 1 - Arquivo 4: Botão INTERAGIR do celular.
/// Coloque este script no Canvas da HUD, com um Button chamado InteractButton.
/// O botão só aparece quando o Kaue está olhando para um objeto interagível,
/// e o texto dele mostra o que vai fazer: "Abrir porta", "Pegar pilha", etc.
/// No PC o botão fica escondido por padrão, use a tecla E.
/// Compatível com Unity 2022.3 LTS. Depende só de InteractionController.cs.
/// </summary>
public class InteractButton : MonoBehaviour
{
    [Header("Referências da UI")]
    public Button interactButton;
    public Text promptText;

    [Header("Sistema de interação")]
    public InteractionController interactionController;

    private void Awake()
    {
        if (interactionController == null)
        {
            interactionController = FindObjectOfType<InteractionController>();
        }

        if (interactButton != null)
        {
            interactButton.onClick.AddListener(OnInteractButtonClicked);
        }
    }

    private void Start()
    {
        // Começa escondido, até o Kaue olhar para alguma coisa.
        SetVisible(false);
    }

    private void Update()
    {
        if (interactionController == null || interactButton == null) return;

        // Correção da revisão da Fase 2: esconde o botão INTERAGIR enquanto
        // o Kaue está lendo um bilhete, para ele não ficar por cima do painel.
        if (NoteReaderUI.Instance != null && NoteReaderUI.Instance.IsReading)
        {
            SetVisible(false);
            return;
        }

        if (interactionController.HasInteractable)
        {
            SetVisible(true);
            if (promptText != null)
            {
                promptText.text = interactionController.CurrentPrompt;
            }
        }
        else
        {
            SetVisible(false);
        }
    }

    private void OnInteractButtonClicked()
    {
        if (interactionController != null)
        {
            interactionController.TryInteract();
        }
    }

    private void SetVisible(bool visible)
    {
        if (interactButton != null && interactButton.gameObject.activeSelf != visible)
        {
            interactButton.gameObject.SetActive(visible);
        }
    }
}
