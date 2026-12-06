using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// FASE 4 - Final: Título assustador do menu inicial.
/// Coloque este script no Text do título, na cena MainMenu.
/// O título "KAUE" fica vermelho sangue, grande, e pisca de vez
/// em quando, como uma luz falhando. O subtítulo fica em cinza.
/// Compatível com Unity 2022.3 LTS. Não depende de nenhum outro script.
/// </summary>
public class ScaryTitle : MonoBehaviour
{
    [Header("Título")]
    public Text titleText;
    public string title = "KAUE";
    public int titleFontSize = 96;
    public Color titleColor = new Color(0.8f, 0.05f, 0.05f);

    [Header("Subtítulo")]
    public Text subtitleText;
    public string subtitle = "A casa não te deixa sair...";

    [Header("Piscar")]
    public float minFlickerInterval = 2f;
    public float maxFlickerInterval = 6f;
    public float flickerDuration = 0.25f;

    private float flickerTimer = 3f;
    private float flickerTimeLeft = 0f;

    private void Awake()
    {
        if (titleText == null) titleText = GetComponent<Text>();
    }

    private void Start()
    {
        if (titleText != null)
        {
            titleText.text = title;
            titleText.color = titleColor;
            titleText.fontSize = titleFontSize;
        }
        if (subtitleText != null)
        {
            subtitleText.text = subtitle;
            subtitleText.color = new Color(0.7f, 0.7f, 0.7f);
        }
    }

    private void Update()
    {
        if (titleText == null) return;

        flickerTimer -= Time.deltaTime;
        if (flickerTimer <= 0f && flickerTimeLeft <= 0f)
        {
            flickerTimeLeft = flickerDuration;
            flickerTimer = Random.Range(minFlickerInterval, maxFlickerInterval);
        }

        if (flickerTimeLeft > 0f)
        {
            flickerTimeLeft -= Time.deltaTime;
            // Pisca: some e volta rápido, de forma aleatória.
            titleText.enabled = Random.value > 0.4f;
        }
        else
        {
            titleText.enabled = true;
        }
    }
}
