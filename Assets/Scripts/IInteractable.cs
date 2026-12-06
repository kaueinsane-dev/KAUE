using UnityEngine;

/// <summary>
/// FASE 1 - Arquivo 4: Interface de interação.
/// Qualquer objeto que o Kaue pode usar implementa isto:
/// portas, pilhas, bilhetes, interruptores, e na Fase 2 chaves e documentos.
/// InteractionPrompt é o texto que aparece no botão INTERAGIR.
/// Interact() é o que acontece quando o Kaue aperta o botão.
/// Compatível com Unity 2022.3 LTS.
/// </summary>
public interface IInteractable
{
    string InteractionPrompt { get; }
    void Interact();
}
