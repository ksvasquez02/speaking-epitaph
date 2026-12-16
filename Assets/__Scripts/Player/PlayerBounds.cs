using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class PlayerBounds : MonoBehaviour
{
    private BoxCollider2D box;

    private readonly Dictionary<Collider2D, Vector2> collideVels = new();

    public Dictionary<Collider2D, Vector2> Vels {  get { return collideVels; } }

    public Bounds Bounds
    {
        get
        {
            Vector2 offsetPos = (Vector2)transform.position + box.offset;
            return new Bounds(offsetPos, box.size);
        }
    }

    public delegate void InteractableEvent(Interactable inter);
    public InteractableEvent OnInteractableEnter;
    public InteractableEvent OnInteractableExit;

    public delegate void CommentaryEvent(Commentary comm);
    public CommentaryEvent OnCommentaryEnter;

    private void Awake()
    {
        box = GetComponent<BoxCollider2D>();
    }

    #region Walls
    public Vector2 ApplyNormals(Vector2 vel)
    {
        foreach (Vector2 collide in collideVels.Values)
        {
            Vector2 normal = GetWallNormal(vel, collide);
            vel += normal * vel.magnitude;
        }
        return vel;
    }

    private Vector2 GetWallNormal(Vector2 vel, Vector2 collide)
    {
        float angle = Vector2.Angle(vel, collide);
        float cos = Mathf.Cos(Mathf.Deg2Rad * angle);
        Vector2 normal = Mathf.Abs(cos) * collide;
        return normal;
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
    #endregion

    #region Collision Events
    private void OnCollisionEnter2D(Collision2D collision)
    {
        OnCollideWall(collision);
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        OnCollideWallExit(collision);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Interactable"))
        {
            Interactable inter = other.gameObject.GetComponentInParent<Interactable>();
            if (inter == null) return;
            OnInteractableEnter.Invoke(inter);
        }

        else if (other.gameObject.CompareTag("Commentary"))
        {
            if (!other.gameObject.TryGetComponent(out Commentary comm)) return;
            OnCommentaryEnter.Invoke(comm);
        }

        else if (other.gameObject.CompareTag("Foreground"))
        {
            if (!other.gameObject.TryGetComponent(out FadeoutForeground fadeout)) return;
            fadeout.FadeOut();
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Interactable"))
        {
            Interactable inter = other.gameObject.GetComponentInParent<Interactable>();
            if (inter == null) return;
            OnInteractableExit.Invoke(inter);
        }

        else if (other.gameObject.CompareTag("Foreground"))
        {
            if (!other.gameObject.TryGetComponent(out FadeoutForeground fadeout)) return;
            fadeout.FadeIn();
        }
    }
    #endregion
}
