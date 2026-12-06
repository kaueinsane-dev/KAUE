using UnityEngine;

/// <summary>
/// FASE 2 - Arquivo 1: Chave no chão para pegar.
/// O Kaue olha para a chave, o botão INTERAGIR aparece com
/// "Pegar Chave do Porão", e ao apertar o botão (ou a tecla E no PC)
/// a chave vai para o inventário e some do chão.
/// Chaves da Fase 2:
///   chave_porao .... "Chave do Porão"
///   chave_sotao .... "Chave do Sótão"
///   chave_banheiro . "Chave do Banheiro"
/// Compatível com Unity 2022.3 LTS.
/// Depende de IInteractable.cs, KeyInventory.cs e MessageDisplay.cs.
/// </summary>
[RequireComponent(typeof(Collider))]
public class KeyPickup : MonoBehaviour, IInteractable
{
    [Header("Chave")]
    public string keyId = "chave_porao";
    public string keyDisplayName = "Chave do Porão";

    [Header("Som ao coletar (opcional)")]
    public AudioClip pickupSound;
    public float pickupVolume = 0.8f;

    [Header("Animação")]
    public bool rotate = true;
    public float rotateSpeed = 40f;
    public bool bob = true;
    public float bobHeight = 0.05f;
    public float bobSpeed = 2f;

    public bool IsCollected { get; private set; }

    public string InteractionPrompt
    {
        get { return "Pegar " + keyDisplayName; }
    }

    private Vector3 startPos;

    private void Awake()
    {
        startPos = transform.position;
    }

    private void Update()
    {
        if (IsCollected) return;

        if (rotate)
        {
            transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f);
        }

        if (bob)
        {
            Vector3 pos = startPos;
            pos.y = startPos.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
            transform.position = pos;
        }
    }

    // Chamado pelo InteractionController quando o Kaue interage.
    public void Interact()
    {
        Collect();
    }

    public void Collect()
    {
        if (IsCollected) return;

        KeyInventory inventory = KeyInventory.Instance;
        if (inventory == null)
        {
            inventory = FindObjectOfType<KeyInventory>();
        }
        if (inventory != null && inventory.HasKey(keyId))
        {
            return;
        }

        IsCollected = true;

        if (inventory != null)
        {
            inventory.AddKey(keyId, keyDisplayName);
        }

        if (MessageDisplay.Instance != null)
        {
            MessageDisplay.Instance.ShowMessage("Pegou a " + keyDisplayName);
        }

        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(pickupSound, transform.position, pickupVolume);
        }

        // Fase 2, Arquivo 4: avisa a história, para o objetivo mudar.
        // Se for a Chave do Sótão, o objetivo vira "Abra a Porta do Sótão".
        if (StoryManager.Instance != null)
        {
            StoryManager.Instance.OnKeyCollected(keyId);
        }

        // Salva automaticamente ao pegar uma chave.
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AutoSave();
        }

        // Esconde a chave. Não destrói, para o save poder saber
        // depois que ela já foi coletada pelo keyId.
        gameObject.SetActive(false);
    }

    // Usado pelo GameManager ao carregar um save: chaves já coletadas somem.
    public void SetCollected(bool collected)
    {
        IsCollected = collected;
        if (collected)
        {
            gameObject.SetActive(false);
        }
    }
}
