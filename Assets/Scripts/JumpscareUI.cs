using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// FASE 2 - Arquivo 2: Tela de jumpscare.
/// Quando a sombra encosta no Kaue, mostra uma tela cheia
/// (imagem vermelha/preta) com som alto por 1,5 segundo,
/// depois esconde e volta para o último save.
/// Coloque este script na HUD e arraste um painel de tela cheia
/// para jumpscarePanel, com uma Image vermelha dentro.
/// Se não houver painel, o jogo volta para o último save sem mostrar a tela.
/// Compatível com Unity 2022.3 LTS. Não depende de nenhum outro script.
/// </summary>
public class JumpscareUI : MonoBehaviour
{
    public static JumpscareUI Instance { get; private set; }

    [Header("Painel de tela cheia")]
    public GameObject jumpscarePanel;
    public Image jumpscareImage;

    [Header("Som e duração")]
    public AudioClip defaultJumpscareSound;
    public float jumpscareDuration = 1.5f;

    private AudioSource audioSource;
    private bool isShowing = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        audioSource.playOnAwake = false;
    }

    private void Start()
    {
        if (jumpscarePanel != null) jumpscarePanel.SetActive(false);
    }

    // Chamado pela ShadowCreature. O som pode vir da criatura ou usar o padrão.
    public void ShowJumpscare(AudioClip sound, Action onComplete)
    {
        if (isShowing) return;
        StartCoroutine(ShowRoutine(sound, onComplete));
    }

    public void ShowJumpscare(Action onComplete)
    {
        ShowJumpscare(defaultJumpscareSound, onComplete);
    }

    private IEnumerator ShowRoutine(AudioClip sound, Action onComplete)
    {
        isShowing = true;

        // Tela tremendo forte no jumpscare.
        CameraShake shake = CameraShake.Instance;
        if (shake == null)
        {
            shake = FindObjectOfType<CameraShake>();
        }
        if (shake != null)
        {
            shake.Shake(1f, jumpscareDuration);
        }

        if (jumpscarePanel != null) jumpscarePanel.SetActive(true);
        if (jumpscareImage != null)
        {
            jumpscareImage.color = Color.red;
        }

        AudioClip clipToPlay = sound != null ? sound : defaultJumpscareSound;
        if (audioSource != null && clipToPlay != null)
        {
            audioSource.PlayOneShot(clipToPlay);
        }

        yield return new WaitForSecondsRealtime(jumpscareDuration);

        if (jumpscarePanel != null) jumpscarePanel.SetActive(false);
        isShowing = false;

        // Fase 4: depois do jumpscare, mostra a tela de Game Over.
        // O botão Tentar de Novo chama o onComplete (volta para o último save).
        // Sem GameOverUI, volta direto para o último save, como antes.
        if (GameOverUI.Instance != null)
        {
            GameOverUI.Instance.ShowGameOver(onComplete);
        }
        else if (onComplete != null)
        {
            onComplete.Invoke();
        }
    }
}
