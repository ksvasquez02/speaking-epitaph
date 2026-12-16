using Epitaph.DialogueSystem;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextStreamer))]
public class HUDCommentary : MonoBehaviour
{
    private TextStreamer tStream;
    private Animator animator;

    [SerializeField]
    private GameObject panel;
    [SerializeField]
    private TextMeshProUGUI quoteSpeaker;
    [SerializeField]
    private TextMeshProUGUI quoteText;
    private Commentary currentCommentary;
    private readonly Queue<CommentaryEntry> queuedEntries = new();

    [SerializeField]
    private float transitionDelay = 0.5f;
    private static readonly int animParamFade = Animator.StringToHash("Fade");
    private static readonly int animParamAllFade = Animator.StringToHash("AllFade");

    public GameObject DiaPanel { get { return panel; } }

    void Start()
    {
        if (panel != null)
        {
            animator = panel.GetComponent<Animator>();
            panel.SetActive(false);
        }

        tStream = GetComponent<TextStreamer>();
        tStream.Init(quoteText);

        Debug.Log("Commentary Panel Initialized");
    }

    public void ShowDialogue(Commentary comm)
    {
        if (!comm.isActive) return;
        comm.isActive = false;

        foreach (CommentaryEntry entry in comm.entries)
        {
            queuedEntries.Enqueue(entry);
        }
        CommentaryEntry first = queuedEntries.Dequeue();
        currentCommentary = comm;

        panel.SetActive(true);

        SetLine(first);
        animator.SetBool(animParamAllFade, false);
    }

    public void AdvanceDialogue()
    {
        if (queuedEntries.Count <= 0)
        {
            animator.SetBool(animParamAllFade, true);
            Invoke(nameof(FadePanelOut), 1f);
            return;
        }
        CommentaryEntry next = queuedEntries.Dequeue();

        SetLine(next);
    }

    private void SetLine(CommentaryEntry data)
    {
        quoteSpeaker.text = data.title;
        quoteText.text = "";

        tStream.SetText(data.text);

        animator.SetBool(animParamFade, false);
        Invoke(nameof(FadeTextOut), data.time);
    }

    public void HideDialogue()
    {
        panel.SetActive(false);
        if (currentCommentary != null)
        {
            LineEventData data = new();
            currentCommentary.exitEvent?.Invoke(data);
        }
        currentCommentary = null;
    }

    private void FadeTextOut()
    {
        animator.SetBool(animParamFade, true);
        Invoke(nameof(AdvanceDialogue), transitionDelay);
    }

    private void FadePanelOut()
    {
        HideDialogue();
        Debug.Log("Commentary panel hidden.");
    }
}
