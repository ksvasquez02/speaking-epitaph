using UnityEngine;

[RequireComponent(typeof(Animator))]
public class AnimateDouble : MonoBehaviour
{
    private Animator animator;
    private static readonly int animParamPlay = Animator.StringToHash("Play");
    private static readonly int animParamContinue = Animator.StringToHash("Continue");

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void Play()
    {
        animator.SetTrigger(animParamPlay);
    }
    public void Continue()
    {
        animator.SetTrigger(animParamContinue);
    }
    public void Stop()
    {
        animator.ResetControllerState();
    }
}
