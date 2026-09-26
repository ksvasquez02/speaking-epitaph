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

    public Mover mover;

    private PlayerInput playerInput;
    private InputAction ia_move;
    private InputAction ia_interact;
    private Vector2 inputMove;
    private bool inputInteract;

    [SerializeField]
    private MoveState _state;

    [Header("Movement")]
    [SerializeField]
    public float maxSpeed;
    public BoxCollider2D box;

    [Header("Managers")]
    [SerializeField]
    private HUDManager hudManager;

    //private Vector2 collideVel;
    [SerializeField]
    private Dictionary<Collider2D, Vector2> collideVels = new();
    private List<Interactable> nearbyInteractables = new();

    public Bounds Bounds
    {
        get
        {
            return new Bounds((Vector2)transform.position + box.offset, box.size);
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
        ia_interact = playerInput.actions.FindAction("Interact");
        _state = MoveState.Normal;
    }

    private void ReadInputs()
    {
        inputMove = ia_move.ReadValue<Vector2>();
        inputInteract = ia_interact.WasPressedThisFrame();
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
                MoveLocked();
                ControlMenu();
                break;
            default: break;
        }
    }

    private void MoveNormal()
    {
        mover.IsStopped = false;
        float curSpeed = inputMove.magnitude * maxSpeed;

        Vector2 dir = inputMove.normalized;
        Vector2 vel = dir * curSpeed;

        foreach(Vector2 collide in collideVels.Values)
        {
            Vector2 normal = GetWallNormal(vel, collide);
            vel += normal * vel.magnitude;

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
        if (inputInteract && nearbyInteractables.Count > 0)
        {
            Interactable inter = nearbyInteractables[0];
            ItemData itemData = inter.CurrentItem;
            hudManager.PopulateLore(itemData);
        }
    }

    private void ControlMenu()
    {
        // Handle player input when menus are open
        switch (hudManager.State)
        {
            case MenuState.Lore:
                if (inputInteract && !hudManager.AdvanceLore())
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
            hudManager.ShowTooltip(inter);
        }
    }
    public void OnInteractableExit(Collider2D other)
    {
        if (!other.gameObject.TryGetComponent(out Interactable inter)) return;

        if (inter != null && nearbyInteractables.Contains(inter))
        {
            nearbyInteractables.Remove(inter);
            hudManager.HideTooltip(inter);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying) return;

        Vector3 pos = transform.position;
        Vector2 dir = 0.5f * maxSpeed * inputMove;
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
