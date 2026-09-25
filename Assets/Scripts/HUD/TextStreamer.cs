using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

public class TextStreamer : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI tmpSpeaker;
    private TextMeshProUGUI tmpText;
    private Animator animator;


    [SerializeField]
    private float transitionDelay = 0.5f;
    private static readonly int animParamFade = Animator.StringToHash("Fade");
    private static readonly int animParamAll = Animator.StringToHash("AllFade");


    private string streamText;
    private int streamIndex = 0;
    [SerializeField]
    private float streamSpeed = 100f;
    private float streamTick;

    private float StreamTick
    {
        get { return 1f / streamSpeed; }
    }

    private void Awake()
    {
        streamTick = 1f / streamSpeed;
    }

    private void SetDialogue(DialogueEntryData data)
    {
        tmpSpeaker.text = data.title;
        tmpText.text = "";

        streamText = data.text;
        streamIndex = 0;

        animator.SetBool(animParamFade, false);
        //Invoke(nameof(FadeTextOut), data.time);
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
        Invoke(nameof(StreamNextChar), StreamTick);
    }
}