using System.Collections.Generic;
using UnityEditor.PackageManager.UI;
using UnityEngine;

public class Parallax : MonoBehaviour
{
    public Vector2 panelSize = Vector2.one;
    private Vector2 startPos = Vector2.zero;
    public Vector2 referencePos = Vector2.zero;
    public Vector2 parallaxFactor = Vector2.zero;
    public Vector2 parallaxBounds = Vector2.zero;

    private Bounds BoundingBox
    {
        get
        {
            return new Bounds(startPos, parallaxBounds);
        }
    }
    private Transform camTrans;

    void Start()
    {
        startPos.x = transform.position.x;
        startPos.y = transform.position.y;
        camTrans = Camera.main.transform;
    }

    void LateUpdate()
    {
        Vector2 camOffsetPos = (Vector2)camTrans.position - referencePos;
        float distX = camOffsetPos.x * parallaxFactor.x;
        float distY = camOffsetPos.y * parallaxFactor.y;

        Vector3 newPosition = new(startPos.x + distX, startPos.y + distY, transform.position.z);

        Bounds bounds = BoundingBox;
        Vector2 boundsInMin = (Vector2)bounds.min + panelSize * 0.5f;
        Vector2 boundsInMax = (Vector2)bounds.max - panelSize * 0.5f;

        newPosition.x = Mathf.Clamp(newPosition.x, boundsInMin.x, boundsInMax.x);
        newPosition.y = Mathf.Clamp(newPosition.y, boundsInMin.y, boundsInMax.y);

        transform.position = newPosition;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.hotPink;
        Vector3 sPos = transform.position;
        if (Application.isPlaying) sPos = startPos;
        Vector3 sizeBounds = parallaxBounds;
        Gizmos.DrawWireCube(sPos, sizeBounds);

        Gizmos.color = Color.cyan;
        Vector3 tPos = transform.position;
        Vector3 size = panelSize;
        Gizmos.DrawWireCube(tPos, size);

    }
}
