using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// FASE 2 - Arquivo 4: Bilhete para ler.
/// Quando o Kaue pega o bilhete, o texto aparece na tela para ler,
/// em tela cheia, com o jogo pausado.
/// O texto vem do StoryManager, pelo noteId. Se não houver StoryManager,
/// usa o noteTitle e o noteText deste script.
/// O bilhete só conta uma vez para o objetivo, mesmo que leia de novo.
/// Compatível com Unity 2022.3 LTS.
/// Depende de StoryManager.cs e NoteReaderUI.cs.
/// </summary>
public class NoteInteractable : MonoBehaviour, IInteractable
{
    [Header("Conteúdo do bilhete")]
    public string noteId = "bilhete_1";
    public string noteTitle = "Bilhete";
    [TextArea(3, 10)]
    public string noteText = "Escreva aqui o texto do bilhete...";

    [Header("Painel de leitura antigo (opcional, se não usar NoteReaderUI)")]
    public GameObject notePanel;
    public Text titleText;
    public Text bodyText;

    public bool IsReading { get; private set; }
    public bool IsCollected { get; private set; }

    public string InteractionPrompt
    {
        get { return IsReading ? "Fechar bilhete" : "Ler bilhete"; }
    }

    public void Interact()
    {
        if (IsReading)
        {
            CloseNote();
        }
        else
        {
            ShowNote();
        }
    }

    public void ShowNote()
    {
        string title = noteTitle;
        string body = noteText;

        // O texto oficial vem do StoryManager, pelo ID do bilhete.
        if (StoryManager.Instance != null)
        {
            string id = string.IsNullOrEmpty(noteId) ? gameObject.name : noteId;
            title = StoryManager.Instance.GetNoteTitle(id);
            body = StoryManager.Instance.GetNoteBody(id);
            StoryManager.Instance.OnNoteCollected(id);
            IsCollected = true;
        }
        else if (NoteReaderUI.Instance == null && string.IsNullOrEmpty(body))
        {
            body = noteText;
        }

        IsReading = true;

        // Registra qual foi o último bilhete lido e salva automaticamente.
        if (GameManager.Instance != null)
        {
            string id = string.IsNullOrEmpty(noteId) ? gameObject.name : noteId;
            GameManager.Instance.SetLastNoteRead(id, title);
            GameManager.Instance.AutoSave();
        }

        // Tela de leitura nova, em tela cheia. Passa este bilhete como
        // origem, para o Fechar avisar de volta e limpar o IsReading.
        if (NoteReaderUI.Instance != null)
        {
            NoteReaderUI.Instance.ShowNote(title, body, this);
            return;
        }

        // Sem NoteReaderUI, usa o painel antigo deste script.
        if (titleText != null) titleText.text = title;
        if (bodyText != null) bodyText.text = body;
        if (notePanel != null) notePanel.SetActive(true);

        if (GameManager.Instance != null)
        {
            string id = string.IsNullOrEmpty(noteId) ? gameObject.name : noteId;
            GameManager.Instance.SetLastNoteRead(id, title);
            GameManager.Instance.AutoSave();
        }
    }

    // Chamado pelo NoteReaderUI quando o bilhete é fechado pelo botão Fechar.
    // Só limpa o estado, sem chamar CloseNote de novo (senão daria loop).
    public void OnReaderClosed()
    {
        IsReading = false;
    }

    // Ligue este método no botão Fechar do painel antigo, se não usar NoteReaderUI.
    public void CloseNote()
    {
        if (NoteReaderUI.Instance != null && NoteReaderUI.Instance.IsReading)
        {
            NoteReaderUI.Instance.CloseNote();
            return;
        }

        IsReading = false;
        if (notePanel != null) notePanel.SetActive(false);

        if (GameManager.Instance != null)
        {
            string id = string.IsNullOrEmpty(noteId) ? gameObject.name : noteId;
            GameManager.Instance.SetLastNoteRead(id, noteTitle);
            GameManager.Instance.AutoSave();
        }
    }

    // Usado pelo GameManager ao carregar um save: bilhetes já lidos
    // não contam de novo para o objetivo, mas podem ser lidos de novo.
    public void SetCollected(bool collected)
    {
        IsCollected = collected;
    }
}
