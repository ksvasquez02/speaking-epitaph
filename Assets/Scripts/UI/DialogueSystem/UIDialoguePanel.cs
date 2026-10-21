using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Epitaph.UI.Dialogue
{
    [RequireComponent(typeof(TextStreamer))]
    public class UIDialoguePanel : MonoBehaviour
    {
        [SerializeField]
        private GameObject panel;

        [SerializeField]
        private TextMeshProUGUI quoteSpeaker;
        [SerializeField]
        private TextMeshProUGUI quoteText;
        [SerializeField]
        private Image itemImage;
        [SerializeField]
        private GameObject choiceWrapper;
        [SerializeField]
        private GameObject choicePrefab;

        private InteractItem item;
        private Dialogue.Node current;
        //private Queue<DialogueLine> queuedLore;

        private TextStreamer tStream;

        public GameObject Panel { get { return panel; } }
        public InteractItem Item { get { return item; } }
        public DialogueLine CurentLine { get { return current.data; } }

        void Awake()
        {
            if (panel == null) panel = gameObject;

            panel.SetActive(false);

            tStream = GetComponent<TextStreamer>();
            tStream.Init(quoteText);

            if (choiceWrapper)
            {
                GameObject firstChoice = SummonChoiceButton(0);
                firstChoice.SetActive(false);
            }
        }

        public bool PopulateDialogue(InteractItem item)
        {
            if (item.entries == null || item.entries.Count <= 0) return false;
            this.item = item;

            quoteSpeaker.text = item.name;

            current = item.entries.First;

            SetLine(CurentLine);
            return true;
        }

        public bool AdvanceDialogue(int index)
        {
            if (current == null || current.children.Count <= 0) return false;

            current = current.Next(index);

            SetLine(CurentLine);
            return true;
        }
        public bool AdvanceDialogue()
        {
            if (current != null && current.children.Count > 1)
            {
                Debug.Log("A choice must be made!");
                return true; // A choice must be made
            }

            return AdvanceDialogue(0);
        }

        private void SetLine(DialogueLine entry)
        {
            tStream.SetText(entry.text);
            quoteSpeaker.text = entry.speaker;

            if (entry.image != null)
            {
                itemImage.gameObject.SetActive(true);
                itemImage.sprite = entry.image;
            }
            else
            {
                itemImage.gameObject.SetActive(false);
            }

            foreach (Transform child in choiceWrapper.transform)
            {
                child.gameObject.SetActive(false);
            }

            SetChoices(entry);

            LineEventData eventData = new()
            {
                line = entry,
                dialogue = item.entries
            };
            entry.lineEvent?.Invoke(eventData);
        }

        private void SetChoices(DialogueLine entry)
        {
            foreach (Transform child in choiceWrapper.transform)
            {
                child.gameObject.SetActive(false);
            }

            if (entry.choices.Count == 0)
            {
                EventSystem.current.SetSelectedGameObject(gameObject);
            }

            for (int i = 0; i < entry.choices.Count; i++)
            {
                Choice choice = entry.choices[i];
                GameObject choiceGO = SummonChoiceButton(i);

                if (i == 0)
                {
                    Button choiceBtn = choiceGO.GetComponent<Button>();
                    choiceBtn.Select();
                }

                UIDialogueChoice choiceData = choiceGO.GetComponent<UIDialogueChoice>();
                choiceData.choiceId = i;

                TextMeshProUGUI choiceText = choiceGO.GetComponentInChildren<TextMeshProUGUI>();
                choiceText.text = choice.text;

                choiceGO.SetActive(true);
            }
        }

        private GameObject SummonChoiceButton(int index)
        {
            GameObject choiceGO;
            if (index < choiceWrapper.transform.childCount)
            {
                choiceGO = choiceWrapper.transform.GetChild(index).gameObject;
            }
            else
            {
                choiceGO = Instantiate(choicePrefab, choiceWrapper.transform);
            }
            return choiceGO;
        }
    }
}
