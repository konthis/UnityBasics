using UnityEngine;

public class Seek:MonoBehaviour
{
    public Transform target;
    public float maxSpeed = 3f;
    public float maxAcceleration = 5f;

    Vector3 vel;

    void Update()
    {
        if (target==null) {return;}
        float dt = Time.deltaTime;
        if (dt<=0f) {return;} // avoid /0
        Vector3 d = target.position - transform.position;
        Vector3 acc = d.normalized * maxAcceleration;

        transform.position += vel * dt;
        vel+= acc*dt;
        // freno
        if(vel.magnitude>maxSpeed){vel = vel.normalized*maxSpeed;}
        
        if (vel.sqrMagnitude > 0.0001f){// look forward == look at ur vel dir
            transform.rotation = Quaternion.LookRotation(vel);
        }
    }
}