using System;
using TMPro;
using UnityEngine;
using static Unity.Burst.Intrinsics.X86.Avx;

public class TextStreamer : MonoBehaviour
{
    private TextMeshProUGUI TMP;

    private string text;
    private int index = 0;
    [SerializeField]
    private float streamSpeed = 100f;
    private float streamTick;

    private float StreamTick
    {
        get { return 1f / streamSpeed; }
    }

    public void Init(TextMeshProUGUI textMeshPro)
    {
        Init(textMeshPro, streamSpeed);
    }
    public void Init(TextMeshProUGUI textMeshPro, float speed)
    {
        TMP = textMeshPro;
        streamSpeed = speed;
        streamTick = 1f / this.streamSpeed;
        index = 0;
    }

    public void SetText(string text)
    {
        this.text = text;
        index = 0;
        TMP.text = "";
        Invoke(nameof(StreamNextChar), streamTick);
    }

    private void StreamNextChar()
    {
        if (text == null) return;
        if (index >= text.Length)
        {
            index = 0;
            return;
        }

        if (text[index] == '<')
        {
            int closingIndex = text.IndexOf('>', index);
            if (closingIndex > 0) { index = closingIndex + 1; }
        }
        else if (text[index] == '\\')
        {
            if (text[index + 1] == 'n') { index++; }
        }

        string modText = text.Insert(index + 1, "<color=#ffffff00>");

        TMP.text = modText;

        index++;
        Invoke(nameof(StreamNextChar), streamTick);
    }
}