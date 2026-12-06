using UnityEngine;

/// <summary>
/// FASE 2 - Arquivo 2 (REFEITO): Configuração gráfica realista.
/// Coloque este script num GameObject vazio na cena Game, chamado GraphicsSetup.
/// Ele aplica em runtime as configurações que tiram o visual quadrado / low-poly:
/// anti-aliasing, sombras suaves, neblina, luz ambiente escura e 60 FPS.
/// Isso NÃO substitui trocar o projeto para URP (veja GRAFICOS-REALISTAS.md),
/// mas já deixa o Built-in bem melhor. Com URP + Post Processing fica ainda melhor.
/// Compatível com Unity 2022.3 LTS. Não depende de nenhum outro script.
/// </summary>
public class GraphicsSetup : MonoBehaviour
{
    [Header("Qualidade")]
    public int antiAliasing = 4;
    public bool softShadows = true;

    [Header("Atmosfera de terror - Fase 4: mais escuro, mais neblina")]
    public Color ambientLight = new Color(0.12f, 0.12f, 0.13f);
    public Color fogColor = new Color(0.02f, 0.02f, 0.03f);
    public float fogDensity = 0.02f;

    private void Awake()
    {
        // Luzes por pixel: sem isso, no celular as luzes (lanterna e luzes
        // da casa) viram luz por vértice e as paredes grandes ficam pretas.
        QualitySettings.pixelLightCount = 4;
        // Anti-aliasing: tira o serrilhado das bordas. É o principal culpado
        // do visual "quadrado" no celular.
        QualitySettings.antiAliasing = antiAliasing;
        QualitySettings.anisotropicFiltering = AnisotropicFiltering.ForceEnable;
        QualitySettings.shadowResolution = ShadowResolution.High;
        QualitySettings.shadows = ShadowQuality.All;
        QualitySettings.softParticles = true;
        QualitySettings.realtimeReflectionProbes = true;

        // Sombras suaves, não duras e quadradas.
        QualitySettings.shadowProjection = ShadowProjection.StableFit;
        QualitySettings.shadowCascades = 2;

        // Luz ambiente escura e neblina, para o terror.
        RenderSettings.ambientLight = ambientLight;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = fogColor;
        RenderSettings.fogDensity = fogDensity;

        // Câmera: HDR e MSAA ligados, para luz e sombra suaves.
        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            mainCamera.allowHDR = true;
            mainCamera.allowMSAA = true;
        }

        Application.targetFrameRate = 60;
    }
}
