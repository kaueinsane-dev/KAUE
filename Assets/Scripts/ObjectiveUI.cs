using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// FASE 2 - Arquivo 4: Objetivo na tela.
/// Mostra o objetivo atual, tipo "Encontre a Chave do Sótão".
/// Coloque este script num GameObject vazio na cena Game, chamado ObjectiveUI.
/// Arraste um Text para objectiveText, no topo da tela.
/// Compatível com Unity 2022.3 LTS. Não depende de nenhum outro script.
/// </summary>
public class ObjectiveUI : MonoBehaviour
{
    public static ObjectiveUI Instance { get; private set; }

    [Header("Texto do objetivo (UI)")]
    public GameObject objectivePanel;
    public Text objectiveText;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (objectivePanel == null && objectiveText != null)
        {
            objectivePanel = objectiveText.gameObject;
        }
        if (objectivePanel != null) objectivePanel.SetActive(true);
    }

    public void SetObjective(string objective)
    {
        if (string.IsNullOrEmpty(objective)) return;
        if (objectiveText != null)
        {
            objectiveText.text = "Objetivo: " + objective;
        }
        if (objectivePanel != null) objectivePanel.SetActive(true);
    }
}
