using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private PlayerInput playerInput;

    private InputAction ia_move;
    private InputAction ia_point;
    private InputAction ia_primary;
    private InputAction ia_interact;
    private InputAction ia_submit;
    private InputAction ia_click;

    public Vector2 Move { get; set; }
    public Vector2 Point { get; set; }
    public bool HoldPrimary { get; set; }
    public bool PressInteract { get; set; }
    public bool UIPressSubmit { get; set; }

    private void Update()
    {
        ReadInputs();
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
}
