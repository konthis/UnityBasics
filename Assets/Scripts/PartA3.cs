using UnityEngine;


public class PartA3 : MonoBehaviour
{
    class Particle
    {
        public Vector2 pos, vel;
    }

    GameObject particleObj;
    Particle particle;
    [Header("Particle")]
    public float partRadius = 0.25f;
    public float maxSpeed = 0.5f;
    public float mass = 1f;
    public bool smartVel = false;
    public float maxAcceleration = 10f;

    [Header("Circle")]
    public Vector2 circleCenter = new Vector2(0f,0.25f);
    public float circleRad = 1.0f;
    public float theta = 0.0f;
    public float maxAngleChange = Mathf.PI*0.25f;
    public float wanderDistance = 1.0f; // how far to set the wander target, always particle out of the circle, so it has movement bias


    // screen width and height
    Vector2 screenMin, screenMax;




    Vector2 Seek(Vector2 pos, Vector2 vel, Vector2 tPos, float maxAcc){
        Vector2 d;
        if (smartVel){ // target vel and not pos
            d = (tPos - pos).normalized * maxSpeed;   // target Vel
            d -= vel;// correction
        }
        else{
            d = (tPos-pos).normalized;
        }
        return d * maxAcc;
    }

    Vector2 findWanderTarget(float theta){
        Vector2 displacement = new Vector2(Mathf.Cos(theta),Mathf.Sin(theta)) * circleRad;
        return circleCenter + displacement;

    }

    void FixedUpdate(){
        float dt = Time.fixedDeltaTime;
        circleCenter = particle.pos + particle.vel.normalized * wanderDistance;// set the circle 1 away to the dir of the velocity
        theta += Random.Range(-maxAngleChange,maxAngleChange)*Mathf.Sqrt(dt); // make it parallel to dt, smoother transitions
        Vector2 wanderTarget = findWanderTarget(theta);
        Vector2 wanderAcc = Seek(particle.pos, particle.vel, wanderTarget ,maxAcceleration);
        particle.pos += particle.vel *dt;
        particle.vel += (wanderAcc/mass) * dt;
        if(particle.vel.magnitude > maxSpeed){ particle.vel = particle.vel.normalized * maxSpeed;}

        // if out of bounds, enter from the other side
        if (particle.pos.x > screenMax.x) particle.pos.x = screenMin.x;
        else if (particle.pos.x < screenMin.x) particle.pos.x = screenMax.x;
        if (particle.pos.y > screenMax.y) particle.pos.y = screenMin.y;
        else if (particle.pos.y < screenMin.y) particle.pos.y = screenMax.y;


        particleObj.transform.position = particle.pos;

        DrawDirectionLine(particle.pos, wanderAcc.normalized, Color.yellow);
        Debug.DrawLine(circleCenter, wanderTarget, Color.cyan);

    }

    void Start()
    {
        particle = new Particle{
            pos = Vector2.one,
            vel = new Vector2(maxSpeed,0f)
        };
        particleObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        particleObj.name = "particle";
        particleObj.transform.SetParent(transform);
        particleObj.transform.localScale = Vector3.one * partRadius;
        particleObj.transform.position = particle.pos;
        particleObj.GetComponent<Renderer>().material.color = Color.red; 
        Destroy(particleObj.GetComponent<Collider>());

        // for getting out of bounds
        Camera cam = Camera.main;
        float h = cam.orthographicSize;
        float w = h * cam.aspect;
        Vector2 c = cam.transform.position;
        screenMin = c - new Vector2(w, h);
        screenMax = c + new Vector2(w, h);


    }

    void DrawDirectionLine(Vector2 from, Vector2 dir, Color c) {
        Vector3 tip = from + dir;
        Debug.DrawLine(from, tip, c);
    }

}