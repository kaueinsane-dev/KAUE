using System.Collections;
using UnityEngine;

/// <summary>
/// FASE 4 - Final: Casa mais escura e assustadora, com neblina.
/// Coloque este script num GameObject vazio na cena Game, chamado Atmosphere.
/// Ele deixa a luz ambiente mais escura, a neblina mais densa e as luzes
/// da casa mais fracas. De vez em quando, uma luz pisca sozinha, como
/// se a casa estivesse viva.
/// Não apaga a lanterna (Spot) e não mexe na luz vermelha da criatura.
/// Compatível com Unity 2022.3 LTS. Não depende de nenhum outro script.
/// </summary>
public class AtmosphereManager : MonoBehaviour
{
    [Header("Escuridão e neblina")]
    public Color ambientLight = new Color(0.04f, 0.04f, 0.05f);
    public Color fogColor = new Color(0.02f, 0.02f, 0.03f);
    public float fogDensity = 0.035f;

    [Header("Luzes da casa")]
    public float lightDimFactor = 0.7f;

    [Header("Luz piscando sozinha")]
    public float minFlickerInterval = 4f;
    public float maxFlickerInterval = 9f;
    public float flickerDuration = 0.6f;

    private void Start()
    {
        RenderSettings.ambientLight = ambientLight;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = fogColor;
        RenderSettings.fogDensity = fogDensity;

        // Deixa as luzes da casa mais fracas, sem apagar nenhuma.
        Light[] lights = FindObjectsOfType<Light>();
        foreach (Light light in lights)
        {
            if (light == null) continue;
            if (light.type == LightType.Point)
            {
                light.intensity *= lightDimFactor;
            }
        }

        StartCoroutine(FlickerRoutine());
    }

    private IEnumerator FlickerRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minFlickerInterval, maxFlickerInterval));

            Light[] lights = FindObjectsOfType<Light>();
            if (lights == null || lights.Length == 0) continue;

            Light target = lights[Random.Range(0, lights.Length)];
            if (target == null || target.type != LightType.Point) continue;

            float originalIntensity = target.intensity;
            float timer = 0f;
            while (timer < flickerDuration)
            {
                timer += Time.deltaTime;
                target.intensity = Random.value > 0.5f ? originalIntensity : 0f;
                yield return new WaitForSeconds(0.08f);
            }
            target.intensity = originalIntensity;
        }
    }
}
