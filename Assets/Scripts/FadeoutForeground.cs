using System.Collections.Generic;
using UnityEngine;

public class FadeoutForeground : MonoBehaviour
{
    enum FadeState { None, Out, In }

    [SerializeField]
    public SpriteRenderer mainSpriteRenderer;
    [SerializeField]
    public float fadedAlpha = 0.1f;
    [SerializeField]
    public float timeToFade = 1;
    private List<SpriteRenderer> srs = new();
    private Color color;
    private FadeState fadeState = FadeState.None;
    [SerializeField]
    private float fadeTime = 0;

    private Color ColorFaded {
        get
        {
            Color fade = color;
            fade.a = fadedAlpha;
            return fade;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        srs = new List<SpriteRenderer>(GetComponentsInChildren<SpriteRenderer>());
        if (mainSpriteRenderer != null)
        {
            color = mainSpriteRenderer.color;
        }
    }

    private void LateUpdate()
    {
        if (mainSpriteRenderer == null) return;

        if (fadeState == FadeState.None) return;

        fadeTime += Time.deltaTime / timeToFade;
        fadeTime = Mathf.Clamp01(fadeTime);

        float fade = 0;
        switch (fadeState)
        {
            case FadeState.Out:
                fade = Mathf.Lerp(color.a, ColorFaded.a, fadeTime);
                break;
            case FadeState.In:
                fade = Mathf.Lerp(ColorFaded.a, color.a, fadeTime);
                break;
            default:
                break;
        }

        Color currCol = mainSpriteRenderer.color;
        currCol.a = fade;
        mainSpriteRenderer.color = currCol;

        if (fadeTime >= 1)
        {
            fadeState = FadeState.None;
            fadeTime = 0;
        }
    }

    public void FadeOut()
    {
        if (mainSpriteRenderer == null) return;
        if (fadeState == FadeState.In && fadeTime > 0)
            fadeTime = 1 - fadeTime;
        fadeState = FadeState.Out;
        //mainSpriteRenderer.color = ColorFaded;
    }

    public void FadeIn()
    {
        if (mainSpriteRenderer == null) return;
        if (fadeState == FadeState.Out && fadeTime > 0)
            fadeTime = 1 - fadeTime;
        fadeState = FadeState.In;
        //mainSpriteRenderer.color = color;
    }
}
