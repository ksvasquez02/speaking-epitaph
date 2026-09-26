using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HUDCommentary : MonoBehaviour
{
    [SerializeField]
    private GameObject panel;
    private TextMeshProUGUI tmpSpeaker;
    private TextMeshProUGUI tmpText;
    private Animator animator;
    private readonly Queue<DialogueEntryData> queuedEntries = new();

    [SerializeField]
    private float transitionDelay = 0.5f;
    private static readonly int animParamFade = Animator.StringToHash("Fade");
    private static readonly int animParamAll = Animator.StringToHash("AllFade");

    private string streamText;
    private int streamIndex = 0;
    [SerializeField]
    private float streamSpeed = 100f;
    private float streamTick;

    public GameObject DiaPanel { get { return panel; } }

    private void Awake()
    {
        streamTick = 1f / streamSpeed;
    }

    void Start()
    {
        if (panel != null)
        {
            TextMeshProUGUI[] tmps = panel.GetComponentsInChildren<TextMeshProUGUI>();
            tmpSpeaker = tmps[0];
            tmpText = tmps[1];
            animator = panel.GetComponent<Animator>();
            panel.SetActive(false);
        }
    }

    public void ShowDialogue(Dialoguer dia)
    {
        if (!dia.isActive) return;
        dia.isActive = false;

        foreach (DialogueEntryData entry in dia.entries)
        {
            queuedEntries.Enqueue(entry);
        }
        DialogueEntryData first = queuedEntries.Dequeue();

        panel.SetActive(true);

        SetDialogue(first);
        animator.SetBool(animParamAll, false);
    }

    public void HideDialogue()
    {
        panel.SetActive(false);
    }

    private void FadeTextOut()
    {
        animator.SetBool(animParamFade, true);
        Invoke(nameof(AdvanceDialogue), transitionDelay);
    }
    private void FadePanelOut()
    {
        HideDialogue();
        Debug.Log("HIDE");
    }

    public void AdvanceDialogue()
    {
        if (queuedEntries.Count <= 0)
        {
            animator.SetBool(animParamAll, true);
            Invoke(nameof(FadePanelOut), 1f);
            return;
        }
        DialogueEntryData next = queuedEntries.Dequeue();

        SetDialogue(next);
    }

    private void SetDialogue(DialogueEntryData data)
    {
        tmpSpeaker.text = data.title;
        tmpText.text = "";

        streamText = data.text;
        streamIndex = 0;

        animator.SetBool(animParamFade, false);
        Invoke(nameof(FadeTextOut), data.time);
    }

    private void StreamNextChar()
    {
        if (streamText == null) return;
        if (streamIndex >= streamText.Length)
        {
            streamIndex = 0;
            return;
        }

        if (streamText[streamIndex] == '<')
        {
            int closingIndex = streamText.IndexOf('>', streamIndex);
            if (closingIndex > 0) { streamIndex = closingIndex + 1; }
        }
        else if (streamText[streamIndex] == '\\')
        {
            if (streamText[streamIndex + 1] == 'n') { streamIndex++; }
        }
        string modText = streamText.Insert(streamIndex + 1, "<color=#ffffff00>");

        tmpText.text = modText;

        streamIndex++;
        Invoke(nameof(StreamNextChar), streamTick);
    }
}
