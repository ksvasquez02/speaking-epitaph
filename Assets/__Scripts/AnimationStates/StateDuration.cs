using UnityEngine;

// Sets off a trigger param after a set or random amount of time
public class StateDuration : StateBaseSingle
{
    public string triggerParam;

    [SerializeField]
    private float timeMin = 1;
    [SerializeField]
    private float timeMax = 2;

    [SerializeField]
    private float randomTime;

    [SerializeField]
    private float _timer = 0;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override protected void EnterSingle(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (timeMin >= timeMax)
        {
            randomTime = Mathf.Max(timeMin, timeMax);
        }
        else
        {
            randomTime = Random.Range(timeMin, timeMax);
        }
        _timer = randomTime;
        animator.ResetTrigger(triggerParam);
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override protected void UpdateSingle(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (_timer <= 0) return;

        _timer = Mathf.Max(_timer - Time.deltaTime, 0);

        if (_timer <= 0)
        {
            animator.SetTrigger(triggerParam);
        }
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    //override protected void Exit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{

    //}
}
