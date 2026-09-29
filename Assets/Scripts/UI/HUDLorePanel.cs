using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Epitaph.UI.Dialogue;

[RequireComponent(typeof(TextStreamer))]
public class HUDLorePanel : MonoBehaviour {
    [SerializeField]
    private GameObject panel;

    [SerializeField]
    private TextMeshProUGUI loreSpeaker;
    [SerializeField]
    private TextMeshProUGUI loreText;
    [SerializeField]
    private Image itemImage;
    [SerializeField]
    private GameObject choiceWrapper;
    [SerializeField]
    private GameObject choicePrefab;

    private Queue<IDialogueLine> queuedLore;

    private TextStreamer tStream;

    public GameObject Panel {  get { return panel; } }

    void Awake()
    {
        if (panel == null) panel = gameObject;

        panel.SetActive(false);

        tStream = GetComponent<TextStreamer>();
        tStream.Init(loreText);
    }


    public void PopulateLore(ItemData item)
    {
        if (item.entries == null || item.entries.Length <= 0) return;
        queuedLore = new Queue<IDialogueLine>(item.entries.Lines);
        IDialogueLine first = queuedLore.Dequeue();

        loreSpeaker.text = item.name;
        SetLore(first);
    }

    public bool AdvanceLore()
    {
        if (queuedLore.Count <= 0) return false;
        IDialogueLine next = queuedLore.Dequeue();
        SetLore(next);
        return true;
    }

    private void SetLore(IDialogueLine entry)
    {
        tStream.SetText(entry.Text);
        loreSpeaker.text = entry.Speaker;

        if (entry.Image != null)
        {
            itemImage.gameObject.SetActive(true);
            itemImage.sprite = entry.Image;
        } else
        {
            itemImage.gameObject.SetActive(false);
        }

        foreach (Transform child in choiceWrapper.transform)
        {
            child.gameObject.SetActive(false);
        }

        if (entry is DialogueChoiceLine choiceLine)
        {
            for (int i = 0; i < choiceLine.choices.Count; i++)
            {
                DialogueChoice choice = choiceLine.choices[i];
                GameObject child;
                if (i < choiceWrapper.transform.childCount)
                {
                    child = choiceWrapper.transform.GetChild(i).gameObject;
                }
                else
                {
                    child = Instantiate(choicePrefab);
                    child.transform.SetParent(transform);
                }
                TextMeshProUGUI choiceText = child.GetComponent<TextMeshProUGUI>();
                choiceText.text = choice.text;
                child.SetActive(true);
            }
        }
    }
}
