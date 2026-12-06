using UnityEngine;

/// <summary>
/// FASE 2 - Arquivo 3: Passos do Kaue.
/// Coloque este script no Player, junto com o PlayerController.
/// Toca um passo a cada passo, mais rápido quando está correndo.
/// Arraste 2 ou 3 sons de passo diferentes para footstepSounds.
/// Sem som, funciona sem erro, só em silêncio.
/// Compatível com Unity 2022.3 LTS. Depende só de PlayerController.cs.
/// </summary>
public class PlayerFootsteps : MonoBehaviour
{
    [Header("Sons de passo")]
    public AudioClip[] footstepSounds;

    [Header("Volume e ritmo")]
    public float volume = 0.6f;
    public float walkInterval = 0.5f;
    public float runInterval = 0.35f;

    private PlayerController player;
    private AudioSource audioSource;
    private float stepTimer = 0f;

    private void Awake()
    {
        player = GetComponent<PlayerController>();
        if (player == null)
        {
            player = FindObjectOfType<PlayerController>();
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        audioSource.playOnAwake = false;
    }

    private void Update()
    {
        if (player == null || footstepSounds == null || footstepSounds.Length == 0) return;
        if (GameManager.Instance != null && GameManager.Instance.IsPaused) return;

        if (!player.IsMoving)
        {
            stepTimer = 0.1f;
            return;
        }

        stepTimer -= Time.deltaTime;
        if (stepTimer <= 0f)
        {
            stepTimer = player.IsRunning ? runInterval : walkInterval;
            AudioClip clip = footstepSounds[Random.Range(0, footstepSounds.Length)];
            if (clip != null && audioSource != null)
            {
                audioSource.PlayOneShot(clip, volume);
            }
        }
    }
}
