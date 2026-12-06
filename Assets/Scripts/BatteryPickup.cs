using UnityEngine;

/// <summary>
/// FASE 1 - Arquivo 2 e 4: Pilha coletável da lanterna.
/// Agora usa o sistema de interação: o Kaue olha para a pilha,
/// o botão INTERAGIR aparece com "Pegar pilha", e só ao apertar
/// o botão (ou a tecla E no PC) a pilha é coletada.
/// Não coleta mais só de encostar.
/// Ao coletar: recarrega a lanterna e a pilha some da cena.
/// Compatível com Unity 2022.3 LTS. Depende só de IInteractable.cs
/// e de FlashlightController.cs (Arquivo 2).
/// </summary>
[RequireComponent(typeof(Collider))]
public class BatteryPickup : MonoBehaviour, IInteractable
{
    [Header("Pilha")]
    public string pickupId = "pilha_01";
    public float batteryAmount = 50f;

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
        get { return "Pegar pilha"; }
    }

    private Vector3 startPos;

    private void Awake()
    {
        // O Collider precisa existir para o Raycast da interação acertar.
        // Não precisa ser Trigger: o Kaue não atravessa a pilha, ele pega com o botão.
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
        IsCollected = true;

        FlashlightController flashlight = FindObjectOfType<FlashlightController>();
        if (flashlight != null)
        {
            flashlight.AddBattery(batteryAmount);
            // Se a lanterna estava apagada por falta de bateria, liga de novo.
            if (!flashlight.isOn && flashlight.Battery > 0f)
            {
                flashlight.SetOn(true);
            }
        }

        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(pickupSound, transform.position, pickupVolume);
        }

        // Salva automaticamente ao pegar uma pilha.
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AutoSave();
        }

        // Esconde a pilha. Não destrói, para o save (Arquivo 5) poder
        // saber depois que ela já foi coletada pelo pickupId.
        gameObject.SetActive(false);
    }

    // Usado pelo GameManager ao carregar um save: pilhas já coletadas somem.
    public void SetCollected(bool collected)
    {
        IsCollected = collected;
        if (collected)
        {
            gameObject.SetActive(false);
        }
    }
}
