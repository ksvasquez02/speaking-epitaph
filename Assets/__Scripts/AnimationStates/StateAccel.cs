using UnityEngine;

public class StateAccel : StateBaseSingle
{
    public string floatParam;
    
    [SerializeField]
    private float speed = 1;
    [SerializeField]
    private float endValue = 1;

    [SerializeField]
    private bool resetOnEnter = false;
    [SerializeField]
    private float startValue = 0;

    protected override void EnterSingle(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (resetOnEnter) animator.SetFloat(floatParam, startValue);
    }

    protected override void UpdateSingle(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        float value = animator.GetFloat(floatParam);
        value += speed * Time.deltaTime;

        if (Mathf.Sign(speed) * (value - endValue) >= 0)
        {
            value = endValue;
            isActive = false;
        }

        animator.SetFloat(floatParam, value);
    }
}
