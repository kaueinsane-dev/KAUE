using UnityEngine;

/// <summary>
/// FASE 1 - Arquivo 4: Detecta o objeto que o Kaue está olhando.
/// Coloque este script no Player (mesmo GameObject do PlayerController).
/// A cada frame, faz um Raycast do centro da câmera para frente.
/// Se acertar um objeto com IInteractable a menos de interactRange,
/// ele vira o CurrentInteractable e o botão INTERAGIR aparece.
/// PC: aperte E para interagir. Celular: aperte o botão INTERAGIR,
/// que chama TryInteract() (veja InteractButton.cs).
/// Compatível com Unity 2022.3 LTS. Não depende de nenhum outro script.
/// </summary>
public class InteractionController : MonoBehaviour
{
    [Header("Câmera")]
    public Transform cameraTransform;

    [Header("Alcance")]
    public float interactRange = 2.6f;
    public KeyCode interactKey = KeyCode.E;

    public IInteractable CurrentInteractable { get; private set; }

    public bool HasInteractable
    {
        get { return CurrentInteractable != null; }
    }

    public string CurrentPrompt
    {
        get { return CurrentInteractable != null ? CurrentInteractable.InteractionPrompt : null; }
    }

    private void Awake()
    {
        if (cameraTransform == null)
        {
            Camera cam = GetComponentInChildren<Camera>();
            if (cam != null)
            {
                cameraTransform = cam.transform;
            }
        }
    }

    private void Update()
    {
        DetectInteractable();

        // Tecla E no PC para testar. No celular, o botão INTERAGIR chama TryInteract().
        if (Input.GetKeyDown(interactKey))
        {
            TryInteract();
        }
    }

    private void DetectInteractable()
    {
        CurrentInteractable = null;
        if (cameraTransform == null) return;

        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactRange))
        {
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();
            if (interactable == null)
            {
                interactable = hit.collider.GetComponentInParent<IInteractable>();
            }
            CurrentInteractable = interactable;
        }
    }

    // Chamado pelo botão INTERAGIR da UI.
    public void TryInteract()
    {
        if (CurrentInteractable != null)
        {
            CurrentInteractable.Interact();
        }
    }
}
