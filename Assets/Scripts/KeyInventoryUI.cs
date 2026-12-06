using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// FASE 2 - Arquivo 1: Inventário simples na tela.
/// Mostra as chaves que o Kaue já pegou, uma por linha.
/// Coloque este script na HUD e arraste um Text para inventoryText.
/// Exemplo do texto:
///   Chaves:
///   - Chave do Porão
///   - Chave do Sótão
/// Se não tiver nenhuma chave, mostra "Chaves: nenhuma".
/// Compatível com Unity 2022.3 LTS. Depende só de KeyInventory.cs.
/// </summary>
public class KeyInventoryUI : MonoBehaviour
{
    [Header("Texto do inventário (UI)")]
    public Text inventoryText;

    [Header("Inventário de chaves")]
    public KeyInventory keyInventory;

    private int lastCount = -1;

    private void Awake()
    {
        if (keyInventory == null)
        {
            keyInventory = FindObjectOfType<KeyInventory>();
        }
    }

    private void Start()
    {
        Refresh();
    }

    private void Update()
    {
        if (keyInventory == null) return;
        if (keyInventory.KeyCount != lastCount)
        {
            Refresh();
        }
    }

    public void Refresh()
    {
        if (inventoryText == null) return;

        if (keyInventory == null || keyInventory.KeyCount == 0)
        {
            lastCount = 0;
            inventoryText.text = "Chaves: nenhuma";
            return;
        }

        lastCount = keyInventory.KeyCount;
        string text = "Chaves:";
        foreach (string name in keyInventory.GetKeyNames())
        {
            text += "\n- " + name;
        }
        inventoryText.text = text;
    }
}
