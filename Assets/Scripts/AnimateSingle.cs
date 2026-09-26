using UnityEngine;

[RequireComponent(typeof(Animator))]
public class AnimateSingle : MonoBehaviour
{
    private Animator animator;
    private static readonly int animParamPlay = Animator.StringToHash("Play");

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void Play()
    {
        animator.SetTrigger(animParamPlay);
    }
}
