using UnityEngine;


public class PartA4 : MonoBehaviour
{
    class Particle
    {
        public Vector2 pos, vel;
    }

    [Header("Particle")]
    public float partRadius = 0.25f;
    public float mass = 1f;


    GameObject targetObj;
    Particle target;
    [Header("Target")]
    public float targetRad = 0.1f;
    public float slowRad = 1.0f;
    
    GameObject arriveObj;
    Particle arrivePart;
    [Header("Arrive Particle")]
    public float maxSpeed = 1.5f;
    public float maxAcceleration = 10f;

    Vector2 Arrive(Vector2 pos, Vector2 vel, Vector2 tPos, float dt){
        Vector2 d = tPos - pos;
        float speedCoef;
        if(d.magnitude < targetRad){ return Vector2.zero;} //arrived
        if(d.magnitude > slowRad){ speedCoef = 1.0f;} // no speed penalty
        else{ speedCoef = d.magnitude/slowRad; } // penalty 
        Vector2 tVel = maxSpeed * speedCoef * d.normalized; // target vel with the penalty
        Vector2 tAcc = (tVel - vel)/dt;
        if(tAcc.magnitude>maxAcceleration){ tAcc = tAcc.normalized*maxAcceleration;} // if acceleration exeeds max, clamp it
        return tAcc;
    } 

    void FixedUpdate(){
        float dt = Time.fixedDeltaTime;
        arrivePart.pos += arrivePart.vel * dt;
        Vector2 arriveAcc = Arrive(arrivePart.pos,arrivePart.vel,target.pos,dt);
        if((target.pos - arrivePart.pos).magnitude < targetRad){ arrivePart.vel = Vector2.zero;} // if reached the target rad stop
        else{ // else, normal euler
            arrivePart.vel += (arriveAcc/mass) * dt;
            if(arrivePart.vel.magnitude > maxSpeed) { arrivePart.vel = arrivePart.vel.normalized * maxSpeed;}
        } 
        arriveObj.transform.position = arrivePart.pos;

    }

    void Start()
    {
        target = new Particle{
            pos = Vector2.zero,
            vel = Vector2.zero
        };
        targetObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        targetObj.name = "Target Particle";
        targetObj.transform.SetParent(transform);
        targetObj.transform.localScale = Vector3.one * partRadius;
        targetObj.transform.position = target.pos;
        targetObj.GetComponent<Renderer>().material.color = Color.red; 
        Destroy(targetObj.GetComponent<Collider>());

        arrivePart = new Particle{
            pos = Vector2.one * 5.0f,
            vel = Vector2.zero
        };
        arriveObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        arriveObj.name = "Arrive Particle";
        arriveObj.transform.SetParent(transform);
        arriveObj.transform.localScale = Vector3.one * partRadius;
        arriveObj.transform.position = arrivePart.pos;
        arriveObj.GetComponent<Renderer>().material.color = Color.green; 
        Destroy(arriveObj.GetComponent<Collider>());
    }

    void OnDrawGizmos(){
        Gizmos.color = Color.yellow;
        int seg = 64;
        Vector3 prev = Vector2.zero + new Vector2(slowRad, 0);
        // slow circle
        for (int i = 1; i <= seg; i++)
        {
            float a = i * 2f * Mathf.PI / seg;
            Vector3 p = Vector2.zero + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * slowRad;
            Gizmos.DrawLine(prev, p);
            prev = p;
        }

        // target circle
        prev = Vector2.zero + new Vector2(targetRad, 0);
        for (int i = 1; i <= seg; i++)
        {
            float a = i * 2f * Mathf.PI / seg;
            Vector3 p = Vector2.zero + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * targetRad;
            Gizmos.DrawLine(prev, p);
            prev = p;
        }

    }
}