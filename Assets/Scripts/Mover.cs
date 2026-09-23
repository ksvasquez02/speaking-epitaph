using UnityEngine;

public class Mover : MonoBehaviour
{
    public Vector2 Dir = Vector2.zero;
    public float Speed = 1;

    public bool IsStopped = false;

    public Vector2 Vel
    {
        get {  return Speed * Dir; }
        set
        {
            Dir = value.normalized;
            Speed = value.magnitude;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (IsStopped) { return; }

        Vector2 pos = transform.position;
        pos += Time.deltaTime * Vel;

        transform.position = new Vector3(pos.x, pos.y, transform.position.z);
    }
}
