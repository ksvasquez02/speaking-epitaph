using System.Drawing;
using UnityEngine;

public class PlayerBounds : MonoBehaviour
{
    private Player player;

    private void Awake()
    {
        player = GetComponentInParent<Player>();
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        player.OnCollideWall(collision);
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        player.OnCollideWallExit(collision);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Interactable"))
        {
            player.OnInteractableEnter(other);
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Interactable"))
        {
            player.OnInteractableExit(other);
        }
    }
}
