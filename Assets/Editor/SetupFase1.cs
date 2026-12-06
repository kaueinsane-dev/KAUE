using UnityEditor;

/// <summary>
/// O SetupFase1 antigo referenciava UIManager, QualitySettingsManager
/// e TouchLook, classes que não existem mais no projeto, e quebrava
/// a compilação no Unity. Ele foi substituído pelo SetupCompleto.cs.
/// Este arquivo agora só redireciona o menu antigo para o setup completo.
/// Use: KAUE > Criar Jogo Completo (Fases 1-4)
/// </summary>
public static class SetupFase1
{
    [MenuItem("KAUE/Criar Cenas da Fase 1 (usa o setup completo)")]
    public static void CreateScenes()
    {
        SetupCompleto.CreateScenes();
    }
}
