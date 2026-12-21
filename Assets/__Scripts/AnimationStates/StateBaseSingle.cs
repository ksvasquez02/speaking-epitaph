using UnityEngine;

public abstract class StateBaseSingle : StateMachineBehaviour
{
    [SerializeField]
    private int firstRunLayer = -1;
    [SerializeField]
    protected bool isActive = false;

    public delegate void EnterEvent(Animator animator, AnimatorStateInfo stateInfo, int layerIndex);

    virtual protected void EnterSingle(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    { }
    virtual protected void UpdateSingle(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    { }
    virtual protected void ExitSingle(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    { }

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (firstRunLayer == -1 || firstRunLayer == layerIndex)
        {
            firstRunLayer = layerIndex;
            isActive = true;

            EnterSingle(animator, stateInfo, layerIndex);
        }

        base.OnStateEnter(animator, stateInfo, layerIndex);
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (isActive || firstRunLayer == layerIndex)
        {
            UpdateSingle(animator, stateInfo, layerIndex);
        }

        base.OnStateUpdate(animator, stateInfo, layerIndex);
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (firstRunLayer == layerIndex)
        {
            ExitSingle(animator, stateInfo, layerIndex);
        }
        firstRunLayer = -1;
        base.OnStateExit(animator, stateInfo, layerIndex);
    }
}
