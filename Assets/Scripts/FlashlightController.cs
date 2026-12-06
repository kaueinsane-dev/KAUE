using UnityEngine;

/// <summary>
/// FASE 1 - Arquivo 2: Lanterna com bateria.
/// Liga/desliga com botão no celular ou tecla F no PC.
/// Bateria drena com o uso, apaga em 0% e só volta com pilha.
/// Pisca quando a bateria está fraca (abaixo de 20%).
/// Som de clique ao ligar/desligar.
/// Compatível com Unity 2022.3 LTS. Não depende de nenhum outro script.
/// </summary>
public class FlashlightController : MonoBehaviour
{
    [Header("Luz")]
    public Light spotLight;
    public float baseIntensity = 2.5f;

    [Header("Bateria")]
    public float maxBattery = 100f;
    public float drainPerSecond = 0.4f; // 100% dura ~250 segundos ligada
    public float batteryPerPickup = 50f; // cada pilha recarrega +50%
    public float lowBatteryThreshold = 20f; // abaixo disso a luz pisca

    [Header("Som de clique")]
    public AudioClip clickSound;
    public float clickVolume = 0.8f;

    [Header("Estado inicial")]
    public bool isOn = true;

    private float battery = 100f;
    private AudioSource audioSource;
    private float flickerTimer = 0f;

    public float Battery { get { return battery; } }
    public float BatteryPercent { get { return Mathf.Clamp01(battery / maxBattery); } }
    public bool IsOn { get { return isOn && battery > 0f; } }
    public bool IsLowBattery { get { return battery > 0f && battery <= lowBatteryThreshold; } }

    private void Awake()
    {
        // Luz: usa a que foi arrastada no Inspector, ou cria uma se não houver.
        if (spotLight == null)
        {
            spotLight = GetComponentInChildren<Light>();
        }
        if (spotLight == null)
        {
            GameObject go = new GameObject("Flashlight");
            go.transform.SetParent(transform);
            go.transform.localPosition = new Vector3(0.15f, -0.1f, 0.2f);
            go.transform.localRotation = Quaternion.identity;
            spotLight = go.AddComponent<Light>();
        }

        spotLight.type = LightType.Spot;
        spotLight.spotAngle = 60f;
        spotLight.range = 20f;
        spotLight.intensity = baseIntensity;
        spotLight.color = new Color(1f, 0.95f, 0.8f);

        // Som: usa o AudioSource do objeto, ou cria um se não houver.
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        audioSource.playOnAwake = false;
    }

    private void Update()
    {
        // Tecla F no PC para testar. No celular, use o botão da UI
        // ligando o OnClick dele no método ToggleFlashlight().
        if (Input.GetKeyDown(KeyCode.F))
        {
            ToggleFlashlight();
        }

        // Drena a bateria só enquanto a lanterna está ligada.
        if (isOn && battery > 0f)
        {
            battery -= drainPerSecond * Time.deltaTime;
            if (battery <= 0f)
            {
                battery = 0f;
                isOn = false;
            }
        }

        if (spotLight == null) return;

        // Luz apagada quando está desligada ou sem bateria.
        if (!IsOn)
        {
            spotLight.enabled = false;
            return;
        }

        spotLight.enabled = true;

        // Pisca quando a bateria está fraca.
        if (IsLowBattery)
        {
            flickerTimer -= Time.deltaTime;
            if (flickerTimer <= 0f)
            {
                // Apaga por um instante, de forma aleatória.
                bool flickerOff = Random.value < 0.25f;
                spotLight.intensity = flickerOff ? 0f : baseIntensity * Random.Range(0.6f, 1f);
                flickerTimer = Random.Range(0.05f, 0.25f);
            }
        }
        else
        {
            spotLight.intensity = baseIntensity;
        }
    }

    // Ligue este método no botão LANTERNA da UI (OnClick).
    public void ToggleFlashlight()
    {
        // Sem bateria, não liga.
        if (battery <= 0f && !isOn)
        {
            return;
        }

        isOn = !isOn;
        PlayClickSound();
    }

    // Mesmo que ToggleFlashlight(), para compatibilidade.
    public void Toggle()
    {
        ToggleFlashlight();
    }

    public void SetOn(bool value)
    {
        if (value && battery <= 0f) return;
        if (isOn != value)
        {
            isOn = value;
            PlayClickSound();
        }
    }

    // Chamado pela pilha (BatteryPickup) ao coletar.
    public void AddBattery(float amount)
    {
        battery = Mathf.Clamp(battery + amount, 0f, maxBattery);
    }

    public void AddBattery()
    {
        AddBattery(batteryPerPickup);
    }

    // Para o sistema de salvar (Arquivo 5) ler e restaurar a bateria.
    public void SetBattery(float value)
    {
        battery = Mathf.Clamp(value, 0f, maxBattery);
        if (battery <= 0f) isOn = false;
    }

    private void PlayClickSound()
    {
        if (audioSource != null && clickSound != null)
        {
            audioSource.PlayOneShot(clickSound, clickVolume);
        }
    }
}
