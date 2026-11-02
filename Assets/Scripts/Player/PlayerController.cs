using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class PlayerController : MonoBehaviour
{
    private PlayerInput input;

    private InputAction ia_move;
    private InputAction ia_point;
    private InputAction ia_primary;
    private InputAction ia_interact;
    private InputAction ia_submit;
    private InputAction ia_click;

    public Vector2 Move { get; private set; }
    public Vector2 Point { get; private set; }
    public bool HoldPrimary { get; private set; }
    public bool PressInteract { get; private set; }
    public bool UIPressSubmit { get; private set; }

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
        //ReadInputs();
    }

    public void ReadInputs()
    {
        Move = ia_move.ReadValue<Vector2>();
        Point = ia_point.ReadValue<Vector2>();

        bool inPressPrimary = ia_primary.WasPressedThisFrame();
        HoldPrimary = ia_primary.IsPressed() && (inPressPrimary || HoldPrimary);

        PressInteract = ia_interact.WasPressedThisFrame();

        UIPressSubmit = ia_submit.WasPressedThisFrame()
            || ia_click.WasPressedThisFrame()
            || ia_primary.WasPressedThisFrame();
    }

    public void Clear()
    {
        HoldPrimary = false;
    }
}
