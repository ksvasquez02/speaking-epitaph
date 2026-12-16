using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

public class TextStreamer : MonoBehaviour
{
    private TextMeshProUGUI TMP;

    private string text;
    private int index = 0;

    [SerializeField]
    private float streamSpeed = 100f;
    private float streamTick;

    [SerializeField]
    private float pauseShort = 2;
    [SerializeField]
    private float pauseLong = 20;

    private float StreamTick
    {
        get { return 1f / streamSpeed; }
    }

    public delegate void LineCompleteEvent(string text);
    public event LineCompleteEvent OnLineComplete;

    public void Init(TextMeshProUGUI textMeshPro)
    {
        Init(textMeshPro, streamSpeed);
    }
    public void Init(TextMeshProUGUI textMeshPro, float speed)
    {
        TMP = textMeshPro;
        streamSpeed = speed;
        streamTick = 1f / streamSpeed;
        index = 0;
    }

    public void SetText(string text)
    {
        this.text = text;
        index = 0;
        TMP.text = "";
        CancelInvoke();
        Invoke(nameof(StreamNextChar), streamTick);
    }

    private void StreamNextChar()
    {
        if (text == null) return;
        if (index >= text.Length)
        {
            index = 0;
            OnLineComplete?.Invoke(text);
            return;
        }

        float nextTick = StreamTick;

        if (text[index] == '<')
        {
            while (index < text.Length && text[index] == '<')
            {
                int closingIndex = text.IndexOf('>', index);
                if (closingIndex < 0) break;
                index = closingIndex + 1;
            }
        }
        if (index >= text.Length)
        {
            StreamNextChar();
            return;
        }

        if (text[index] == '\\')
        {
            if (text[index + 1] == 'n')
            {
                index++;
            }
            else if (text[index + 1] == '.')
            {
                index++;
                nextTick *= pauseShort;
            }
            else if (text[index + 1] == '|')
            {
                index++;
                nextTick *= pauseLong;
            }
        }

        string modText = text;

        if (index < text.Length)
        {
            modText = ScrubColorTags(text);
        }
        modText = CleanText(modText);

        TMP.text = modText;

        index++;
        Invoke(nameof(StreamNextChar), nextTick);
    }

    private string ScrubColorTags(string text)
    {
        string pre = text.Substring(0, index + 1);
        string post = text.Substring(index + 1);
        post = Regex.Replace(post, @"</?color(=[#\w\d\s""]*)?>", "");
        text = pre + post;

       return text.Insert(index + 1, "<color=#ffffff00>");
    }

    private string CleanText(string text)
    {
        return Regex.Replace(text, @"\\[\.\|]", "");
    }

    public string GetCleanText()
    {
        return CleanText(text);
    }

    public void FastFinishText()
    {
        if (IsInvoking())
        {
            CancelInvoke();
        }

        TMP.text = GetCleanText();
        index = 0;
        OnLineComplete?.Invoke(text);
    }

}