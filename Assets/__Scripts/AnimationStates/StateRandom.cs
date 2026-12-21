using UnityEngine;

public class StateRandom : StateBaseSingle
{
    public string intParam;

    [SerializeField]
    private int rangeMin = 1;
    [SerializeField]
    private int rangeMax = 2;

    [SerializeField]
    private bool resetOnExit = true;
    [SerializeField]
    private int startValue = 0;


    override protected void EnterSingle(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        int randomValue;
        if (rangeMin >= rangeMax)
        {
            randomValue = Mathf.Max(rangeMin, rangeMax);
        }
        else
        {
            randomValue = Random.Range(rangeMin, rangeMax + 1);
        }
        animator.SetInteger(intParam, randomValue);
    }

    protected override void ExitSingle(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (resetOnExit) animator.SetInteger(intParam, startValue);
    }
}
