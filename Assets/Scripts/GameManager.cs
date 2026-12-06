using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// FASE 1 - Arquivo 5: Gerenciador do jogo (só na cena Game).
/// Pausa, salvar, carregar, qualidade, sensibilidade e volume.
/// CONTINUAR volta exatamente de onde parou: posição, direção, bateria,
/// pilhas coletadas, portas abertas e último bilhete lido.
/// Pausa: ESC no PC ou botão de pausa no celular (PauseMenu.cs).
/// Ao pausar, o jogo salva automaticamente.
/// Sem vida, sem sanidade, sem criaturas - isso é Fase 2/3.
/// Compatível com Unity 2022.3 LTS.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    // Definido pelo Menu Inicial antes de carregar a cena Game.
    public static bool ShouldLoadSave = false;

    [Header("Painel de pausa (UI)")]
    public GameObject pausePanel;

    [Header("Estado")]
    public bool IsPaused = false;

    public string LastNoteId { get; private set; }
    public string LastNoteTitle { get; private set; }

    private int qualityLevel = 1;
    private float sensitivity = 1.0f;
    private float volume = 0.8f;

    private PlayerController playerController;
    private InteractionController interactionController;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        Time.timeScale = 1f;
        IsPaused = false;
    }

    private void Start()
    {
        playerController = FindObjectOfType<PlayerController>();
        interactionController = FindObjectOfType<InteractionController>();

        if (pausePanel != null) pausePanel.SetActive(false);

        if (ShouldLoadSave && SaveSystem.HasSave())
        {
            ShouldLoadSave = false;
            LoadGame();
        }
        else
        {
            ShouldLoadSave = false;
            ApplySettingsFromSaveOrDefault();
        }
    }

    private void Update()
    {
        // ESC no PC abre/fecha a pausa. No celular, o botão de pausa chama TogglePause().
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    // ================= PAUSA =================

    public void TogglePause()
    {
        if (IsPaused) ResumeGame();
        else PauseGame();
    }

    public void PauseGame()
    {
        IsPaused = true;
        Time.timeScale = 0f;

        if (playerController != null) playerController.enabled = false;
        if (interactionController != null) interactionController.enabled = false;

        if (pausePanel != null) pausePanel.SetActive(true);

        if (!Application.isMobilePlatform)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // Salva automaticamente ao pausar.
        SaveGame();
    }

    public void ResumeGame()
    {
        IsPaused = false;
        Time.timeScale = 1f;

        if (playerController != null) playerController.enabled = true;
        if (interactionController != null) interactionController.enabled = true;

        if (pausePanel != null) pausePanel.SetActive(false);

        if (!Application.isMobilePlatform)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void SaveAndQuitToMenu()
    {
        SaveGame();
        Time.timeScale = 1f;
        IsPaused = false;
        SceneManager.LoadScene("MainMenu");
    }

    // ================= SAVE / LOAD =================

    // Salva tudo: posição, pilhas, portas abertas e último bilhete lido.
    public void SaveGame()
    {
        SaveData data = new SaveData();

        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            data.playerPosition = player.transform.position;
            data.playerYaw = player.Yaw;
        }

        FlashlightController flashlight = FindObjectOfType<FlashlightController>();
        if (flashlight != null)
        {
            data.flashlightBattery = flashlight.Battery;
            data.flashlightOn = flashlight.isOn;
        }

        BatteryPickup[] pickups = FindObjectsOfType<BatteryPickup>(true);
        data.collectedBatteryIds = new List<string>();
        foreach (BatteryPickup pickup in pickups)
        {
            if (pickup.IsCollected)
            {
                data.collectedBatteryIds.Add(pickup.pickupId);
            }
        }
        data.batteriesCollected = data.collectedBatteryIds.Count;

        Door[] doors = FindObjectsOfType<Door>(true);
        data.openDoorIds = new List<string>();
        data.unlockedDoorIds = new List<string>();
        foreach (Door door in doors)
        {
            if (door.IsOpen)
            {
                data.openDoorIds.Add(door.DoorId);
            }
            if (!door.IsLocked && !string.IsNullOrEmpty(door.requiredKeyId))
            {
                data.unlockedDoorIds.Add(door.DoorId);
            }
        }

        // Chaves - Fase 2
        KeyInventory inventory = FindObjectOfType<KeyInventory>();
        if (inventory != null)
        {
            data.collectedKeyIds = inventory.GetKeyIds();
            data.collectedKeyNames = inventory.GetKeyNames();
        }
        else
        {
            data.collectedKeyIds = new List<string>();
            data.collectedKeyNames = new List<string>();
        }

        data.lastNoteId = LastNoteId != null ? LastNoteId : "";
        data.lastNoteTitle = LastNoteTitle != null ? LastNoteTitle : "";

        // Bilhetes coletados - Fase 2, Arquivo 4
        StoryManager story = FindObjectOfType<StoryManager>();
        if (story != null)
        {
            data.collectedNoteIds = story.GetCollectedNoteIds();
        }
        else
        {
            data.collectedNoteIds = new List<string>();
        }

        data.qualityLevel = qualityLevel;
        data.sensitivity = sensitivity;
        data.volume = volume;

        SaveSystem.Save(data);
    }

    public void AutoSave()
    {
        SaveGame();
    }

    public void LoadGame()
    {
        SaveData data = SaveSystem.Load();
        if (data == null) return;

        qualityLevel = Mathf.Clamp(data.qualityLevel, 0, 2);
        sensitivity = data.sensitivity;
        volume = data.volume;
        LastNoteId = data.lastNoteId;
        LastNoteTitle = data.lastNoteTitle;
        ApplyQualityAndVolume();

        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            player.Teleport(data.playerPosition, data.playerYaw);
            player.mouseSensitivity = sensitivity;
        }

        FlashlightController flashlight = FindObjectOfType<FlashlightController>();
        if (flashlight != null)
        {
            flashlight.SetBattery(data.flashlightBattery);
            flashlight.SetOn(data.flashlightOn);
        }

        // Pilhas já coletadas somem da cena.
        BatteryPickup[] pickups = FindObjectsOfType<BatteryPickup>(true);
        foreach (BatteryPickup pickup in pickups)
        {
            if (data.collectedBatteryIds.Contains(pickup.pickupId))
            {
                pickup.SetCollected(true);
            }
        }

        // Portas que estavam abertas voltam abertas.
        // Portas destrancadas continuam destrancadas.
        Door[] doors = FindObjectsOfType<Door>(true);
        foreach (Door door in doors)
        {
            if (data.openDoorIds.Contains(door.DoorId))
            {
                door.SetOpen(true, true);
            }
            if (data.unlockedDoorIds.Contains(door.DoorId))
            {
                door.SetLocked(false);
            }
        }

        // Chaves já coletadas voltam para o inventário e somem do chão.
        KeyInventory inventory = FindObjectOfType<KeyInventory>();
        if (inventory != null)
        {
            inventory.RestoreKeys(data.collectedKeyIds, data.collectedKeyNames);
        }
        KeyPickup[] keyPickups = FindObjectsOfType<KeyPickup>(true);
        foreach (KeyPickup keyPickup in keyPickups)
        {
            if (data.collectedKeyIds.Contains(keyPickup.keyId))
            {
                keyPickup.SetCollected(true);
            }
        }

        // Bilhetes já lidos não contam de novo, mas podem ser lidos de novo.
        StoryManager story = FindObjectOfType<StoryManager>();
        if (story != null)
        {
            story.RestoreProgress(data.collectedNoteIds);
        }
        NoteInteractable[] notes = FindObjectsOfType<NoteInteractable>(true);
        foreach (NoteInteractable note in notes)
        {
            if (data.collectedNoteIds.Contains(note.noteId))
            {
                note.SetCollected(true);
            }
        }

        // Fase 2: a sombra não fica perseguindo depois de carregar o save.
        ShadowCreature creature = FindObjectOfType<ShadowCreature>();
        if (creature != null)
        {
            creature.ResetCreature();
        }
    }

    private void ApplySettingsFromSaveOrDefault()
    {
        SaveData data = SaveSystem.Load();
        if (data != null)
        {
            qualityLevel = Mathf.Clamp(data.qualityLevel, 0, 2);
            sensitivity = data.sensitivity;
            volume = data.volume;
        }
        ApplyQualityAndVolume();

        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null) player.mouseSensitivity = sensitivity;
    }

    private void ApplyQualityAndVolume()
    {
        // No Unity, os níveis são 0=Very Low, 1=Low, 2=Medium, 3=High, 4=Very High.
        // O nosso 0=Baixo, 1=Médio, 2=Alto vira 1, 2 e 3 no Unity.
        QualitySettings.SetQualityLevel(qualityLevel + 1, true);
        AudioListener.volume = volume;
    }

    // Chamado pelo bilhete (NoteInteractable) quando o Kaue lê um bilhete.
    public void SetLastNoteRead(string noteId, string noteTitle)
    {
        LastNoteId = noteId;
        LastNoteTitle = noteTitle;
    }

    // ================= CONFIGURAÇÕES =================

    public void SetQualityLevel(int level)
    {
        qualityLevel = Mathf.Clamp(level, 0, 2);
        ApplyQualityAndVolume();
    }

    public void SetSensitivity(float value)
    {
        sensitivity = Mathf.Clamp(value, 0.2f, 3f);
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null) player.mouseSensitivity = sensitivity;
    }

    public void SetVolume(float value)
    {
        volume = Mathf.Clamp01(value);
        AudioListener.volume = volume;
    }

    public void SetStartupSettings(int q, float sens, float vol)
    {
        qualityLevel = Mathf.Clamp(q, 0, 2);
        sensitivity = sens;
        volume = vol;
        ApplyQualityAndVolume();
    }
}
