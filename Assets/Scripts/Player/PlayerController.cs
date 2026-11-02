using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class PlayerController : MonoBehaviour
{
    public struct InButton
    {
        public bool press;
        public bool hold;
        public bool release;
    }

    private PlayerInput input;

    private InputAction ia_move;
    private InputAction ia_point;
    private InputAction ia_primary;
    private InputAction ia_interact;
    private InputAction ia_submit;
    private InputAction ia_click;

    private InButton inbPrimary = new();

    public LayerMask interactLayer;
    [SerializeField]
    private Collider2D hovered = null;

    public Vector2 Move { get; private set; }
    public Vector2 Point { get; private set; }
    public bool PressPrimary { get; private set; }
    public bool HoldPrimary { get; private set; }
    public bool PressInteract { get; private set; }
    public bool UIPressSubmit { get; private set; }
    public InButton Primary { get { return inbPrimary; } }
    public Interactable Hovered
    {
        get
        {
            if (IsParentInteractable(hovered, out Interactable inter))
            {
                return inter;
            }
            return null;
        }
    }

    public delegate void HoverInteractEvent(Interactable inter);
    public HoverInteractEvent OnHoverInteractableEnter;
    public HoverInteractEvent OnHoverInteractableExit;

    void Awake()
    {
        input = GetComponent<PlayerInput>();

        ia_move = input.actions.FindAction("Move");
        ia_point = input.actions.FindAction("Point");
        ia_primary = input.actions.FindAction("Primary");
        ia_interact = input.actions.FindAction("Interact");

        ia_click = input.actions.FindAction("Click");
        ia_submit = input.actions.FindAction("Submit");
    }

    private void Update()
    {
        HoverPointer();
    }

    public void ReadInputs()
    {
        Move = ia_move.ReadValue<Vector2>();
        Point = ia_point.ReadValue<Vector2>();

        PressPrimary = ia_primary.WasPressedThisFrame();
        HoldPrimary = ia_primary.IsPressed() && (PressPrimary || HoldPrimary);

        inbPrimary.press = PressPrimary;
        inbPrimary.hold = HoldPrimary;
        inbPrimary.release = ia_primary.WasReleasedThisFrame();

        PressInteract = ia_interact.WasPressedThisFrame();

        UIPressSubmit = ia_submit.WasPressedThisFrame()
            || ia_click.WasPressedThisFrame()
            || ia_primary.WasPressedThisFrame();
    }

    public void Clear()
    {
        HoldPrimary = false;
    }

    private void HoverPointer()
    {
        Vector2 worldPoint = Camera.main.ScreenToWorldPoint(Point);
        RaycastHit2D hit = Physics2D.Raycast(worldPoint, Vector2.zero, 0, interactLayer);

        Collider2D newHover = hit.collider;
        if (newHover == hovered) return;

        if (IsParentInteractable(hovered, out Interactable oldInter))
        {
            //Debug.Log($"Interactable unhovered! {oldInter.gameObject.name}");
            OnHoverInteractableExit?.Invoke(oldInter);
        }

        if (IsParentInteractable(newHover, out Interactable inter))
        {
            //Debug.Log($"New interactable hovered! {inter.gameObject.name}");
            OnHoverInteractableEnter?.Invoke(inter);
            hovered = newHover;
        }
        else
        {
            hovered = null;
        }
    }

    private bool IsParentInteractable(Collider2D child, out Interactable interactable)
    {
        interactable = null;
        if (child == null) return false;
        if (child.transform.parent == null) return false;
        return child.transform.parent.TryGetComponent(out interactable);
    }
}
