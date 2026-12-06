using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// MONTAGEM COMPLETA DO JOGO KAUE - Fases 1 a 4.
/// Menu no Editor: KAUE > Criar Jogo Completo (Fases 1-4)
/// Cria do zero as cenas MainMenu e Game em Assets/Scenes/,
/// com TODOS os objetos das 4 fases já ligados, e adiciona as
/// duas ao Build Settings.
/// 
/// O que ele monta:
///   MainMenu: título KAUE assustador (ScaryTitle), JOGAR, CONTINUAR,
///     Configurações (qualidade, sensibilidade, volume, apagar save).
///   Game: GameManager, Casa (HouseBuilder), Player, câmera, lanterna,
///     Sombra (ShadowCreature), StoryManager, HorrorAudioManager,
///     ScareManager, GraphicsSetup, AtmosphereManager, HUD completa
///     (objetivo, chaves, mensagens, joystick, botões CORRER / LANTERNA /
///     AGACHAR / INTERAGIR / PAUSAR), painel de pausa, painel de leitura
///     de bilhete, jumpscare, Game Over e Você Escapou.
/// 
/// Sons são opcionais: os campos de AudioClip ficam vazios e o jogo
/// funciona em silêncio até você arrastar os sons. Nada dá erro sem som.
/// 
/// IMPORTANTE: este script substitui o SetupFase1.cs, que referenciava
/// UIManager, QualitySettingsManager e TouchLook, classes que não
/// existem mais no projeto e quebravam a compilação.
/// Unity 2022.3 LTS, Built-in Render Pipeline.
/// </summary>
public static class SetupCompleto
{
    [MenuItem("KAUE/Criar Jogo Completo (Fases 1-4)")]
    public static void CreateScenes()
    {
        Directory.CreateDirectory("Assets/Scenes");
        CreateGameScene();
        CreateMainMenuScene();

        EditorBuildSettings.scenes = new EditorBuildSettingsScene[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Game.unity", true)
        };

        EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        if (!Application.isBatchMode)
        {
            EditorUtility.DisplayDialog("KAUE - Jogo Completo",
            "Cenas criadas!\n\nMainMenu e Game estão em Assets/Scenes/ e já estão no Build Settings.\n\nO que foi montado:\n- Menu com KAUE assustador, JOGAR, CONTINUAR e Configurações\n- Game com casa, jogador, lanterna, sombra, história, HUD do celular,\n  pausa, Game Over e Você Escapou\n\nPara testar: abra a cena Game e aperte Play (WASD + mouse).\nPara o APK: File > Build Settings > Android > Switch Platform > Build.",
            "OK");
        }
        Debug.Log("[KAUE] Jogo completo criado: MainMenu + Game.");
    }

    // ================= HELPERS DE UI =================

    private static Canvas CreateCanvas(string name)
    {
        GameObject go = new GameObject(name);
        Canvas canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        go.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    private static void EnsureEventSystem()
    {
        if (Object.FindObjectOfType<EventSystem>() != null) return;
        GameObject go = new GameObject("EventSystem");
        go.AddComponent<EventSystem>();
        go.AddComponent<StandaloneInputModule>();
    }

    private static RectTransform SetRect(GameObject go, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 size)
    {
        RectTransform rt = go.GetComponent<RectTransform>();
        if (rt == null) rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;
        rt.localScale = Vector3.one;
        return rt;
    }

    private static Text CreateText(Transform parent, string name, string content, Vector2 anchoredPos, Vector2 size, int fontSize, Color color, TextAnchor anchor = TextAnchor.MiddleLeft)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        Text t = go.AddComponent<Text>();
        t.text = content;
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontSize = fontSize;
        t.color = color;
        t.alignment = anchor;
        SetRect(go, new Vector2(0f, 1f), new Vector2(0f, 1f), anchoredPos, size);
        return t;
    }

    private static Text CreateTextAnchored(Transform parent, string name, string content, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 size, int fontSize, Color color, TextAnchor anchor = TextAnchor.MiddleCenter)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        Text t = go.AddComponent<Text>();
        t.text = content;
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontSize = fontSize;
        t.color = color;
        t.alignment = anchor;
        SetRect(go, anchorMin, anchorMax, anchoredPos, size);
        return t;
    }

    private static Button CreateButton(Transform parent, string name, string label, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 size)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        Image img = go.AddComponent<Image>();
        img.color = new Color(0.15f, 0.15f, 0.18f, 0.9f);
        Button btn = go.AddComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.normalColor = new Color(0.15f, 0.15f, 0.18f, 0.9f);
        cb.highlightedColor = new Color(0.35f, 0.25f, 0.15f, 0.95f);
        cb.pressedColor = new Color(0.5f, 0.35f, 0.2f, 0.95f);
        btn.colors = cb;
        SetRect(go, anchorMin, anchorMax, anchoredPos, size);

        GameObject labelGo = new GameObject("Texto");
        labelGo.transform.SetParent(go.transform, false);
        Text t = labelGo.AddComponent<Text>();
        t.text = label;
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontSize = 22;
        t.color = Color.white;
        t.alignment = TextAnchor.MiddleCenter;
        SetRect(labelGo, new Vector2(0f, 0f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero);
        return btn;
    }

    private static Button CreateButtonCentered(Transform parent, string name, string label, Vector2 anchoredPos, Vector2 size)
    {
        return CreateButton(parent, name, label,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), anchoredPos, size);
    }

    private static GameObject CreatePanel(Transform parent, string name, Color color, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 size)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        Image img = go.AddComponent<Image>();
        img.color = color;
        SetRect(go, anchorMin, anchorMax, anchoredPos, size);
        return go;
    }

    private static GameObject CreateFullscreenPanel(Transform parent, string name, Color color)
    {
        return CreatePanel(parent, name, color,
            new Vector2(0f, 0f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero);
    }

    private static Slider CreateSlider(Transform parent, string name, Vector2 anchoredPos, Vector2 size)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        Image bg = go.AddComponent<Image>();
        bg.color = new Color(0.2f, 0.2f, 0.22f, 0.9f);
        Slider slider = go.AddComponent<Slider>();
        SetRect(go, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), anchoredPos, size);

        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(go.transform, false);
        SetRect(fillArea, new Vector2(0f, 0f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero);
        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(fillArea.transform, false);
        Image fillImg = fill.AddComponent<Image>();
        fillImg.color = new Color(0.9f, 0.7f, 0.2f);
        SetRect(fill, new Vector2(0f, 0f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero);
        slider.fillRect = fill.GetComponent<RectTransform>();

        GameObject handleArea = new GameObject("Handle Slide Area");
        handleArea.transform.SetParent(go.transform, false);
        SetRect(handleArea, new Vector2(0f, 0f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero);
        GameObject handle = new GameObject("Handle");
        handle.transform.SetParent(handleArea.transform, false);
        Image handleImg = handle.AddComponent<Image>();
        handleImg.color = Color.white;
        SetRect(handle, new Vector2(0f, 0f), new Vector2(0f, 1f), Vector2.zero, new Vector2(20f, 0f));
        slider.handleRect = handle.GetComponent<RectTransform>();
        slider.targetGraphic = handleImg;
        return slider;
    }

    // ================= CENA GAME =================

    private static void CreateGameScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        EnsureEventSystem();

        GameObject sun = new GameObject("LuzAmbiente");
        Light sunLight = sun.AddComponent<Light>();
        sunLight.type = LightType.Directional;
        sunLight.intensity = 0.3f;
        sunLight.color = new Color(0.6f, 0.65f, 0.8f);
        sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        // ---------- Gerenciadores ----------
        GameObject gmGo = new GameObject("GameManager");
        GameManager gameManager = gmGo.AddComponent<GameManager>();

        GameObject graphicsGo = new GameObject("GraphicsSetup");
        graphicsGo.AddComponent<GraphicsSetup>();

        GameObject atmosphereGo = new GameObject("Atmosphere");
        atmosphereGo.AddComponent<AtmosphereManager>();

        GameObject audioGo = new GameObject("AudioManager");
        audioGo.AddComponent<HorrorAudioManager>();

        GameObject scareGo = new GameObject("ScareManager");
        scareGo.AddComponent<ScareManager>();

        GameObject storyGo = new GameObject("StoryManager");
        StoryManager storyManager = storyGo.AddComponent<StoryManager>();

        // ---------- Casa ----------
        GameObject house = new GameObject("Casa");
        house.AddComponent<HouseBuilder>();

        // ---------- Sombra ----------
        GameObject shadowGo = new GameObject("Sombra");
        shadowGo.transform.position = Vector3.zero;
        shadowGo.AddComponent<ShadowCreature>();

        // ---------- Player ----------
        GameObject player = new GameObject("Player");
        player.transform.position = new Vector3(0f, 0.1f, 4.5f);
        player.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        player.tag = "Player";
        CharacterController cc = player.AddComponent<CharacterController>();
        cc.height = 1.8f;
        cc.radius = 0.35f;
        cc.stepOffset = 0.3f;
        cc.center = new Vector3(0f, 0.9f, 0f);
        PlayerController pc = player.AddComponent<PlayerController>();
        pc.walkSpeed = 4f;
        pc.runSpeed = 7f;
        pc.mouseSensitivity = 1f;
        player.AddComponent<InteractionController>();
        player.AddComponent<KeyInventory>();
        player.AddComponent<PlayerFootsteps>();

        GameObject camGo = new GameObject("CameraPrincipal");
        camGo.transform.SetParent(player.transform, false);
        camGo.transform.localPosition = new Vector3(0f, 1.65f, 0f);
        Camera cam = camGo.AddComponent<Camera>();
        cam.nearClipPlane = 0.05f;
        cam.farClipPlane = 100f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        camGo.AddComponent<AudioListener>();
        camGo.AddComponent<CameraShake>();
        pc.cameraTransform = camGo.transform;

        GameObject flashGo = new GameObject("Lanterna");
        flashGo.transform.SetParent(camGo.transform, false);
        flashGo.transform.localPosition = new Vector3(0.15f, -0.12f, 0.25f);
        Light spot = flashGo.AddComponent<Light>();
        spot.type = LightType.Spot;
        spot.spotAngle = 55f;
        spot.range = 18f;
        spot.intensity = 2.2f;
        FlashlightController flash = camGo.AddComponent<FlashlightController>();
        flash.spotLight = spot;

        // ---------- HUD ----------
        Canvas hud = CreateCanvas("HUD");

        // Objetivo no topo esquerdo
        Text objectiveText = CreateText(hud.transform, "TextoObjetivo", "Objetivo: Encontre os bilhetes da família (0/4)",
            new Vector2(270f, -40f), new Vector2(600f, 40f), 20, new Color(1f, 0.85f, 0.4f));
        // Pivô no canto superior esquerdo: sem isso o texto começa 300 px
        // à esquerda da posição e fica cortado na borda da tela.
        objectiveText.rectTransform.pivot = new Vector2(0f, 1f);
        SetRect(objectiveText.gameObject, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(270f, -40f), new Vector2(600f, 40f));
        GameObject objectiveGo = new GameObject("ObjectiveUI");
        ObjectiveUI objectiveUI = objectiveGo.AddComponent<ObjectiveUI>();
        objectiveUI.objectiveText = objectiveText;
        objectiveUI.objectivePanel = objectiveText.gameObject;

        // Chaves no topo esquerdo, abaixo do objetivo
        Text keysText = CreateText(hud.transform, "TextoChaves", "Chaves: nenhuma",
            new Vector2(270f, -80f), new Vector2(600f, 40f), 20, Color.white);
        keysText.rectTransform.pivot = new Vector2(0f, 1f);
        SetRect(keysText.gameObject, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(270f, -80f), new Vector2(600f, 40f));
        GameObject keysGo = new GameObject("KeyInventoryUI");
        KeyInventoryUI keysUI = keysGo.AddComponent<KeyInventoryUI>();
        keysUI.inventoryText = keysText;

        // Mensagens no centro da tela
        Text messageText = CreateTextAnchored(hud.transform, "TextoMensagem", "",
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 200f), new Vector2(800f, 40f), 22, new Color(1f, 0.85f, 0.4f));
        GameObject messageGo = new GameObject("MessageDisplay");
        MessageDisplay messageDisplay = messageGo.AddComponent<MessageDisplay>();
        messageDisplay.messageText = messageText;

        // ---------- Botão INTERAGIR ----------
        Button interactBtn = CreateButton(hud.transform, "BotaoInteragir", "INTERAGIR",
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 260f), new Vector2(200f, 70f));
        Text interactLabel = interactBtn.GetComponentInChildren<Text>();
        InteractButton interactButton = interactBtn.gameObject.AddComponent<InteractButton>();
        interactButton.interactButton = interactBtn;
        interactButton.promptText = interactLabel;
        interactButton.interactionController = player.GetComponent<InteractionController>();

        // ---------- Controles móveis ----------
        GameObject mobilePanel = CreatePanel(hud.transform, "ControlesMoveis", new Color(1f, 1f, 1f, 0f),
            new Vector2(0f, 0f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero);
        MobileControls mobile = mobilePanel.AddComponent<MobileControls>();

        GameObject joyBg = CreatePanel(mobilePanel.transform, "JoystickFundo", new Color(1f, 1f, 1f, 0.15f),
            new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(160f, 160f), new Vector2(200f, 200f));
        GameObject knob = CreatePanel(joyBg.transform, "JoystickBotao", new Color(1f, 1f, 1f, 0.5f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(90f, 90f));
        MobileJoystick joy = joyBg.AddComponent<MobileJoystick>();
        joy.background = joyBg.GetComponent<RectTransform>();
        joy.knob = knob.GetComponent<RectTransform>();
        joy.radius = 90f;
        mobile.joystick = joy;
        pc.joystick = joy;

        Button runBtn = CreateButton(mobilePanel.transform, "BotaoCorrer", "CORRER",
            new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-110f, 140f), new Vector2(120f, 120f));
        runBtn.gameObject.AddComponent<HoldButton>();
        Button crouchBtn = CreateButton(mobilePanel.transform, "BotaoAgachar", "AGACHAR",
            new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-250f, 110f), new Vector2(90f, 90f));
        Button flashBtn = CreateButton(mobilePanel.transform, "BotaoLanterna", "LANTERNA",
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-50f, -130f), new Vector2(80f, 80f));
        Button pauseBtn = CreateButton(mobilePanel.transform, "BotaoPausar", "II",
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-40f, -40f), new Vector2(60f, 60f));

        mobile.runButton = runBtn;
        mobile.crouchButton = crouchBtn;
        mobile.flashlightButton = flashBtn;
        mobile.pauseButton = pauseBtn;
        mobile.interactButton = interactButton;
        mobile.player = pc;
        mobile.flashlight = flash;

        // ---------- Pausa ----------
        GameObject pausePanel = CreatePanel(hud.transform, "PainelPausa", new Color(0.05f, 0.05f, 0.07f, 0.95f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(600f, 500f));
        CreateTextAnchored(pausePanel.transform, "TituloPausa", "PAUSADO",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -60f), new Vector2(400f, 50f), 32, Color.white);
        Button resumeBtn = CreateButtonCentered(pausePanel.transform, "BotaoContinuar", "Continuar", new Vector2(0f, 80f), new Vector2(300f, 60f));
        Button saveQuitBtn = CreateButtonCentered(pausePanel.transform, "BotaoSalvarSair", "Salvar e sair", new Vector2(0f, 0f), new Vector2(300f, 60f));
        pausePanel.SetActive(false);

        GameObject pauseMenuGo = new GameObject("PauseMenu");
        PauseMenu pauseMenu = pauseMenuGo.AddComponent<PauseMenu>();
        pauseMenu.pauseButton = pauseBtn;
        pauseMenu.resumeButton = resumeBtn;
        pauseMenu.saveAndQuitButton = saveQuitBtn;
        mobile.pauseMenu = pauseMenu;
        gameManager.pausePanel = pausePanel;

        // ---------- Leitura de bilhete ----------
        GameObject notePanel = CreatePanel(hud.transform, "PainelBilhete", new Color(0.05f, 0.05f, 0.07f, 0.98f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(700f, 500f));
        Text noteTitle = CreateTextAnchored(notePanel.transform, "TituloBilhete", "Bilhete",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -50f), new Vector2(600f, 50f), 28, new Color(1f, 0.85f, 0.4f));
        Text noteBody = CreateTextAnchored(notePanel.transform, "TextoBilhete", "",
            new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0f, -20f), new Vector2(600f, 350f), 22, Color.white);
        Button noteCloseBtn = CreateButtonCentered(notePanel.transform, "BotaoFecharBilhete", "Fechar", new Vector2(0f, -200f), new Vector2(200f, 60f));
        notePanel.SetActive(false);

        GameObject noteReaderGo = new GameObject("NoteReader");
        NoteReaderUI noteReader = noteReaderGo.AddComponent<NoteReaderUI>();
        noteReader.notePanel = notePanel;
        noteReader.titleText = noteTitle;
        noteReader.bodyText = noteBody;
        UnityEventTools.AddPersistentListener(noteCloseBtn.onClick, noteReader.CloseNote);

        // ---------- Jumpscare ----------
        GameObject jumpscarePanel = CreateFullscreenPanel(hud.transform, "PainelJumpscare", new Color(0.8f, 0f, 0f, 1f));
        Image jumpscareImage = jumpscarePanel.GetComponent<Image>();
        jumpscarePanel.SetActive(false);
        GameObject jumpscareGo = new GameObject("JumpscareUI");
        JumpscareUI jumpscareUI = jumpscareGo.AddComponent<JumpscareUI>();
        jumpscareUI.jumpscarePanel = jumpscarePanel;
        jumpscareUI.jumpscareImage = jumpscareImage;

        // ---------- Game Over ----------
        GameObject gameOverPanel = CreateFullscreenPanel(hud.transform, "PainelGameOver", new Color(0.1f, 0f, 0f, 0.95f));
        CreateTextAnchored(gameOverPanel.transform, "TituloGameOver", "GAME OVER",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -140f), new Vector2(600f, 80f), 64, new Color(0.9f, 0.1f, 0.1f));
        CreateTextAnchored(gameOverPanel.transform, "TextoGameOver", "A sombra te pegou.",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -230f), new Vector2(600f, 40f), 24, Color.white);
        Button retryBtn = CreateButtonCentered(gameOverPanel.transform, "BotaoTentarDeNovo", "Tentar de Novo", new Vector2(0f, 40f), new Vector2(320f, 70f));
        Button gameOverMenuBtn = CreateButtonCentered(gameOverPanel.transform, "BotaoMenuGameOver", "Voltar ao Menu", new Vector2(0f, -50f), new Vector2(320f, 70f));
        gameOverPanel.SetActive(false);

        GameObject gameOverGo = new GameObject("GameOverUI");
        GameOverUI gameOverUI = gameOverGo.AddComponent<GameOverUI>();
        gameOverUI.gameOverPanel = gameOverPanel;
        gameOverUI.titleText = gameOverPanel.transform.Find("TituloGameOver").GetComponent<Text>();
        gameOverUI.bodyText = gameOverPanel.transform.Find("TextoGameOver").GetComponent<Text>();
        UnityEventTools.AddPersistentListener(retryBtn.onClick, gameOverUI.Retry);
        UnityEventTools.AddPersistentListener(gameOverMenuBtn.onClick, gameOverUI.GoToMenu);

        // ---------- Você Escapou ----------
        GameObject escapePanel = CreateFullscreenPanel(hud.transform, "PainelFuga", new Color(0.05f, 0.05f, 0.02f, 0.97f));
        Text escapeTitle = CreateTextAnchored(escapePanel.transform, "TituloFuga", "Você escapou!",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -140f), new Vector2(700f, 80f), 56, new Color(1f, 0.85f, 0.3f));
        Text escapeBody = CreateTextAnchored(escapePanel.transform, "TextoFuga",
            "Você descobriu a verdade sobre a família, pegou a Chave do Sótão e fugiu da casa amaldiçoada antes que O Vigia te encontrasse.",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -260f), new Vector2(700f, 120f), 22, Color.white);
        Text escapeCountdown = CreateTextAnchored(escapePanel.transform, "TextoContagem", "Voltando ao menu em 4...",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -40f), new Vector2(600f, 40f), 22, new Color(1f, 0.85f, 0.4f));
        Button escapeMenuBtn = CreateButtonCentered(escapePanel.transform, "BotaoMenuFuga", "Voltar ao Menu", new Vector2(0f, -120f), new Vector2(320f, 70f));
        escapePanel.SetActive(false);

        GameObject escapeGo = new GameObject("EscapeUI");
        EscapeUI escapeUI = escapeGo.AddComponent<EscapeUI>();
        escapeUI.escapePanel = escapePanel;
        escapeUI.titleText = escapeTitle;
        escapeUI.bodyText = escapeBody;
        escapeUI.countdownText = escapeCountdown;
        UnityEventTools.AddPersistentListener(escapeMenuBtn.onClick, escapeUI.BackToMenuNow);

        storyManager.escapePanel = escapePanel;
        storyManager.escapeTitleText = escapeTitle;
        storyManager.escapeBodyText = escapeBody;

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Game.unity");
    }

    // ================= CENA MAINMENU =================

    private static void CreateMainMenuScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        EnsureEventSystem();

        GameObject camGo = new GameObject("CameraMenu");
        Camera cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.03f, 0.03f, 0.05f);
        camGo.transform.position = new Vector3(0f, 1f, -5f);

        Canvas canvas = CreateCanvas("MenuCanvas");
        GameObject menuGo = new GameObject("MainMenuController");
        MainMenuController menu = menuGo.AddComponent<MainMenuController>();
        menu.gameSceneName = "Game";

        Text titleText = CreateTextAnchored(canvas.transform, "Titulo", "KAUE",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -140f), new Vector2(600f, 100f), 72, new Color(0.9f, 0.2f, 0.2f));
        ScaryTitle scaryTitle = titleText.gameObject.AddComponent<ScaryTitle>();
        Text subtitleText = CreateTextAnchored(canvas.transform, "Subtitulo", "A casa não te deixa sair...",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -220f), new Vector2(700f, 40f), 24, Color.white);
        scaryTitle.titleText = titleText;
        scaryTitle.subtitleText = subtitleText;

        Button playBtn = CreateButtonCentered(canvas.transform, "BotaoJogar", "Jogar", new Vector2(0f, 60f), new Vector2(320f, 70f));
        Button continueBtn = CreateButtonCentered(canvas.transform, "BotaoContinuar", "Continuar", new Vector2(0f, -30f), new Vector2(320f, 70f));
        Button settingsBtn = CreateButtonCentered(canvas.transform, "BotaoConfig", "Configurações", new Vector2(0f, -120f), new Vector2(320f, 70f));

        menu.playButton = playBtn;
        menu.continueButton = continueBtn;
        menu.settingsButton = settingsBtn;
        menu.titleText = titleText;
        menu.subtitleText = subtitleText;

        GameObject settingsPanel = CreatePanel(canvas.transform, "PainelConfig", new Color(0.05f, 0.05f, 0.07f, 0.95f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(650f, 550f));
        CreateTextAnchored(settingsPanel.transform, "TituloConfig", "CONFIGURAÇÕES",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -50f), new Vector2(500f, 50f), 28, Color.white);
        Button lowBtn = CreateButtonCentered(settingsPanel.transform, "BotaoBaixo", "Baixo", new Vector2(-180f, 120f), new Vector2(140f, 60f));
        Button medBtn = CreateButtonCentered(settingsPanel.transform, "BotaoMedio", "Médio", new Vector2(0f, 120f), new Vector2(140f, 60f));
        Button highBtn = CreateButtonCentered(settingsPanel.transform, "BotaoAlto", "Alto", new Vector2(180f, 120f), new Vector2(140f, 60f));
        Slider sensSlider = CreateSlider(settingsPanel.transform, "SliderSensibilidade", new Vector2(0f, 40f), new Vector2(350f, 24f));
        sensSlider.minValue = 0.2f; sensSlider.maxValue = 3f; sensSlider.value = 1f;
        Slider volSlider = CreateSlider(settingsPanel.transform, "SliderVolume", new Vector2(0f, -20f), new Vector2(350f, 24f));
        volSlider.minValue = 0f; volSlider.maxValue = 1f; volSlider.value = 0.8f;
        Text infoText = CreateTextAnchored(settingsPanel.transform, "TextoInfo", "",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -90f), new Vector2(550f, 100f), 20, Color.white);
        Button deleteBtn = CreateButtonCentered(settingsPanel.transform, "BotaoApagarSave", "Apagar save", new Vector2(0f, -160f), new Vector2(300f, 60f));
        Button backBtn = CreateButtonCentered(settingsPanel.transform, "BotaoVoltar", "Voltar", new Vector2(0f, -230f), new Vector2(300f, 60f));
        settingsPanel.SetActive(false);

        menu.settingsPanel = settingsPanel;
        menu.qualityLowButton = lowBtn;
        menu.qualityMediumButton = medBtn;
        menu.qualityHighButton = highBtn;
        menu.sensitivitySlider = sensSlider;
        menu.volumeSlider = volSlider;
        menu.settingsInfoText = infoText;
        menu.deleteSaveButton = deleteBtn;
        menu.backButton = backBtn;

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainMenu.unity");
    }
}
