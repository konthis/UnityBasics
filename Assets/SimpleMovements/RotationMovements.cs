using UnityEngine;

public class RotationMovements : MonoBehaviour
{
    public Vector3 axis = Vector3.up;
    public bool clockwise = false;
    public float angularSpeed = 100f;

    void Update()
    {
        float dir = clockwise ? -1f : 1f;
        Vector3 c = transform.parent.position; //center is pos of parent 
        transform.RotateAround(c, axis, dir * angularSpeed * Time.deltaTime);
    }
}