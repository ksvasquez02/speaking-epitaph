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

    private InteractItem curentItem;
    private Queue<DialogueLine> queuedLore;

    private TextStreamer tStream;

    public GameObject Panel { get { return panel; } }
    public InteractItem CurrentItem { get { return curentItem; } }

    void Awake()
    {
        if (panel == null) panel = gameObject;

        panel.SetActive(false);

        tStream = GetComponent<TextStreamer>();
        tStream.Init(loreText);
    }


    public bool PopulateLore(InteractItem item)
    {
        if (item.entries == null || item.entries.Length <= 0) return false;
        curentItem = item;
        queuedLore = new Queue<DialogueLine>(item.entries.Lines);
        DialogueLine first = queuedLore.Dequeue();

        loreSpeaker.text = item.name;
        SetLore(first);
        return true;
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

        if (entry.image != null)
        {
            itemImage.gameObject.SetActive(true);
            itemImage.sprite = entry.image;
        } else
        {
            itemImage.gameObject.SetActive(false);
        }

        foreach (Transform child in choiceWrapper.transform)
        {
            child.gameObject.SetActive(false);
        }

        if (entry.type == Dialogue.Type.Choice)
        {
            for (int i = 0; i < entry.choices.Count; i++)
            {
                DialogueChoice choice = entry.choices[i];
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
