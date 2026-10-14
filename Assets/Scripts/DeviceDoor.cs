using Epitaph.UI.Dialogue;
using UnityEngine;

[RequireComponent(typeof(Mover))]
public class DeviceDoor : MonoBehaviour
{
    private Mover mover;
    private Vector2 startPos;
    private Vector2 endPos;
    private Vector2 dir;
    private int progressSign = 0;

    [SerializeField]
    private bool isActivated = false;
    [SerializeField]
    private float distance = 1f;
    [SerializeField]
    private bool canReverse = false;

    private void Awake()
    {
        mover = GetComponent<Mover>();
        mover.IsStopped = true;
        startPos = transform.position;
        endPos = startPos + mover.Dir * distance;
        dir = mover.Dir;
    }

    private void Update()
    {
        if (!isActivated) return;
        
        Vector2 origin = startPos;
        if (canReverse && progressSign < 0)
        {
            origin = endPos;
        }
        mover.Dir = dir * progressSign;

        Vector2 pos = transform.position;
        Vector2 diff = pos - origin;

        if (diff.sqrMagnitude >= distance * distance)
        {
            mover.IsStopped = true;
            isActivated = false;
        }
        else
        {
            mover.IsStopped = false;
        }
    }

    public void OnActivate(LineEventData eventData)
    {
        isActivated = true;
        if (canReverse)
        {
            if (progressSign > 0)
            {
                progressSign = -1;
            }
            else
            {
                progressSign = +1;
            }
        }
    }
}
