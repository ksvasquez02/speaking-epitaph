using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(TextStreamer))]
public class HUDLorePanel : MonoBehaviour {
    [SerializeField]
    private GameObject panel;

    private TextMeshProUGUI loreSpeaker;
    private TextMeshProUGUI loreText;
    private Image itemImage;
    private Queue<LoreEntryData> queuedLore;

    private TextStreamer tStream;

    public GameObject Panel {  get { return panel; } }

    void Start()
    {
        if (panel != null)
        {
            Transform lorePanelDialogue = panel.transform.GetChild(0);
            Transform lorePanelImageCon = panel.transform.GetChild(1);
            loreSpeaker = lorePanelDialogue.GetChild(0).GetComponent<TextMeshProUGUI>();
            loreText = lorePanelDialogue.GetChild(1).GetComponent<TextMeshProUGUI>();
            itemImage = lorePanelImageCon.GetComponentInChildren<Image>();
            panel.SetActive(false);
        }
        tStream = GetComponent<TextStreamer>();
        tStream.Init(loreText);
    }


    public void PopulateLore(ItemData item)
    {
        if (item.entries == null || item.entries.Length <= 0) return;
        queuedLore = new Queue<LoreEntryData>(item.entries);
        LoreEntryData first = queuedLore.Dequeue();

        loreSpeaker.text = item.name;
        SetLore(first);
    }

    public bool AdvanceLore()
    {
        if (queuedLore.Count <= 0) return false;
        LoreEntryData next = queuedLore.Dequeue();
        SetLore(next);
        return true;
    }

    private void SetLore(LoreEntryData entry)
    {
        tStream.SetText(entry.text);
        itemImage.sprite = entry.image;
    }
}
