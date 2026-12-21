using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerAnimation : MonoBehaviour
{
    public Player player;

    [SerializeField]
    private Animator mainAnimator;

    [SerializeField]
    private List<Animator> riderAnimators;

    [Header("Animator Parameters")]
    [SerializeField]
    private string animBoolIsFacing = "FacingLeft";
    [SerializeField]
    private string animBoolIsMoving = "IsMoving";

    private void Awake()
    {
        if (player == null)
            player = GetComponentInParent<Player>();
        mainAnimator = GetComponent<Animator>();
        riderAnimators = new List<Animator>(GetComponentsInChildren<Animator>());
    }

    private void Start()
    {
        if (player == null)
        {
            Debug.LogError("PlayerAnimation requires a parent Player!");
            return;
        }

        player.OnWalk += OnPlayerWalk;
    }

    private void OnPlayerWalk(bool isWalking, Vector2 dir)
    {
        mainAnimator.SetBool(animBoolIsMoving, isWalking);
        foreach (Animator animator in riderAnimators)
        {
            SetFacingFromDir(animator, dir);
        }

    }

    public void SetFacingFromDir(Animator animator, Vector2 dir)
    {
        if (dir.x == 0) return; // Preserve state if input is minimal
        bool facingLeft = dir.x < 0;
        animator.SetBool(animBoolIsFacing, facingLeft);
    }
}
