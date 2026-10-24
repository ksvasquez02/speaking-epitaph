using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Epitaph.UI.Dialogue
{
    [RequireComponent(typeof(TextStreamer))]
    public class UIDialoguePanel : EpitaphUIComponent
    {
        private UILorePanel loreScreen;

        [Header("Section Quote")]
        [SerializeField]
        private TextMeshProUGUI quoteSpeaker;
        [SerializeField]
        private TextMeshProUGUI quoteText;
        [Header("Section Container")]
        [SerializeField]
        private Image itemImage;
        [SerializeField]
        private GameObject choiceWrapper;
        [SerializeField]
        private GameObject choicePrefab;

        private InteractItem item;
        private Dialogue.Node current;

        private TextStreamer tStream;

        public InteractItem Item { get { return item; } }
        public DialogueLine CurentLine { get { return current.data; } }

        public void Init()
        {
            loreScreen = GetComponentInParent<UILorePanel>();

            tStream = GetComponent<TextStreamer>();
            tStream.Init(quoteText);

            GameObject firstChoice = SummonChoiceButton(0);
            firstChoice.SetActive(false);

            Debug.Log("Dialogue Panel Initialized");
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

        private void SetLine(DialogueLine line)
        {
            if (line.IsAuto)
            {
                tStream.OnLineComplete += AutoAdvance;
            }

            // Set speaker text
            quoteSpeaker.text = line.speaker;

            // Begin streaming body text
            if (!line.IsSkip)
            {
                tStream.SetText(line.text);
            }
            else
            {
                quoteText.text = line.text;
            }
            
            // Display image
            if (line.image != null)
            {
                itemImage.gameObject.SetActive(true);
                itemImage.sprite = line.image;
            }
            else
            {
                itemImage.gameObject.SetActive(false);
            }

            // Display choices
            EventSystem.current.SetSelectedGameObject(transform.parent.gameObject);
            foreach (Transform child in choiceWrapper.transform)
            {
                child.gameObject.SetActive(false);
            }
            if (line.lineEvent.GetPersistentEventCount() <= 0 && line.advance == 0)
            {
                SetChoices(line);
            }

            // Invoke event
            LineEventData eventData = new()
            {
                line = line,
                dialogue = item.entries
            };
            line.lineEvent?.Invoke(eventData);
        }

        private void SetChoices(DialogueLine line)
        {
            for (int i = 0; i < line.choices.Count; i++)
            {
                Choice choice = line.choices[i];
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
            return SummonChild(index, choicePrefab, choiceWrapper);
        }

        private void AutoAdvance(string lineText)
        {
            tStream.OnLineComplete -= AutoAdvance;
            HUDManager.current.AdvanceLore();
        }
    }
}
