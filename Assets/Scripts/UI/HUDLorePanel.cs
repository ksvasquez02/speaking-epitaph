using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Epitaph.UI.Dialogue;

[RequireComponent(typeof(TextStreamer))]
public class HUDLorePanel : MonoBehaviour {
    [SerializeField]
    private GameObject panel;

    private TextMeshProUGUI loreSpeaker;
    private TextMeshProUGUI loreText;
    private Image itemImage;
    private Queue<DialogueLine> queuedLore;

    private TextStreamer tStream;

    public GameObject Panel {  get { return panel; } }

    void Awake()
    {
        if (panel == null) panel = gameObject;

        Transform lorePanelDialogue = panel.transform.GetChild(0);
        Transform lorePanelImageCon = panel.transform.GetChild(1);
        loreSpeaker = lorePanelDialogue.GetChild(0).GetComponent<TextMeshProUGUI>();
        loreText = lorePanelDialogue.GetChild(1).GetComponent<TextMeshProUGUI>();
        itemImage = lorePanelImageCon.GetComponentInChildren<Image>();
        panel.SetActive(false);

        tStream = GetComponent<TextStreamer>();
        tStream.Init(loreText);
    }


    public void PopulateLore(ItemData item)
    {
        if (item.entries == null || item.entries.Length <= 0) return;
        queuedLore = new Queue<DialogueLine>(item.entries.Lines);
        DialogueLine first = queuedLore.Dequeue();

        loreSpeaker.text = item.name;
        SetLore(first);
    }

    public bool AdvanceLore()
    {
        if (queuedLore.Count <= 0) return false;
        DialogueLine next = queuedLore.Dequeue();
        SetLore(next);
        return true;
    }

    private void SetLore(DialogueLine entry)
    {
        tStream.SetText(entry.text);
        loreSpeaker.text = entry.speaker;
        if (entry.Image != null)
        {
            itemImage.gameObject.SetActive(true);
            itemImage.sprite = entry.Image;
        } else
        {
            itemImage.gameObject.SetActive(false);
        }
    }
}
