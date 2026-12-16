using System.Collections.Generic;
using UnityEngine;

public class FadeoutForeground : MonoBehaviour
{
    enum FadeState { None = 0, Out = 1, In = -1 }
    private List<SpriteRenderer> srs = new();
    private List<float> baseAlphas = new();

    [SerializeField]
    public SpriteRenderer mainSpriteRenderer;
    [SerializeField]
    public float alpha = 0.1f;
    [SerializeField]
    public float fadeOutTime = 1;
    [SerializeField]
    public float fadeInTime = 1;

    private float baseAlpha;
    private float fadeValue = 0;
    private int fadeSign = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        srs = new List<SpriteRenderer>(GetComponentsInChildren<SpriteRenderer>());
        if (mainSpriteRenderer == null && srs.Count > 0)
        {
            mainSpriteRenderer = srs[0];
        }
        foreach (SpriteRenderer sr in srs)
        {
            baseAlphas.Add(sr.color.a);
        }

        if (mainSpriteRenderer != null)
        {
            baseAlpha = mainSpriteRenderer.color.a;
        }
    }

    private void LateUpdate()
    {
        if (mainSpriteRenderer == null) return;
        if (fadeSign == 0) return;

        float signTime = fadeSign > 0 ? fadeOutTime : fadeInTime;
        fadeValue += Time.deltaTime / signTime * fadeSign;
        fadeValue = Mathf.Clamp01(fadeValue);

        float currAlpha = Mathf.Lerp(baseAlpha, alpha, fadeValue);

        Color currCol = mainSpriteRenderer.color;
        currCol.a = currAlpha;
        mainSpriteRenderer.color = currCol;

        if (fadeValue >= 1 || fadeValue <= 0)
        {
            fadeSign = (int)FadeState.None;
        }
    }

    public void FadeOut()
    {
        if (mainSpriteRenderer == null) return;
        fadeSign = (int)FadeState.Out;
    }

    public void FadeIn()
    {
        if (mainSpriteRenderer == null) return;
        fadeSign = (int)FadeState.In;
    }
}
