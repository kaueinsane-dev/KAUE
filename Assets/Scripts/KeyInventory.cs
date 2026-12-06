using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// FASE 2 - Arquivo 1: Inventário simples de chaves.
/// Guarda as chaves que o Kaue já pegou e responde se ele tem uma chave.
/// Coloque este script no Player.
/// Chaves da Fase 2:
///   chave_porao .... "Chave do Porão"
///   chave_sotao .... "Chave do Sótão"
///   chave_banheiro . "Chave do Banheiro"
/// Compatível com Unity 2022.3 LTS. Não depende de nenhum outro script.
/// </summary>
[Serializable]
public class KeyData
{
    public string id = "";
    public string displayName = "";

    public KeyData() { }

    public KeyData(string keyId, string keyDisplayName)
    {
        id = keyId;
        displayName = keyDisplayName;
    }
}

public class KeyInventory : MonoBehaviour
{
    public static KeyInventory Instance { get; private set; }

    public List<KeyData> keys = new List<KeyData>();

    public int KeyCount
    {
        get { return keys.Count; }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public bool HasKey(string keyId)
    {
        if (string.IsNullOrEmpty(keyId)) return true;
        foreach (KeyData key in keys)
        {
            if (key.id == keyId) return true;
        }
        return false;
    }

    public string GetKeyDisplayName(string keyId)
    {
        foreach (KeyData key in keys)
        {
            if (key.id == keyId) return key.displayName;
        }
        return keyId;
    }

    // Retorna false se o Kaue já tinha essa chave.
    public bool AddKey(string keyId, string displayName)
    {
        if (HasKey(keyId)) return false;
        keys.Add(new KeyData(keyId, displayName));

        KeyInventoryUI ui = FindObjectOfType<KeyInventoryUI>();
        if (ui != null) ui.Refresh();
        return true;
    }

    public bool AddKey(KeyData key)
    {
        if (key == null) return false;
        return AddKey(key.id, key.displayName);
    }

    // Usado pelo GameManager ao carregar um save.
    public void RestoreKeys(List<string> keyIds, List<string> keyNames)
    {
        keys.Clear();
        if (keyIds == null) return;
        for (int i = 0; i < keyIds.Count; i++)
        {
            string name = (keyNames != null && i < keyNames.Count) ? keyNames[i] : keyIds[i];
            keys.Add(new KeyData(keyIds[i], name));
        }

        KeyInventoryUI ui = FindObjectOfType<KeyInventoryUI>();
        if (ui != null) ui.Refresh();
    }

    public void ClearKeys()
    {
        keys.Clear();

        KeyInventoryUI ui = FindObjectOfType<KeyInventoryUI>();
        if (ui != null) ui.Refresh();
    }

    public List<string> GetKeyIds()
    {
        List<string> ids = new List<string>();
        foreach (KeyData key in keys)
        {
            ids.Add(key.id);
        }
        return ids;
    }

    public List<string> GetKeyNames()
    {
        List<string> names = new List<string>();
        foreach (KeyData key in keys)
        {
            names.Add(key.displayName);
        }
        return names;
    }
}
