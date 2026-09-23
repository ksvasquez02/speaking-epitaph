using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

[RequireComponent(typeof(Mover))]
public class Player : MonoBehaviour
{
    public Mover mover;

    public float maxSpeed;

    private Vector2 moveInput;

    private InputAction ia_move;

    public BoxCollider2D box;

    private Vector2 collideVel;

    public Bounds Bounds { get { return new Bounds((Vector2)transform.position + box.offset, box.size); } }

    void Awake()
    {
        mover = GetComponent<Mover>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ia_move = InputSystem.actions.FindAction("Move");
    }

    // Update is called once per frame
    void Update()
    {
        moveInput = ia_move.ReadValue<Vector2>();
        float curSpeed = moveInput.magnitude * maxSpeed;

        Vector2 dir = moveInput.normalized;
        Vector2 vel = dir * curSpeed;

        Vector2 normal = GetWallNormal(vel);
        vel += normal * curSpeed;

        vel = Vector2.ClampMagnitude(vel, maxSpeed);

        mover.Vel = vel;
    }

    private Vector2 GetWallNormal(Vector2 vel)
    {
        Vector2 collide = collideVel;
        float angle = Vector2.Angle(vel, collide);
        float cos = Mathf.Cos(Mathf.Deg2Rad * angle);
        Vector2 normal = Mathf.Abs(cos) * collide;
        return normal;
    }

    public void OnCollideWall(Collision2D collision)
    {
        collideVel = Vector2.zero;
        foreach (ContactPoint2D contact in collision.contacts)
        {
            Vector2 normal = contact.normal;

            Vector2 point = contact.point + mover.Vel * Time.deltaTime;
            Vector2 closest = contact.otherCollider.ClosestPoint(point);
            float distance = Vector2.Distance(closest, point);

            collideVel += normal;
        }
        collideVel.Normalize();
    }

    public void OnCollideWallExit(Collision2D collision)
    {
        collideVel = Vector2.zero;
    }

    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying) return;

        Vector3 pos = transform.position;
        Vector2 dir = 0.5f * maxSpeed * moveInput;
        Vector3 velInput = pos + (Vector3)dir;
        Vector3 velNet = transform.position + (Vector3)mover.Vel;

        Gizmos.color = Color.green;
        Gizmos.DrawLine(pos, velInput);

        Gizmos.color = Color.red;
        float angle = Vector2.Angle(dir, collideVel);
        float cos = Mathf.Cos(Mathf.Deg2Rad * angle);
        Vector2 normal = Mathf.Abs(cos) * 0.5f * maxSpeed * collideVel;
        Vector3 velNormal = pos + (Vector3)normal;
        Gizmos.DrawLine(pos, velNormal);

        Gizmos.color = Color.blue;
        Gizmos.DrawLine(pos, velNet);
    }
}
