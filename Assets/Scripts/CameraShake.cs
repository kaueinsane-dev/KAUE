using UnityEngine;

/// <summary>
/// FASE 2 - Arquivo 3 (CORRIGIDO na revisão da Fase 2): Tela tremendo.
/// Coloque este script na Main Camera, filha do Player.
/// Chame Shake() quando der um susto ou um jumpscare.
/// O tremor usa trauma: quanto maior o trauma, mais forte o tremor,
/// e ele diminui sozinho com o tempo.
/// Correção: o tremor agora roda em LateUpdate, usando a posição atual
/// da câmera como base. Antes, ele brigava com o head bob do
/// PlayerController, que também escreve na posição da câmera a cada frame.
/// Também restaura o traumaDecay padrão quando o tremor acaba, para o
/// Shake(1f, duracao) do jumpscare não deixar os próximos sustos mais longos.
/// Compatível com Unity 2022.3 LTS. Não depende de nenhum outro script.
/// </summary>
public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    [Header("Tremor")]
    public float maxOffset = 0.15f;
    public float maxRotation = 2f;
    public float traumaDecay = 1.2f;

    private float trauma = 0f;
    private float defaultTraumaDecay = 1.2f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        defaultTraumaDecay = traumaDecay;
    }

    // LateUpdate roda depois de todos os Update, inclusive do head bob.
    // Assim o tremor é aplicado por cima da posição que o PlayerController
    // acabou de escrever, e não é apagado por ele no próximo frame.
    private void LateUpdate()
    {
        if (trauma <= 0f) return;

        trauma -= traumaDecay * Time.deltaTime;
        if (trauma <= 0f)
        {
            trauma = 0f;
            traumaDecay = defaultTraumaDecay;
            return;
        }

        float shake = trauma * trauma;
        Vector3 basePos = transform.localPosition;
        Quaternion baseRot = transform.localRotation;

        float offsetX = (Mathf.PerlinNoise(Time.time * 30f, 0f) - 0.5f) * 2f * maxOffset * shake;
        float offsetY = (Mathf.PerlinNoise(0f, Time.time * 30f) - 0.5f) * 2f * maxOffset * shake;

        transform.localPosition = basePos + new Vector3(offsetX, offsetY, 0f);
        transform.localRotation = baseRot * Quaternion.Euler(
            (Mathf.PerlinNoise(Time.time * 25f, 10f) - 0.5f) * 2f * maxRotation * shake,
            (Mathf.PerlinNoise(10f, Time.time * 25f) - 0.5f) * 2f * maxRotation * shake,
            0f);
    }

    // traumaAmount de 0 a 1. Jumpscare usa 1.0, susto pequeno usa 0.4.
    public void Shake(float traumaAmount)
    {
        trauma = Mathf.Clamp01(trauma + traumaAmount);
    }

    public void Shake(float traumaAmount, float duration)
    {
        trauma = Mathf.Clamp01(trauma + traumaAmount);
        traumaDecay = 1f / Mathf.Max(duration, 0.1f);
    }
}
