using UnityEngine;

public class UpDown: MonoBehaviour
{
    public float speed = 1f;
    public float up = 10f;
    public float down = 5f;

    void Update()
    {
        // premade func
        Vector3 p = transform.position;
        p.y = down + Mathf.PingPong(Time.time*speed, up-down);
        transform.position = p;
    }
}