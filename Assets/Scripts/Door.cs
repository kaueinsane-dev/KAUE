using UnityEngine;

/// <summary>
/// FASE 1 e FASE 2 - Arquivo 1 da Fase 2: Porta da casa abandonada.
/// Fase 1: abre e fecha ao interagir, sem chave.
/// Fase 2: porta trancada só abre se o Kaue estiver com a chave certa.
///   isLocked = true, requiredKeyId = "chave_porao",
///   requiredKeyName = "Chave do Porão".
/// Sem a chave, ao tentar abrir mostra "Preciso da Chave do Porão".
/// Com a chave, destranca, abre e salva automaticamente.
/// O sistema de interação (InteractionController) detecta a porta
/// quando o Kaue olha para ela e chama Interact().
/// PC: aperte E. Celular: aperte o botão INTERAGIR.
/// Compatível com Unity 2022.3 LTS. Depende só de IInteractable.cs.
/// </summary>
public class Door : MonoBehaviour, IInteractable
{
    [Header("Dobradiça")]
    public Transform pivot;

    [Header("Identificação para o save")]
    public string doorId = "";

    [Header("Tranca - Fase 2")]
    public bool isLocked = false;
    public string requiredKeyId = "";
    public string requiredKeyName = "";

    [Header("Sons e susto - Fase 2, Arquivo 3")]
    public AudioClip creakSound;
    public bool isWrongDoor = false;

    [Header("Abertura")]
    public float openAngle = 90f;
    public float openSpeed = 4f;
    public float interactDistance = 2.6f;

    public bool IsOpen { get; private set; }
    public bool IsLocked { get { return isLocked; } }

    // ID usado no save. Se estiver vazio no Inspector, usa o nome do objeto.
    public string DoorId
    {
        get { return string.IsNullOrEmpty(doorId) ? gameObject.name : doorId; }
    }

    private Transform playerTransform;

    public string InteractionPrompt
    {
        get
        {
            if (isLocked)
            {
                if (HasRequiredKey())
                {
                    return "Destrancar com " + requiredKeyName;
                }
                return "Trancada - Preciso da " + requiredKeyName;
            }
            return IsOpen ? "Fechar porta" : "Abrir porta";
        }
    }

    private void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    private void Update()
    {
        // Gira o painel na dobradiça até o ângulo alvo.
        if (pivot != null)
        {
            float targetY = IsOpen ? openAngle : 0f;
            Quaternion target = Quaternion.Euler(0f, targetY, 0f);
            pivot.localRotation = Quaternion.Slerp(pivot.localRotation, target, Time.deltaTime * openSpeed);
        }
    }

    // Chamado pelo InteractionController quando o Kaue interage.
    public void Interact()
    {
        if (isLocked)
        {
            if (HasRequiredKey())
            {
                isLocked = false;
                ToggleDoor();
                if (MessageDisplay.Instance != null)
                {
                    MessageDisplay.Instance.ShowMessage("Destrancou com " + requiredKeyName);
                }
            }
            else
            {
                if (MessageDisplay.Instance != null)
                {
                    MessageDisplay.Instance.ShowMessage("Preciso da " + requiredKeyName);
                }
            }
            return;
        }

        ToggleDoor();
    }

    private bool HasRequiredKey()
    {
        if (string.IsNullOrEmpty(requiredKeyId)) return true;
        KeyInventory inventory = KeyInventory.Instance;
        if (inventory == null)
        {
            inventory = FindObjectOfType<KeyInventory>();
        }
        if (inventory == null) return false;
        return inventory.HasKey(requiredKeyId);
    }

    // Ligue este método no botão INTERAGIR da UI, se quiser chamar direto.
    public void ToggleDoor()
    {
        bool wasOpen = IsOpen;
        IsOpen = !IsOpen;

        // Som de porta rangendo, com volume normal de celular.
        if (creakSound != null)
        {
            AudioSource.PlayClipAtPoint(creakSound, transform.position, 0.8f);
        }

        // Susto quando abrir a porta errada (só ao abrir, não ao fechar).
        if (!wasOpen && IsOpen && isWrongDoor)
        {
            if (ScareManager.Instance != null)
            {
                ScareManager.Instance.TriggerWrongDoorScare();
            }
        }

        // Fase 2, Arquivo 4: se for a Porta do Sótão, é o final do jogo.
        if (!wasOpen && IsOpen && StoryManager.Instance != null)
        {
            StoryManager.Instance.OnDoorOpened(DoorId);
        }

        // Salva automaticamente ao abrir/fechar uma porta.
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AutoSave();
        }
    }

    public void OpenDoor()
    {
        IsOpen = true;
    }

    public void CloseDoor()
    {
        IsOpen = false;
    }

    // Usado pelo GameManager ao carregar um save.
    // Se instant for true, a porta já nasce aberta, sem animação.
    public void SetOpen(bool open, bool instant)
    {
        IsOpen = open;
        if (instant && pivot != null)
        {
            pivot.localRotation = Quaternion.Euler(0f, open ? openAngle : 0f, 0f);
        }
    }

    public void SetOpen(bool open)
    {
        SetOpen(open, false);
    }

    // Usado pelo GameManager ao carregar um save: portas destrancadas continuam destrancadas.
    public void SetLocked(bool locked)
    {
        isLocked = locked;
    }

    // Para outros sistemas saberem se esta é a porta mais próxima.
    public bool IsPlayerNear()
    {
        if (playerTransform == null) return false;
        return Vector3.Distance(playerTransform.position, transform.position) <= interactDistance;
    }
}
