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
        //this.text = ConvertLongPause(text);
        this.text = text;
        index = 0;
        TMP.text = "";
        CancelInvoke();
        Invoke(nameof(StreamNextChar), streamTick);
    }

    private string ConvertLongPause(string text)
    {
        string repeated = string.Join("\\.", new string[10 + 1]); // silly
        string modText = Regex.Replace(text, @"\\\|", repeated);
        return modText;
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

        float tick = StreamTick;

        if (text[index] == '<')
        {
            int closingIndex = text.IndexOf('>', index);
            if (closingIndex > 0) { index = closingIndex + 1; }
        }
        else if (text[index] == '\\')
        {
            if (text[index + 1] == 'n')
            {
                index++;
            }
            else if (text[index + 1] == '.')
            {
                index++;
                tick *= pauseShort;
            }
            else if (text[index + 1] == '|')
            {
                index++;
                tick *= pauseLong;
            }
        }

        string modText = text;

        if (index < text.Length)
        {
            string pre = modText.Substring(0, index + 1);
            string post = modText.Substring(index + 1);
            post = Regex.Replace(post, @"</?color(=[#\w\d\s""]*)?>", "");

            modText = pre + post;

            modText = modText.Insert(index + 1, "<color=#ffffff00>");
            modText = Regex.Replace(modText, @"\\[\.\|]", "");
        }

        TMP.text = modText;

        index++;
        Invoke(nameof(StreamNextChar), tick);
    }
}