using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Mover))]
[RequireComponent(typeof(PlayerInput))]
public class Player : MonoBehaviour
{
    public enum MoveState
    {
        Normal,
        Locked
    }

    private Mover mover;

    private PlayerInput playerInput;
    private InputAction ia_move;
    private InputAction ia_point;
    private InputAction ia_primary;
    private InputAction ia_interact;
    private InputAction ia_submit;
    private InputAction ia_click;

    private Vector2 inMove;
    [SerializeField]
    private Vector2 inPoint;
    [SerializeField]
    private bool inHoldPrimary;
    [SerializeField]
    private bool inPressInteract;
    [SerializeField]
    private bool inUIPressSubmit;

    [SerializeField]
    private MoveState _state;

    [Header("Movement")]
    [SerializeField]
    public float maxSpeed;
    public BoxCollider2D box;
    [SerializeField]
    public Vector2 point;
    [SerializeField]
    public bool isWalk = false;

    [Header("Managers")]
    [SerializeField]
    private HUDManager hudManager;

    [SerializeField]
    private Dictionary<Collider2D, Vector2> collideVels = new();
    private List<Interactable> nearbyInteractables = new();

    public Bounds Bounds
    {
        get
        {
            Vector2 offsetPos = (Vector2)transform.position + box.offset;
            return new Bounds(offsetPos, box.size);
        }
    }

    void Awake()
    {
        mover = GetComponent<Mover>();
        playerInput = GetComponent<PlayerInput>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ia_move = playerInput.actions.FindAction("Move");
        ia_point = playerInput.actions.FindAction("Point");
        ia_primary = playerInput.actions.FindAction("Primary");
        ia_interact = playerInput.actions.FindAction("Interact");

        ia_click = playerInput.actions.FindAction("Click");
        ia_submit = playerInput.actions.FindAction("Submit");

        _state = MoveState.Normal;
    }

    private void ReadInputs()
    {
        inMove = ia_move.ReadValue<Vector2>();
        inPoint = ia_point.ReadValue<Vector2>();
        bool inPressPrimary = ia_primary.WasPressedThisFrame();
        inHoldPrimary = ia_primary.IsPressed() && (inPressPrimary || inHoldPrimary);
        inPressInteract = ia_interact.WasPressedThisFrame();

        inUIPressSubmit = ia_submit.WasPressedThisFrame()
            || ia_click.WasPressedThisFrame()
            || ia_primary.WasPressedThisFrame();
    }

    // Update is called once per frame
    void Update()
    {
        ReadInputs();

        switch (_state)
        {
            case MoveState.Normal:
                MoveNormal();
                ControlInteract();
                break;
            case MoveState.Locked:
                inHoldPrimary = false;
                MoveLocked();
                ControlMenu();
                break;
            default: break;
        }
    }

    private void HandlePointWalk()
    {
        isWalk = isWalk || inHoldPrimary;
        if (inHoldPrimary)
        {
            float clipZero = -Camera.main.transform.position.z;
            Vector3 clipped = new Vector3(inPoint.x, inPoint.y, clipZero);
            point = Camera.main.ScreenToWorldPoint(clipped);
            hudManager.MovePointer(point, inHoldPrimary);
        }
        else if (isWalk)
        {
            hudManager.ReleasePointer();
        }
        else
        {
            hudManager.HidePointer();
        }
    }

    private void MoveNormal()
    {
        mover.IsStopped = false;

        HandlePointWalk();
        Vector2 pointDir = PointWalkDir(point);

        Vector2 dir = inMove.normalized;
        float curSpeed = inMove.sqrMagnitude * maxSpeed;

        if (isWalk && inMove.sqrMagnitude < 0.1f)
        {
            float distStep = pointDir.sqrMagnitude * maxSpeed;
            curSpeed = distStep;
            dir = pointDir;
        }
        else
        {
            isWalk = false;
        }

        Vector2 vel = dir * curSpeed;

        foreach (Vector2 collide in collideVels.Values)
        {
            Vector2 normal = GetWallNormal(vel, collide);
            vel += normal * vel.magnitude;
        }

        if (vel.sqrMagnitude < 0.1f)
        {
            vel = Vector2.zero;
            isWalk = false;
        }
        vel = Vector2.ClampMagnitude(vel, maxSpeed);

        mover.Vel = vel;
    }

    private void MoveLocked()
    {
        mover.IsStopped = true;
    }

    private void ControlInteract()
    {
        if (inPressInteract && nearbyInteractables.Count > 0)
        {
            Interactable inter = nearbyInteractables[0];
            ItemData itemData = inter.CurrentItem;
            hudManager.DisplayLore(itemData);
        }
    }

    private void ControlMenu()
    {
        bool isInteract = inUIPressSubmit || inPressInteract;
        // Handle player input when menus are open
        switch (hudManager.State)
        {
            case MenuState.Lore:
                if (isInteract && !hudManager.AdvanceLore())
                {
                    hudManager.HideMenu(MenuState.Lore);
                }
                break;
            // If no menu is open
            default:
                _state = MoveState.Normal;
                break;
        }
    }

    private Vector2 PointWalkDir(Vector2 goal)
    {
        Vector2 dir = Vector2.zero;
        Vector2 pos = transform.position;
        Vector2 diff = goal - pos;
        if (diff.sqrMagnitude > 0.5f)
            dir = Vector2.ClampMagnitude(diff, 1);
        return dir;
    }

    private Vector2 GetWallNormal(Vector2 vel, Vector2 collide)
    {
        float angle = Vector2.Angle(vel, collide);
        float cos = Mathf.Cos(Mathf.Deg2Rad * angle);
        Vector2 normal = Mathf.Abs(cos) * collide;
        return normal;
    }

    public void LockPlayer()
    {
        _state = MoveState.Locked;
        mover.IsStopped = true;
        isWalk = false;
        hudManager.HidePointer();
    }

    public void OnCollideWall(Collision2D collision)
    {
        Vector2 newCollideVel = Vector2.zero;
        foreach (ContactPoint2D contact in collision.contacts)
        {
            Vector2 normal = contact.normal;
            newCollideVel += normal;
        }
        newCollideVel.Normalize();
        collideVels[collision.collider] = newCollideVel;
    }

    public void OnCollideWallExit(Collision2D collision)
    {
        collideVels.Remove(collision.collider);
    }

    public void OnInteractableEnter(Collider2D other)
    {
        if (!other.gameObject.TryGetComponent(out Interactable inter)) return;

        if (inter != null && !nearbyInteractables.Contains(inter))
        {
            nearbyInteractables.Add(inter);
            hudManager.DisplayTooltip(inter);
        }
    }
    public void OnInteractableExit(Collider2D other)
    {
        if (!other.gameObject.TryGetComponent(out Interactable inter)) return;

        if (inter != null && nearbyInteractables.Contains(inter))
        {
            nearbyInteractables.Remove(inter);
            hudManager.RemoveTooltip(inter);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying) return;

        Vector3 pos = transform.position;
        Vector2 dir = 0.5f * maxSpeed * inMove;
        Vector3 velInput = pos + (Vector3)dir;
        Vector3 velNet = transform.position + (Vector3)mover.Vel;

        Gizmos.color = Color.green;
        Gizmos.DrawLine(pos, velInput);

        Gizmos.color = Color.red;
        foreach(Vector2 collideVel in collideVels.Values)
        {
            float angle = Vector2.Angle(dir, collideVel);
            float cos = Mathf.Cos(Mathf.Deg2Rad * angle);
            Vector2 normal = Mathf.Abs(cos) * 0.5f * maxSpeed * collideVel;
            Vector3 velNormal = pos + (Vector3)normal;
            Gizmos.DrawLine(pos, velNormal);
        }

        Gizmos.color = Color.blue;
        Gizmos.DrawLine(pos, velNet);
    }
}