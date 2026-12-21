using UnityEngine;

public class HUDPositioner : MonoBehaviour
{
    public Transform reference;
    public Vector2 offset = Vector2.zero;

    // Update is called once per frame
    void LateUpdate()
    {
        if (reference == null) return;
        Vector2 worldPos = reference.position + (Vector3)offset;
        Vector2 screenPos = Camera.main.WorldToScreenPoint(worldPos);
        transform.position = screenPos;
    }
}
