using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// FASE 1 - Arquivo 5: Sistema de save em JSON.
/// Salva: posição e direção do Kaue, bateria e estado da lanterna,
/// quantas pilhas foram pegas e quais (por ID), quais portas estão abertas,
/// qual foi o último bilhete lido, qualidade, sensibilidade e volume.
/// Arquivo: Application.persistentDataPath/kaue_save.json
/// Compatível com Unity 2022.3 LTS. Não depende de nenhum outro script.
/// </summary>
[Serializable]
public class SaveData
{
    public bool hasSave = false;
    public string saveTime = "";

    // Kaue
    public Vector3 playerPosition = new Vector3(0f, 0f, 4.5f);
    public float playerYaw = 180f;

    // Lanterna
    public float flashlightBattery = 100f;
    public bool flashlightOn = true;

    // Pilhas
    public int batteriesCollected = 0;
    public List<string> collectedBatteryIds = new List<string>();

    // Portas abertas
    public List<string> openDoorIds = new List<string>();

    // Portas destrancadas - Fase 2
    public List<string> unlockedDoorIds = new List<string>();

    // Chaves coletadas - Fase 2
    public List<string> collectedKeyIds = new List<string>();
    public List<string> collectedKeyNames = new List<string>();

    // Último bilhete lido
    public string lastNoteId = "";
    public string lastNoteTitle = "";

    // Bilhetes coletados - Fase 2, Arquivo 4
    public List<string> collectedNoteIds = new List<string>();

    // Configurações
    public int qualityLevel = 1; // 0=Baixo, 1=Médio, 2=Alto
    public float sensitivity = 1.0f;
    public float volume = 0.8f;

    // FASE 2: chaves, documentos, objetivo atual e criaturas entram aqui.
}

public static class SaveSystem
{
    private const string FileName = "kaue_save.json";

    public static string SavePath
    {
        get { return Path.Combine(Application.persistentDataPath, FileName); }
    }

    public static bool HasSave()
    {
        try
        {
            if (!File.Exists(SavePath)) return false;
            SaveData data = Load();
            return data != null && data.hasSave;
        }
        catch
        {
            return false;
        }
    }

    public static void Save(SaveData data)
    {
        if (data == null) return;
        try
        {
            data.hasSave = true;
            data.saveTime = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(SavePath, json);
            Debug.Log("[KAUE] Save gravado em: " + SavePath);
        }
        catch (Exception e)
        {
            Debug.LogError("[KAUE] Falha ao salvar: " + e.Message);
        }
    }

    public static SaveData Load()
    {
        try
        {
            if (!File.Exists(SavePath)) return null;
            string json = File.ReadAllText(SavePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            if (data == null) return null;
            if (data.collectedBatteryIds == null) data.collectedBatteryIds = new List<string>();
            if (data.openDoorIds == null) data.openDoorIds = new List<string>();
            if (data.unlockedDoorIds == null) data.unlockedDoorIds = new List<string>();
            if (data.collectedKeyIds == null) data.collectedKeyIds = new List<string>();
            if (data.collectedKeyNames == null) data.collectedKeyNames = new List<string>();
            if (data.collectedNoteIds == null) data.collectedNoteIds = new List<string>();
            return data;
        }
        catch (Exception e)
        {
            Debug.LogError("[KAUE] Falha ao carregar save: " + e.Message);
            return null;
        }
    }

    public static void Delete()
    {
        try
        {
            if (File.Exists(SavePath)) File.Delete(SavePath);
        }
        catch (Exception e)
        {
            Debug.LogError("[KAUE] Falha ao apagar save: " + e.Message);
        }
    }
}
