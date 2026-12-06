using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// FASE 2 - Arquivo 1: Mostra mensagens na tela, como
/// "Pegou a Chave do Porão" e "Preciso da Chave do Porão".
/// Coloque este script na HUD e arraste um Text para messageText.
/// Se não houver Text, a mensagem vai só para o Console (sem erro).
/// Compatível com Unity 2022.3 LTS. Não depende de nenhum outro script.
/// </summary>
public class MessageDisplay : MonoBehaviour
{
    public static MessageDisplay Instance { get; private set; }

    [Header("Texto da mensagem (UI)")]
    public Text messageText;

    [Header("Tempo na tela")]
    public float defaultDuration = 3f;

    private float timer = 0f;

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
        if (messageText != null)
        {
            messageText.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (timer <= 0f) return;

        timer -= Time.unscaledDeltaTime;
        if (timer <= 0f && messageText != null)
        {
            messageText.gameObject.SetActive(false);
        }
    }

    public void ShowMessage(string message, float duration = -1f)
    {
        Debug.Log("[KAUE] " + message);

        if (messageText == null) return;

        messageText.text = message;
        messageText.gameObject.SetActive(true);
        timer = duration > 0f ? duration : defaultDuration;
    }
}
