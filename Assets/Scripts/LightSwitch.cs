using UnityEngine;

/// <summary>
/// FASE 1 - Arquivo 4: Interruptor de luz.
/// Exemplo de objeto interagível: "Acender luz" / "Apagar luz".
/// Como usar: crie um objeto pequeno na parede (ex.: um Cube),
/// adicione um Collider e este script. Arraste a luz do cômodo
/// para o campo targetLight. Arraste um som de clique, se tiver.
/// Compatível com Unity 2022.3 LTS. Não depende de nenhum outro script.
/// </summary>
public class LightSwitch : MonoBehaviour, IInteractable
{
    [Header("Luz que este interruptor controla")]
    public Light targetLight;

    [Header("Som de clique (opcional)")]
    public AudioClip clickSound;
    public float clickVolume = 0.8f;

    [Header("Estado inicial")]
    public bool isOn = false;

    private AudioSource audioSource;

    public string InteractionPrompt
    {
        get { return isOn ? "Apagar luz" : "Acender luz"; }
    }

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        audioSource.playOnAwake = false;

        if (targetLight != null)
        {
            targetLight.enabled = isOn;
        }
    }

    public void Interact()
    {
        isOn = !isOn;

        if (targetLight != null)
        {
            targetLight.enabled = isOn;
        }

        if (audioSource != null && clickSound != null)
        {
            audioSource.PlayOneShot(clickSound, clickVolume);
        }
    }
}
