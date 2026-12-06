using System.Collections;
using UnityEngine;

/// <summary>
/// FASE 2 - Arquivo 3: Gerenciador de sustos.
/// Sustos programados: luz apagando, som alto, tela tremendo e vulto passando.
/// Coloque este script num GameObject vazio na cena Game, chamado ScareManager.
/// Arraste sons de susto para os campos. Sem som, funciona sem erro.
/// Compatível com Unity 2022.3 LTS. Não depende de nenhum outro script.
/// </summary>
public class ScareManager : MonoBehaviour
{
    public static ScareManager Instance { get; private set; }

    public enum ScareType
    {
        WrongDoor,
        LightFlicker,
        LoudSound,
        ShadowPass
    }

    [Header("Sons de susto (opcional)")]
    public AudioClip wrongDoorSound;
    public AudioClip lightFlickerSound;
    public AudioClip loudScareSound;
    public AudioClip shadowPassSound;

    [Header("Força do susto")]
    public float wrongDoorShake = 0.5f;
    public float loudScareShake = 0.8f;

    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        audioSource.playOnAwake = false;
    }

    public void TriggerScare(ScareType type)
    {
        switch (type)
        {
            case ScareType.WrongDoor:
                TriggerWrongDoorScare();
                break;
            case ScareType.LightFlicker:
                TriggerLightFlicker(1.5f);
                break;
            case ScareType.LoudSound:
                TriggerLoudSound();
                break;
            case ScareType.ShadowPass:
                TriggerShadowPass();
                break;
        }
    }

    // Susto quando abrir a porta errada: som, tela tremendo e mensagem.
    public void TriggerWrongDoorScare()
    {
        PlaySound(wrongDoorSound, 0.9f);
        ShakeCamera(wrongDoorShake);

        if (HorrorAudioManager.Instance != null)
        {
            HorrorAudioManager.Instance.IncreaseTension(0.3f);
        }
        if (MessageDisplay.Instance != null)
        {
            MessageDisplay.Instance.ShowMessage("Essa não era a porta certa...");
        }
    }

    // Luz apagando e piscando por um tempo.
    public void TriggerLightFlicker(float duration)
    {
        PlaySound(lightFlickerSound, 0.7f);
        StartCoroutine(FlickerLightsRoutine(duration));
    }

    public void TriggerLightFlicker()
    {
        TriggerLightFlicker(1.5f);
    }

    // Som alto + tela tremendo.
    public void TriggerLoudSound()
    {
        PlaySound(loudScareSound, 1f);
        ShakeCamera(loudScareShake);

        if (HorrorAudioManager.Instance != null)
        {
            HorrorAudioManager.Instance.IncreaseTension(0.4f);
        }
    }

    // Vulto passando rápido: som + tremor leve + mensagem.
    public void TriggerShadowPass()
    {
        PlaySound(shadowPassSound, 0.8f);
        ShakeCamera(0.4f);

        if (MessageDisplay.Instance != null)
        {
            MessageDisplay.Instance.ShowMessage("Você viu aquilo?");
        }
    }

    private void PlaySound(AudioClip clip, float volume)
    {
        if (clip == null) return;
        if (audioSource != null)
        {
            audioSource.PlayOneShot(clip, volume);
        }
        else if (HorrorAudioManager.Instance != null)
        {
            HorrorAudioManager.Instance.PlaySound(clip, volume);
        }
    }

    private void ShakeCamera(float amount)
    {
        CameraShake shake = CameraShake.Instance;
        if (shake == null)
        {
            shake = FindObjectOfType<CameraShake>();
        }
        if (shake != null)
        {
            shake.Shake(amount);
        }
    }

    private IEnumerator FlickerLightsRoutine(float duration)
    {
        Light[] lights = FindObjectsOfType<Light>();
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            foreach (Light light in lights)
            {
                if (light == null) continue;
                // Só pisca as luzes fracas da casa, não a lanterna (Spot).
                if (light.type == LightType.Point)
                {
                    light.enabled = Random.value > 0.4f;
                }
            }
            yield return new WaitForSeconds(0.08f);
        }

        foreach (Light light in lights)
        {
            if (light != null && light.type == LightType.Point)
            {
                light.enabled = true;
            }
        }
    }
}
