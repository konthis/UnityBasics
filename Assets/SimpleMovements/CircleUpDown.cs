using UnityEngine;

public class CircleUpDown : MonoBehaviour
{
    [Header("Circle on XZ")]
    public Vector3 center = Vector3.zero;
    public float radius = 5f;
    public float angularSpeed = 1f;
    public float startAngle = 0f;

    [Header("Up down on Y")]
    public float amplitude = 1f;
    public float upDownSpeed = 2f;

    void Update()
    {
        float t = Time.time;
        float a = startAngle+angularSpeed* t;
        float x = Mathf.Cos(a)*radius;
        float z = Mathf.Sin(a)*radius;
        float y = (1f + Mathf.Sin(upDownSpeed*t))*amplitude; // sin updown movement, only positive
        transform.position = center + new Vector3(x, y, z);
    }
}