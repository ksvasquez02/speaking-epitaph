using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
[RequireComponent(typeof(Mover))]
[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(PlayerController))]
[RequireComponent(typeof(PlayerInventory))]

public class Player : MonoBehaviour
{
    public enum MoveState { Normal, Locked }

    private Mover mover;
    private PlayerInput input;
    private PlayerBounds bounds;
    private PlayerController ctrl;
    private PlayerInventory inventory;

    [SerializeField]
    private MoveState _state;

    [Header("Movement")]
    [SerializeField]
    private float maxSpeed;
    private Vector2 walkPoint;
    private bool isWalking = false;

    [Header("Managers")]
    [SerializeField]
    private UIManager hud;

    private readonly List<Interactable> nearbyInteractables = new();

    public Bounds Bounds { get { return bounds.Bounds; } }
    public PlayerInventory Inventory { get { return inventory; } }

    void Awake()
    {
        mover = GetComponent<Mover>();
        input = GetComponent<PlayerInput>();
        ctrl = GetComponent<PlayerController>();
        inventory = GetComponent<PlayerInventory>();
        bounds = GetComponentInChildren<PlayerBounds>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _state = MoveState.Normal;

        bounds.OnInteractableEnter += OnInteractableEnter;
        bounds.OnInteractableExit += OnInteractableExit;
        bounds.OnCommentaryEnter += OnCommentaryEnter;
    }

    // Update is called once per frame
    void Update()
    {
        ctrl.ReadInputs();

        switch (_state)
        {
            case MoveState.Normal:
                MoveNormal();
                ControlInteract();
                break;
            case MoveState.Locked:
                ctrl.Clear();
                MoveLocked();
                ControlMenu();
                break;
            default: break;
        }
    }

    private void MoveNormal()
    {
        mover.IsStopped = false;
        UpdateWalkPoint();

        // Calculate velocity from inputs
        Vector2 vel = CaculateVel();
        // Apply collision normals
        vel = bounds.ApplyNormals(vel);

        // Clamp min and max velocity
        if (vel.sqrMagnitude < 0.1f)
        {
            vel = Vector2.zero;
            isWalking = false;
        }
        vel = Vector2.ClampMagnitude(vel, maxSpeed);

        // Apply velocity
        mover.Vel = vel;
    }

    private void MoveLocked()
    {
        mover.IsStopped = true;
    }

    private void UpdateWalkPoint()
    {
        isWalking = isWalking || ctrl.HoldPrimary;
        if (ctrl.HoldPrimary)
        {
            float clipZero = -Camera.main.transform.position.z;
            Vector3 clipped = new(ctrl.Point.x, ctrl.Point.y, clipZero);
            walkPoint = Camera.main.ScreenToWorldPoint(clipped);
            hud.MovePointer(walkPoint, ctrl.HoldPrimary);
        }
        else if (isWalking)
        {
            hud.ReleasePointer();
        }
        else
        {
            hud.HidePointer();
        }
    }

    private Vector2 CaculateVel()
    {
        // Walk-to-Point Method
        if (isWalking && ctrl.Move.sqrMagnitude < 0.1f)
        {
            Vector2 pointDir = GetClampedDirection(walkPoint);
            float step = pointDir.sqrMagnitude * maxSpeed;
            return pointDir * step;
        }
        isWalking = false;

        // Controller Method
        Vector2 ctrlDir = ctrl.Move.normalized;
        float curSpeed = ctrl.Move.sqrMagnitude * maxSpeed;
        return ctrlDir * curSpeed;
    }

    private Vector2 GetClampedDirection(Vector2 goal)
    {
        Vector2 dir = Vector2.zero;
        Vector2 pos = transform.position;
        Vector2 diff = goal - pos;
        if (diff.sqrMagnitude > 0.5f)
            dir = Vector2.ClampMagnitude(diff, 1);
        return dir;
    }

    private void ControlInteract()
    {
        bool isClick = ctrl.Primary.release && ctrl.Hovered != null;
        if (nearbyInteractables.Count > 0)
        {
            int index = -1;

            if (ctrl.PressInteract)
                index = 0;
            else if (isClick)
            {
                Debug.Log("Click!");
                index = nearbyInteractables.IndexOf(ctrl.Hovered);
            }

            if (index >= 0)
            {
                Interactable inter = nearbyInteractables[index];
                InteractItem itemData = inter.CurrentItem;
                hud.DisplayLore(itemData);
                inter.State++;
            }
        }
    }

    private void ControlMenu()
    {
        // Handle player input when menus are open
        switch (hud.State)
        {
            case MenuState.Lore:
                break;
            default:
                _state = MoveState.Normal;
                break;
        }
    }

    public void LockPlayer()
    {
        _state = MoveState.Locked;
        mover.IsStopped = true;
        isWalking = false;
        hud.HidePointer();
    }

    public void OnInteractableEnter(Interactable inter)
    {
        if (nearbyInteractables.Contains(inter)) return;
        nearbyInteractables.Add(inter);
        hud.DisplayTooltip(inter);
    }

    public void OnInteractableExit(Interactable inter)
    {
        if (!nearbyInteractables.Contains(inter)) return;
        nearbyInteractables.Remove(inter);
        hud.RemoveTooltip(inter);
    }
    public void OnCommentaryEnter(Commentary comm)
    {
        if (_state == MoveState.Normal)
        {
            hud.ShowCommentary(comm);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying) return;

        Vector3 pos = transform.position;
        Vector2 dir = 0.5f * maxSpeed * ctrl.Move;
        Vector3 velInput = pos + (Vector3)dir;
        Vector3 velNet = transform.position + (Vector3)mover.Vel;

        Gizmos.color = Color.green;
        Gizmos.DrawLine(pos, velInput);

        Gizmos.color = Color.red;
        foreach(Vector2 collideVel in bounds.Vels.Values)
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