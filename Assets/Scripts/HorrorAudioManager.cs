using UnityEngine;

/// <summary>
/// FASE 2 - Arquivo 3: Gerenciador de áudio de terror.
/// Música de fundo tensa e baixa, que aumenta quando a criatura aparece.
/// Coloque este script num GameObject vazio na cena Game, chamado AudioManager.
/// Arraste uma música tensa em loop para backgroundMusic e, se tiver,
/// um som de coração/batimento para tensionSound.
/// Sem música, funciona sem erro, só em silêncio.
/// Volume normal no celular: a música fica em 0.25 no calmo e sobe para
/// 0.6 quando a criatura aparece. O volume geral é o do AudioListener,
/// controlado nas Configurações (GameManager).
/// Compatível com Unity 2022.3 LTS. Não depende de nenhum outro script.
/// </summary>
public class HorrorAudioManager : MonoBehaviour
{
    public static HorrorAudioManager Instance { get; private set; }

    [Header("Música de fundo - tensa, em loop")]
    public AudioClip backgroundMusic;
    public AudioClip tensionSound;

    [Header("Volume")]
    public float calmMusicVolume = 0.25f;
    public float tenseMusicVolume = 0.6f;
    public float tensionVolume = 0.5f;
    public float tensionChangeSpeed = 1f;

    // 0 = calmo, 1 = criatura por perto.
    public float Tension { get; private set; }

    private float targetTension = 0f;
    private AudioSource musicSource;
    private AudioSource tensionSource;
    private AudioSource sfxSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.volume = calmMusicVolume;
        musicSource.clip = backgroundMusic;

        tensionSource = gameObject.AddComponent<AudioSource>();
        tensionSource.loop = true;
        tensionSource.playOnAwake = false;
        tensionSource.volume = 0f;
        tensionSource.clip = tensionSound;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.loop = false;
        sfxSource.playOnAwake = false;
    }

    private void Start()
    {
        if (musicSource != null && backgroundMusic != null && !musicSource.isPlaying)
        {
            musicSource.Play();
        }
        if (tensionSource != null && tensionSound != null && !tensionSource.isPlaying)
        {
            tensionSource.Play();
        }
    }

    private void Update()
    {
        Tension = Mathf.MoveTowards(Tension, targetTension, tensionChangeSpeed * Time.deltaTime);

        if (musicSource != null && backgroundMusic != null)
        {
            musicSource.volume = Mathf.Lerp(calmMusicVolume, tenseMusicVolume, Tension);
            musicSource.pitch = 1f + Tension * 0.15f;
        }

        if (tensionSource != null && tensionSound != null)
        {
            tensionSource.volume = Tension * tensionVolume;
        }
    }

    // Chamado pela ShadowCreature: 0.6 quando aparece, 1.0 quando persegue, 0.2 quando some.
    public void SetTensionTarget(float value)
    {
        targetTension = Mathf.Clamp01(value);
    }

    public void SetTension(float value)
    {
        Tension = Mathf.Clamp01(value);
        targetTension = Tension;
    }

    public void IncreaseTension(float amount)
    {
        SetTensionTarget(targetTension + amount);
    }

    // Toca um som único, com volume normal de celular.
    public void PlaySound(AudioClip clip, float volume = 0.8f)
    {
        if (clip == null || sfxSource == null) return;
        sfxSource.PlayOneShot(clip, volume);
    }

    public void PlaySoundAtPosition(AudioClip clip, Vector3 position, float volume = 0.8f)
    {
        if (clip == null) return;
        AudioSource.PlayClipAtPoint(clip, position, volume);
    }

    public void StopMusic()
    {
        if (musicSource != null) musicSource.Stop();
        if (tensionSource != null) tensionSource.Stop();
    }
}
