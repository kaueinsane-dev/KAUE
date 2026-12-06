using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// FASE 2 - Arquivo 2 (REFEITO - VISUAL REALISTA).
/// A Criatura / Sombra. NÃO é low-poly, NÃO é quadrada, NÃO é boneco de palito.
/// 
/// Visual realista, estilo jogo de terror de celular atual:
///   - Figura alta encapuzada, com manto longo até o chão, sem pernas visíveis.
///     Ela flutua levemente, como um vulto.
///   - Ombros largos, capuz, rosto escuro com dois olhos vermelhos brilhando.
///   - Braços longos e finos, mãos escuras.
///   - Manto com material liso e levemente brilhante, como tecido molhado.
///   - Fumaça escura ao redor da base e brilho vermelho fraco no peito.
///   - Aparece e some com fade (transparência), não pisca de repente.
///   - Se você tiver um modelo 3D humanoide real (FBX do Mixamo ou da
///     Asset Store), arraste ele para o campo Creature Model: o script usa
///     o seu modelo no lugar da figura procedural, com o mesmo material
///     escuro e os mesmos olhos vermelhos.
/// 
/// Comportamento (igual ao aprovado):
///   1. Escondida: espera de 25 a 50 segundos e aparece num ponto aleatório.
///   2. Observando: fica parada olhando. Se o Kaue olhar para ela por
///      mais de 2,5 segundos, ela começa a perseguir.
///   3. Perseguindo: anda atrás do Kaue, com passos e respiração.
///      Se encostar nele (menos de 1,2 m), dá jumpscare e volta para o último save.
///   4. Some: se a lanterna apontar para ela por 1,5 segundo, ela some.
///      Também some sozinha depois de 8 segundos observando.
/// 
/// A sombra atravessa paredes de propósito: ela é um vulto, não um humano.
/// Compatível com Unity 2022.3 LTS.
/// Depende de FlashlightController.cs, GameManager.cs e JumpscareUI.cs.
/// </summary>
public class ShadowCreature : MonoBehaviour
{
    public enum CreatureState
    {
        Hidden,
        Watching,
        Chasing
    }

    [Header("Modelo real (opcional, recomendado)")]
    [Tooltip("Arraste aqui um modelo humanoide FBX (Mixamo / Asset Store). Se estiver vazio, usa a figura encapuzada procedural.")]
    public GameObject creatureModel;

    [Header("Jogador e lanterna")]
    public Transform playerTransform;
    public FlashlightController flashlight;

    [Header("Aparições - só de vez em quando")]
    public float minTimeBetweenAppearances = 25f;
    public float maxTimeBetweenAppearances = 50f;
    public float initialDelay = 20f;
    public float maxWatchTime = 8f;

    [Header("Olhar e lanterna")]
    public float stareTimeToChase = 2.5f;
    public float flashlightRepelTime = 1.5f;
    public float lookDistance = 18f;
    public float flashlightDistance = 14f;

    [Header("Perseguição")]
    public float chaseSpeed = 4.5f;
    public float jumpscareDistance = 1.2f;
    public float loseDistance = 20f;

    [Header("Pontos de aparição - corredores e quartos")]
    public Vector3[] spawnPoints;

    [Header("Sons (opcional, sem som não dá erro)")]
    public AudioClip footstepSound;
    public AudioClip breathingSound;
    public AudioClip jumpscareSound;
    public AudioClip vanishSound;
    public float footstepInterval = 0.6f;

    public CreatureState State { get; private set; }

    private GameObject visual;
    private List<Material> visualMaterials = new List<Material>();
    private Camera playerCamera;
    private AudioSource audioSource;
    private AudioSource breathingSource;

    private float hiddenTimer = 20f;
    private float lookTimer = 0f;
    private float repelTimer = 0f;
    private float watchTimer = 0f;
    private float footstepTimer = 0f;
    private float lostTimer = 0f;
    private bool isJumpscaring = false;
    private bool isVanishing = false;
    private float currentAlpha = 1f;
    private Coroutine fadeCoroutine;

    private void Awake()
    {
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            spawnPoints = new Vector3[]
            {
                new Vector3(0f, 0f, 0f),
                new Vector3(0f, 0f, -3f),
                new Vector3(0f, 0f, 3f),
                new Vector3(-6f, 0f, -2f),
                new Vector3(6f, 0f, 0f),
                new Vector3(1f, 0f, 4f),
                new Vector3(-6f, 0f, 4f),
                new Vector3(-5f, 3f, 3f),
                new Vector3(0f, 3f, 0f),
                new Vector3(0f, -3f, 0f),
                new Vector3(0f, 6f, 0f)
            };
        }

        CreateVisual();
        CreateAudioSources();

        State = CreatureState.Hidden;
        hiddenTimer = initialDelay;
        if (visual != null) visual.SetActive(false);
    }

    private void CreateAudioSources()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;

        breathingSource = gameObject.AddComponent<AudioSource>();
        breathingSource.playOnAwake = false;
        breathingSource.loop = true;
        breathingSource.clip = breathingSound;
        breathingSource.volume = 0f;
    }

    // ================= VISUAL REALISTA =================

    private Material CreateShadowMaterial()
    {
        Material mat = new Material(HouseBuilder.GetSafeShader());
        // Preto quase total, levemente azulado, liso como tecido molhado.
        mat.color = new Color(0.02f, 0.02f, 0.03f, 1f);
        mat.SetFloat("_Metallic", 0.05f);
        mat.SetFloat("_Glossiness", 0.85f);
        // Transparente, para o fade de aparecer/sumir.
        mat.SetFloat("_Mode", 3f);
        mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.SetInt("_ZWrite", 0);
        mat.DisableKeyword("_ALPHATEST_ON");
        mat.EnableKeyword("_ALPHABLEND_ON");
        mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        mat.renderQueue = 3000;
        return mat;
    }

    private Material CreateEyeMaterial()
    {
        Material mat = new Material(HouseBuilder.GetSafeShader());
        mat.color = new Color(1f, 0f, 0f, 1f);
        mat.SetColor("_EmissionColor", new Color(1f, 0.05f, 0.05f));
        mat.EnableKeyword("_EMISSION");
        mat.SetFloat("_Mode", 3f);
        mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.SetInt("_ZWrite", 0);
        mat.EnableKeyword("_ALPHABLEND_ON");
        mat.renderQueue = 3000;
        return mat;
    }

    private GameObject CreatePart(string name, PrimitiveType type, Vector3 localPos, Vector3 localScale, Material mat, Transform parent)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(parent);
        part.transform.localPosition = localPos;
        part.transform.localScale = localScale;
        part.transform.localRotation = Quaternion.identity;
        Destroy(part.GetComponent<Collider>());
        Renderer r = part.GetComponent<Renderer>();
        if (r != null)
        {
            r.material = mat;
            // Sombra suave, sem serrilhado: usa o material liso, não flat.
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            r.receiveShadows = true;
        }
        return part;
    }

    private void CreateVisual()
    {
        visual = new GameObject("Visual");
        visual.transform.SetParent(transform);
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localRotation = Quaternion.identity;

        // Se o usuário arrastou um modelo real, usa ele.
        if (creatureModel != null)
        {
            ApplyRealModel();
            return;
        }

        Material shadowMat = CreateShadowMaterial();
        Material eyeMat = CreateEyeMaterial();
        visualMaterials.Add(shadowMat);
        visualMaterials.Add(eyeMat);

        // Manto longo até o chão, sem pernas: ela flutua.
        // Parte de baixo do manto, mais larga embaixo.
        CreatePart("MantoBaixo", PrimitiveType.Capsule, new Vector3(0f, 0.7f, 0f), new Vector3(0.95f, 1.1f, 0.95f), shadowMat, visual.transform);
        CreatePart("MantoBarra", PrimitiveType.Sphere, new Vector3(0f, 0.25f, 0f), new Vector3(0.95f, 0.5f, 0.95f), shadowMat, visual.transform);
        // Tronco.
        CreatePart("Tronco", PrimitiveType.Capsule, new Vector3(0f, 1.45f, 0f), new Vector3(0.7f, 0.9f, 0.7f), shadowMat, visual.transform);
        // Ombros largos e arredondados.
        CreatePart("Ombros", PrimitiveType.Sphere, new Vector3(0f, 1.78f, 0f), new Vector3(0.85f, 0.45f, 0.55f), shadowMat, visual.transform);
        // Capuz.
        CreatePart("Capuz", PrimitiveType.Sphere, new Vector3(0f, 2.08f, 0f), new Vector3(0.52f, 0.55f, 0.52f), shadowMat, visual.transform);
        // Rosto escuro, afundado dentro do capuz.
        CreatePart("Rosto", PrimitiveType.Sphere, new Vector3(0f, 2.02f, 0.18f), new Vector3(0.36f, 0.4f, 0.3f), shadowMat, visual.transform);
        // Olhos vermelhos brilhando.
        CreatePart("OlhoE", PrimitiveType.Sphere, new Vector3(-0.11f, 2.08f, 0.32f), new Vector3(0.09f, 0.07f, 0.06f), eyeMat, visual.transform);
        CreatePart("OlhoD", PrimitiveType.Sphere, new Vector3(0.11f, 2.08f, 0.32f), new Vector3(0.09f, 0.07f, 0.06f), eyeMat, visual.transform);

        // Braços longos e finos, caídos ao lado do corpo.
        GameObject armL = CreatePart("BracoE", PrimitiveType.Capsule, new Vector3(-0.48f, 1.35f, 0f), new Vector3(0.22f, 0.95f, 0.22f), shadowMat, visual.transform);
        armL.transform.localRotation = Quaternion.Euler(0f, 0f, 12f);
        GameObject armR = CreatePart("BracoD", PrimitiveType.Capsule, new Vector3(0.48f, 1.35f, 0f), new Vector3(0.22f, 0.95f, 0.22f), shadowMat, visual.transform);
        armR.transform.localRotation = Quaternion.Euler(0f, 0f, -12f);
        // Mãos escuras.
        CreatePart("MaoE", PrimitiveType.Sphere, new Vector3(-0.58f, 0.9f, 0f), new Vector3(0.18f, 0.22f, 0.18f), shadowMat, visual.transform);
        CreatePart("MaoD", PrimitiveType.Sphere, new Vector3(0.58f, 0.9f, 0f), new Vector3(0.18f, 0.22f, 0.18f), shadowMat, visual.transform);

        CreateSmoke();
        CreateRedGlow();
    }

    private void ApplyRealModel()
    {
        // Se arrastaram um prefab (asset, não objeto da cena), instancia ele.
        if (!creatureModel.scene.IsValid())
        {
            creatureModel = Instantiate(creatureModel);
        }

        // Usa o modelo FBX do usuário, com material escuro em tudo.
        creatureModel.transform.SetParent(visual.transform);
        creatureModel.transform.localPosition = Vector3.zero;
        creatureModel.transform.localRotation = Quaternion.identity;
        creatureModel.transform.localScale = Vector3.one * 1.0f;

        Material shadowMat = CreateShadowMaterial();
        Material eyeMat = CreateEyeMaterial();
        visualMaterials.Add(shadowMat);
        visualMaterials.Add(eyeMat);

        Renderer[] renderers = creatureModel.GetComponentsInChildren<Renderer>();
        foreach (Renderer r in renderers)
        {
            // Mantém os olhos vermelhos se o modelo já tiver olhos nomeados,
            // senão pinta tudo de sombra.
            if (r.gameObject.name.ToLower().Contains("olho") || r.gameObject.name.ToLower().Contains("eye"))
            {
                r.material = eyeMat;
            }
            else
            {
                r.material = shadowMat;
            }
        }

        CreateSmoke();
        CreateRedGlow();
    }

    private void CreateSmoke()
    {
        GameObject smoke = new GameObject("Fumaca");
        smoke.transform.SetParent(visual.transform);
        smoke.transform.localPosition = new Vector3(0f, 0.3f, 0f);

        ParticleSystem ps = smoke.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startLifetime = 2.5f;
        main.startSize = 0.6f;
        main.startSpeed = 0.3f;
        main.startColor = new Color(0.08f, 0.08f, 0.1f, 0.35f);
        main.maxParticles = 40;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = ps.emission;
        emission.rateOverTime = 10f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 25f;
        shape.radius = 0.4f;

        var rendererModule = ps.GetComponent<ParticleSystemRenderer>();
        if (rendererModule != null)
        {
            rendererModule.sortingOrder = 1;
        }
        ps.Play();
    }

    private void CreateRedGlow()
    {
        GameObject glow = new GameObject("BrilhoVermelho");
        glow.transform.SetParent(visual.transform);
        glow.transform.localPosition = new Vector3(0f, 1.8f, 0.3f);
        Light light = glow.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = Color.red;
        light.intensity = 0.5f;
        light.range = 3f;
    }

    private void SetVisualAlpha(float alpha)
    {
        currentAlpha = alpha;
        foreach (Material mat in visualMaterials)
        {
            if (mat == null) continue;
            Color c = mat.color;
            c.a = alpha;
            mat.color = c;
        }
    }

    private void FadeVisual(float targetAlpha, float duration, Action onComplete)
    {
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeRoutine(targetAlpha, duration, onComplete));
    }

    private IEnumerator FadeRoutine(float targetAlpha, float duration, Action onComplete)
    {
        float startAlpha = currentAlpha;
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(startAlpha, targetAlpha, Mathf.Clamp01(t / duration));
            SetVisualAlpha(a);
            yield return null;
        }
        SetVisualAlpha(targetAlpha);
        fadeCoroutine = null;
        if (onComplete != null) onComplete.Invoke();
    }

    // ================= COMPORTAMENTO (igual ao aprovado) =================

    private void Update()
    {
        if (isJumpscaring) return;
        if (GameManager.Instance != null && GameManager.Instance.IsPaused) return;

        FindPlayerIfNeeded();
        if (playerTransform == null) return;

        if (State == CreatureState.Hidden)
        {
            hiddenTimer -= Time.deltaTime;
            if (hiddenTimer <= 0f)
            {
                Spawn();
            }
            return;
        }

        // Flutuação leve, para não parecer um boneco parado.
        if (visual != null && visual.activeSelf)
        {
            Vector3 pos = visual.transform.localPosition;
            pos.y = Mathf.Sin(Time.time * 1.5f) * 0.05f;
            visual.transform.localPosition = pos;
        }

        UpdateBreathing();

        if (State == CreatureState.Watching)
        {
            UpdateWatching();
        }
        else if (State == CreatureState.Chasing)
        {
            UpdateChasing();
        }
    }

    private void FindPlayerIfNeeded()
    {
        if (playerTransform != null && playerCamera != null && flashlight != null) return;

        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
            playerCamera = player.GetComponentInChildren<Camera>();
            if (flashlight == null)
            {
                flashlight = FindObjectOfType<FlashlightController>();
            }
        }
    }

    private void UpdateWatching()
    {
        FacePlayer();

        watchTimer -= Time.deltaTime;
        if (watchTimer <= 0f)
        {
            Vanish();
            return;
        }

        if (IsFlashlightPointingAtCreature())
        {
            repelTimer += Time.deltaTime;
            if (repelTimer >= flashlightRepelTime)
            {
                Vanish();
                return;
            }
        }
        else
        {
            repelTimer = 0f;
        }

        if (IsPlayerLookingAtCreature())
        {
            lookTimer += Time.deltaTime;
            if (lookTimer >= stareTimeToChase)
            {
                StartChasing();
            }
        }
        else
        {
            lookTimer = 0f;
        }
    }

    private void UpdateChasing()
    {
        FacePlayer();

        Vector3 target = playerTransform.position;
        target.y = transform.position.y;
        transform.position = Vector3.MoveTowards(transform.position, target, chaseSpeed * Time.deltaTime);

        footstepTimer -= Time.deltaTime;
        if (footstepTimer <= 0f)
        {
            footstepTimer = footstepInterval;
            if (audioSource != null && footstepSound != null)
            {
                audioSource.PlayOneShot(footstepSound);
            }
        }

        if (IsFlashlightPointingAtCreature())
        {
            repelTimer += Time.deltaTime;
            if (repelTimer >= flashlightRepelTime)
            {
                Vanish();
                return;
            }
        }
        else
        {
            repelTimer = 0f;
        }

        float distance = Vector3.Distance(transform.position, playerTransform.position);

        if (distance > loseDistance)
        {
            lostTimer += Time.deltaTime;
            if (lostTimer > 5f)
            {
                Vanish();
                return;
            }
        }
        else
        {
            lostTimer = 0f;
        }

        if (distance <= jumpscareDistance)
        {
            TriggerJumpscare();
        }
    }

    private void FacePlayer()
    {
        Vector3 direction = playerTransform.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    private void UpdateBreathing()
    {
        if (breathingSource == null || breathingSound == null) return;

        float distance = Vector3.Distance(transform.position, playerTransform.position);
        float volume = Mathf.Clamp01(1f - distance / 15f) * 0.6f;

        if (volume > 0.02f)
        {
            if (!breathingSource.isPlaying) breathingSource.Play();
            breathingSource.volume = volume;
        }
        else
        {
            breathingSource.volume = 0f;
            if (breathingSource.isPlaying) breathingSource.Stop();
        }
    }

    private bool IsPlayerLookingAtCreature()
    {
        if (playerCamera == null) return false;

        Vector3 target = transform.position + Vector3.up * 1.6f;
        Vector3 toCreature = target - playerCamera.transform.position;
        float distance = toCreature.magnitude;
        if (distance > lookDistance) return false;

        float dot = Vector3.Dot(playerCamera.transform.forward, toCreature.normalized);
        if (dot < 0.85f) return false;

        RaycastHit hit;
        if (Physics.Raycast(playerCamera.transform.position, toCreature.normalized, out hit, distance))
        {
            if (hit.collider == null) return true;
            Transform hitRoot = hit.collider.transform;
            while (hitRoot != null)
            {
                if (hitRoot == transform) return true;
                hitRoot = hitRoot.parent;
            }
            return false;
        }
        return true;
    }

    private bool IsFlashlightPointingAtCreature()
    {
        if (flashlight == null || !flashlight.IsOn) return false;
        if (playerCamera == null) return false;

        Vector3 target = transform.position + Vector3.up * 1.6f;
        Vector3 toCreature = target - playerCamera.transform.position;
        float distance = toCreature.magnitude;
        if (distance > flashlightDistance) return false;

        float dot = Vector3.Dot(playerCamera.transform.forward, toCreature.normalized);
        if (dot < 0.8f) return false;

        return true;
    }

    private void Spawn()
    {
        Vector3 bestPoint = spawnPoints[0];
        float bestDistance = -1f;
        for (int i = 0; i < 10; i++)
        {
            Vector3 candidate = spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)];
            float distance = Vector3.Distance(candidate, playerTransform.position);
            if (distance > bestDistance)
            {
                bestDistance = distance;
                bestPoint = candidate;
            }
            if (distance >= 8f) break;
        }

        transform.position = bestPoint;
        transform.rotation = Quaternion.identity;

        State = CreatureState.Watching;
        lookTimer = 0f;
        repelTimer = 0f;
        watchTimer = maxWatchTime;
        isVanishing = false;

        if (visual != null)
        {
            visual.SetActive(true);
            SetVisualAlpha(0f);
            FadeVisual(1f, 0.8f, null);
        }

        // Música fica mais tensa quando ela aparece.
        if (HorrorAudioManager.Instance != null)
        {
            HorrorAudioManager.Instance.SetTensionTarget(0.6f);
        }
    }

    private void StartChasing()
    {
        State = CreatureState.Chasing;
        lookTimer = 0f;
        repelTimer = 0f;
        footstepTimer = 0f;

        // Música no máximo quando ela persegue.
        if (HorrorAudioManager.Instance != null)
        {
            HorrorAudioManager.Instance.SetTensionTarget(1f);
        }
    }

    public void Vanish()
    {
        if (isVanishing) return;
        isVanishing = true;

        State = CreatureState.Hidden;
        hiddenTimer = UnityEngine.Random.Range(minTimeBetweenAppearances, maxTimeBetweenAppearances);
        lookTimer = 0f;
        repelTimer = 0f;

        // Música volta a ficar baixa quando ela some.
        if (HorrorAudioManager.Instance != null)
        {
            HorrorAudioManager.Instance.SetTensionTarget(0.2f);
        }

        if (breathingSource != null && breathingSource.isPlaying) breathingSource.Stop();
        if (audioSource != null && vanishSound != null) audioSource.PlayOneShot(vanishSound);

        if (visual != null)
        {
            FadeVisual(0f, 0.5f, () =>
            {
                if (visual != null) visual.SetActive(false);
                isVanishing = false;
            });
        }
        else
        {
            isVanishing = false;
        }
    }

    public void ResetCreature()
    {
        isJumpscaring = false;
        isVanishing = false;
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = null;

        State = CreatureState.Hidden;
        hiddenTimer = UnityEngine.Random.Range(minTimeBetweenAppearances, maxTimeBetweenAppearances);
        lookTimer = 0f;
        repelTimer = 0f;

        if (breathingSource != null && breathingSource.isPlaying) breathingSource.Stop();
        if (visual != null) visual.SetActive(false);
        SetVisualAlpha(1f);

        if (HorrorAudioManager.Instance != null)
        {
            HorrorAudioManager.Instance.SetTensionTarget(0.2f);
        }
    }

    private void TriggerJumpscare()
    {
        if (isJumpscaring) return;
        isJumpscaring = true;

        if (breathingSource != null && breathingSource.isPlaying) breathingSource.Stop();

        JumpscareUI jumpscareUI = JumpscareUI.Instance;
        if (jumpscareUI == null)
        {
            jumpscareUI = FindObjectOfType<JumpscareUI>();
        }

        if (jumpscareUI != null)
        {
            jumpscareUI.ShowJumpscare(jumpscareSound, () =>
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.LoadGame();
                }
                ResetCreature();
            });
        }
        else
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoadGame();
            }
            ResetCreature();
        }
    }
}
