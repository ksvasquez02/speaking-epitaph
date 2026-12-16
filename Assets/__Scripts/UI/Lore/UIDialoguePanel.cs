using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Epitaph.DialogueSystem;

namespace Epitaph.UI
{
    [RequireComponent(typeof(TextStreamer))]
    public class UIDialoguePanel : UIComponent
    {
        private UILoreScreen loreScreen;
        private TextStreamer tStream;

        [Header("Section Quote")]
        [SerializeField]
        private TextMeshProUGUI quoteSpeaker;
        [SerializeField]
        private TextMeshProUGUI quoteText;
        [SerializeField]
        private GameObject quoteArrow;

        [Header("Section Container")]
        [SerializeField]
        private GameObject sectContainer;
        [SerializeField]
        private Image itemImage;
        [SerializeField]
        private GameObject choiceWrapper;
        [SerializeField]
        private GameObject choicePrefab;

        private Dialogue dialogue;

        public void Init()
        {
            loreScreen = GetComponentInParent<UILoreScreen>();

            tStream = GetComponent<TextStreamer>();
            tStream.Init(quoteText);

            GameObject firstChoice = SummonChoiceButton(0);
            firstChoice.SetActive(false);

            Debug.Log("Dialogue Panel Initialized");
        }

        public void SetupDialogue(InteractItem item)
        {
            quoteSpeaker.text = item.name;
            dialogue = item.Entries;
            SetLine(dialogue.First.data);
        }

        public void SetLine(DialogueLine line)
        {
            quoteArrow.SetActive(false);

            if (line.IsAuto)
                tStream.OnLineComplete += AutoAdvance;
            else
                tStream.OnLineComplete += ShowAdvanceArrow;

            // Set speaker text
            quoteSpeaker.text = line.speaker;

            // Begin streaming body text
            if (!line.IsSkip) tStream.SetText(line.text);
            else quoteText.text = line.text;

            // Display additional visuals
            SetContainer(line);
        }

        private void SetContainer(DialogueLine line)
        {
            bool shouldDisplayContainer = false;

            // Display image
            if (line.image != null)
            {
                itemImage.gameObject.SetActive(true);
                itemImage.sprite = line.image;
                shouldDisplayContainer = true;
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
                PopulateChoices(line);
                shouldDisplayContainer = line.choices.Count > 0;
            }

            sectContainer.SetActive(shouldDisplayContainer);
        }

        private void PopulateChoices(DialogueLine line)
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
            UIManager.current.AdvanceLore();
        }
        
        private void ShowAdvanceArrow(string text)
        {
            quoteArrow.SetActive(true);
        }
    }
}
