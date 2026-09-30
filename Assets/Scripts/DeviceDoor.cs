using UnityEngine;

[RequireComponent(typeof(Mover))]
public class DeviceDoor : MonoBehaviour
{
    private Mover mover;

    private Vector2 startPos;

    [SerializeField]
    private bool isActivated = false;
    [SerializeField]
    private float distance = 1f;

    private void Awake()
    {
        mover = GetComponent<Mover>();
        mover.IsStopped = true;
        startPos = transform.position;
    }

    private void Update()
    {
        if (!isActivated) return;

        Vector2 pos = transform.position;
        Vector2 diff = pos - startPos;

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

    public void OnActivate(InteractItem interact)
    {
        isActivated = true;
        Debug.Log("Opening Door");
    }
}
