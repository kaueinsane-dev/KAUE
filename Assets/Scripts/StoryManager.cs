using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// FASE 2 - Arquivo 4: História, bilhetes e final.
/// Os 4 bilhetes contam por que a casa está amaldiçoada.
/// Objetivo na tela, que muda conforme o Kaue avança.
/// Final: pegar a Chave do Sótão e abrir a Porta do Sótão
/// mostra "Você escapou" e volta para o menu.
/// Coloque este script num GameObject vazio na cena Game, chamado StoryManager.
/// O texto dos bilhetes já vem no código. Se quiser mudar, edite o
/// array Notes no Inspector ou diretamente aqui em DefaultNotes().
/// Compatível com Unity 2022.3 LTS.
/// Depende de ObjectiveUI.cs, NoteReaderUI.cs, KeyInventory.cs e Door.cs.
/// </summary>
public class StoryManager : MonoBehaviour
{
    public static StoryManager Instance { get; private set; }

    [Serializable]
    public class NoteData
    {
        public string noteId = "bilhete_1";
        public string title = "Bilhete 1";
        [TextArea(3, 10)]
        public string body = "";
    }

    [Header("Os 4 bilhetes da história")]
    public NoteData[] notes;

    [Header("Porta da fuga")]
    public string atticDoorId = "PortaSotao";
    public string atticKeyId = "chave_sotao";

    [Header("Tela de fuga (UI)")]
    public GameObject escapePanel;
    public Text escapeTitleText;
    public Text escapeBodyText;
    public AudioClip escapeSound;
    public float escapeDelay = 4f;

    public bool IsEscaped { get; private set; }

    private HashSet<string> collectedNoteIds = new HashSet<string>();

    public int CollectedNoteCount
    {
        get { return collectedNoteIds.Count; }
    }

    public int TotalNotes
    {
        get { return notes != null ? notes.Length : 4; }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (notes == null || notes.Length == 0)
        {
            notes = DefaultNotes();
        }

        if (escapePanel != null) escapePanel.SetActive(false);
    }

    private void Start()
    {
        UpdateObjective();
    }

    private NoteData[] DefaultNotes()
    {
        return new NoteData[]
        {
            new NoteData
            {
                noteId = "bilhete_1",
                title = "Bilhete 1 - A Chegada",
                body = "Se alguém ler isto, saiba que a nossa família não desapareceu por acaso.\n\nChegámos a esta casa para recomeçar. Era bonita, barata, silenciosa demais. Na primeira noite, ouvimos passos no corredor. Não havia ninguém.\n\nA minha mulher disse que era a madeira velha. Eu quis acreditar nela."
            },
            new NoteData
            {
                noteId = "bilhete_2",
                title = "Bilhete 2 - Os Sussurros",
                body = "Já não dormimos há dias. Os sussurros vêm de dentro das paredes.\n\nAs crianças dizem que há um homem alto e escuro parado no fim do corredor, só a olhar. Quando acendemos a luz, ele some. Quando apagamos, ele está mais perto.\n\nNão deixem a lanterna apagar. Ele odeia a luz."
            },
            new NoteData
            {
                noteId = "bilhete_3",
                title = "Bilhete 3 - O Vigia",
                body = "Descobri o que ele é. Ele chama-se O Vigia.\n\nEsta casa foi construída sobre um lugar antigo, e ele ficou preso aqui. Ele não quer matar depressa. Ele quer o nosso medo. Cada noite ele tira um pouco da nossa força, até não sobrar nada.\n\nQuem olha para ele por muito tempo, ele persegue."
            },
            new NoteData
            {
                noteId = "bilhete_4",
                title = "Bilhete 4 - A Fuga",
                body = "Se ainda houver alguém vivo nesta casa, ouça bem.\n\nA única saída é pelo sótão. A chave está no quarto de cima. Não abra as outras portas. Não olhe para trás.\n\nPeguem a chave, subam, abram a porta do sótão e fujam antes que ele vos encontre.\n\nPerdoem-me. Eu não consegui."
            }
        };
    }

    public NoteData GetNote(string noteId)
    {
        if (notes == null) return null;
        foreach (NoteData note in notes)
        {
            if (note.noteId == noteId) return note;
        }
        return null;
    }

    public string GetNoteTitle(string noteId)
    {
        NoteData note = GetNote(noteId);
        return note != null ? note.title : "Bilhete";
    }

    public string GetNoteBody(string noteId)
    {
        NoteData note = GetNote(noteId);
        return note != null ? note.body : "";
    }

    public bool HasCollectedNote(string noteId)
    {
        return collectedNoteIds.Contains(noteId);
    }

    // Chamado pelo NoteInteractable quando o Kaue lê um bilhete.
    // Só conta uma vez por bilhete, mesmo que leia de novo.
    public bool OnNoteCollected(string noteId)
    {
        if (string.IsNullOrEmpty(noteId)) return false;
        if (collectedNoteIds.Contains(noteId)) return false;

        collectedNoteIds.Add(noteId);
        UpdateObjective();

        if (MessageDisplay.Instance != null)
        {
            MessageDisplay.Instance.ShowMessage("Bilhete " + collectedNoteIds.Count + "/" + TotalNotes);
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.AutoSave();
        }
        return true;
    }

    // Chamado pelo KeyPickup quando o Kaue pega uma chave.
    public void OnKeyCollected(string keyId)
    {
        if (keyId == atticKeyId)
        {
            UpdateObjective();
        }
    }

    // Chamado pela Door quando o Kaue abre uma porta.
    public void OnDoorOpened(string doorId)
    {
        if (IsEscaped) return;
        if (string.IsNullOrEmpty(doorId)) return;
        // Aceita "PortaSotao" e também "PortaSotao_Painel" (save antigo),
        // para o final não depender do nome exato do objeto.
        if (doorId == atticDoorId || doorId.Contains("Sotao"))
        {
            TriggerEscape();
        }
    }

    public bool HasAtticKey()
    {
        KeyInventory inventory = KeyInventory.Instance;
        if (inventory == null)
        {
            inventory = FindObjectOfType<KeyInventory>();
        }
        if (inventory == null) return false;
        return inventory.HasKey(atticKeyId);
    }

    // Objetivo na tela, que muda conforme o Kaue avança.
    public void UpdateObjective()
    {
        if (IsEscaped) return;

        string objective;
        if (HasAtticKey())
        {
            objective = "Abra a Porta do Sótão";
        }
        else if (CollectedNoteCount < TotalNotes)
        {
            objective = "Encontre os bilhetes da família (" + CollectedNoteCount + "/" + TotalNotes + ")";
        }
        else
        {
            objective = "Encontre a Chave do Sótão";
        }

        if (ObjectiveUI.Instance != null)
        {
            ObjectiveUI.Instance.SetObjective(objective);
        }
    }

    public List<string> GetCollectedNoteIds()
    {
        return new List<string>(collectedNoteIds);
    }

    // Chamado pelo GameManager ao carregar um save.
    public void RestoreProgress(List<string> noteIds)
    {
        collectedNoteIds.Clear();
        if (noteIds != null)
        {
            foreach (string id in noteIds)
            {
                if (!string.IsNullOrEmpty(id)) collectedNoteIds.Add(id);
            }
        }
        UpdateObjective();
    }

    // Final: "Você escapou" e volta para o menu.
    public void TriggerEscape()
    {
        if (IsEscaped) return;
        IsEscaped = true;

        if (escapeSound != null)
        {
            AudioSource.PlayClipAtPoint(escapeSound, Camera.main != null ? Camera.main.transform.position : transform.position, 0.9f);
        }

        if (HorrorAudioManager.Instance != null)
        {
            HorrorAudioManager.Instance.SetTensionTarget(0f);
        }

        // Fase 4: a tela de fuga é do EscapeUI, com contagem de 4 segundos.
        if (EscapeUI.Instance != null)
        {
            EscapeUI.Instance.ShowEscape();
            return;
        }

        // Sem EscapeUI, usa o painel antigo deste script.
        if (escapeTitleText != null) escapeTitleText.text = "Você escapou!";
        if (escapeBodyText != null)
        {
            escapeBodyText.text = "Você descobriu a verdade sobre a família, pegou a Chave do Sótão e fugiu da casa amaldiçoada antes que O Vigia te encontrasse.";
        }
        if (escapePanel != null) escapePanel.SetActive(true);

        StartCoroutine(EscapeRoutine());
    }

    private IEnumerator EscapeRoutine()
    {
        yield return new WaitForSecondsRealtime(escapeDelay);

        // Apaga o save, para a próxima partida começar do zero.
        SaveSystem.Delete();
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    // Ligue este método no botão "Voltar ao Menu" da tela de fuga.
    public void BackToMenuNow()
    {
        StopAllCoroutines();
        SaveSystem.Delete();
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
