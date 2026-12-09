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
    private List<int> pauseIndices = new();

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

    //private void CleanTextPauses(string text)
    //{
    //    MatchCollection matches = Regex.Matches(text, @"\\\.");
    //    foreach(Match m in matches)
    //    {
            
    //    }
    //}

    private void StreamNextChar()
    {
        if (text == null) return;
        if (index >= text.Length)
        {
            index = 0;
            OnLineComplete?.Invoke(text);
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

        string modText = (index >= text.Length) ? text : text.Insert(index + 1, "<color=#ffffff00>");

        TMP.text = modText;

        index++;
        Invoke(nameof(StreamNextChar), streamTick);
    }
}