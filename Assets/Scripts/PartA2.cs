using UnityEngine;


public class PartA2 : MonoBehaviour
{
    // 2d physics -> 3d drawings
    class Particle
    {
        public Vector2 pos, vel, acc;
    }

    [Header("Time")]
    public float duration = 25.0f;
    [Header("Particles")]
    public float partRadius = 0.25f;
    public float maxSpeed = 2.0f; // must, as particles overshoot
    public float mass = 1f;
    public bool smartVel = false;

    GameObject circleParticleObj;
    Particle circleParticle;
    [Header("Particle on circle")]
    public Vector2 circleCenter = new Vector2(0f,0f);
    public float circleRadius = 2f;
    public float angularSpeed = 0.5f;
    public float theta; // will be rand generated 

    GameObject seekParticleObj;
    Particle seekParticle;
    [Header("Seek particle")]
    public Vector2 seekParticleSpawnPoint = new Vector2(5f,5f);
    public float maxAccelerationSeek = 2.0f;

    GameObject pursueParticleObj;
    Particle pursueParticle;
    [Header("Pursue particle")]
    public Vector2 pursueParticleSpawnPoint = new Vector2(5f,5f);
    public float maxAccelerationPursue = 2.0f;
    public float maxTimePursue = 4f;

    GameObject fleeParticleObj;
    Particle fleeParticle;
    [Header("Flee particle")]
    public float fleeMaxSpeed= 0.5f;
    public float maxAccelerationFlee = 0.5f;

    Vector2 angularToLin(float theta){
        return new Vector2(-Mathf.Sin(theta),Mathf.Cos(theta)); // deriv of the pos
    }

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

    Vector2 Pursue(Vector2 pos, Vector2 vel, Vector2 tPos, Vector2 tVel){
        float time = (tPos - pos).magnitude/maxSpeed;
        if(time>maxTimePursue){ time=maxTimePursue;}
        Vector2 tPosPred = tPos + tVel*time;
        return Seek(pos, vel, tPosPred, maxAccelerationPursue);
    }

    Vector2 Flee(Vector2 pos, Vector2 vel, Vector2 tPos, float maxAcc){
        Vector2 d;
        if (smartVel){ // target vel and not pos
            d = (tPos - pos).normalized * maxSpeed;   // target Vel
            d += vel;// correction
        }
        else{
            d = (tPos-pos).normalized;
        }
        return -d * maxAcc;
    }

    void FixedUpdate()
    {
        if(Time.timeSinceLevelLoad > duration){ return;}//since lvl, cause .time is global
        // circle particle
        float dt = Time.fixedDeltaTime;
        theta += angularSpeed * dt;
        theta = Mathf.Repeat(theta, 2f * Mathf.PI); // wraps theta 0-2p
        circleParticle.pos = circleCenter + new Vector2(Mathf.Cos(theta) * circleRadius, Mathf.Sin(theta) * circleRadius);
        circleParticle.vel = angularSpeed * circleRadius * angularToLin(theta); // particle hold lin vel


        // seek particle
        Vector2 seekAcc = Seek(seekParticle.pos, seekParticle.vel, circleParticle.pos, maxAccelerationSeek);
        seekParticle.acc = seekAcc;
        seekParticle.pos += seekParticle.vel * dt; 
        seekParticle.vel += seekAcc/mass * dt; // only F is accs
        if(seekParticle.vel.magnitude > maxSpeed){ seekParticle.vel = seekParticle.vel.normalized * maxSpeed;}
        
        // pursue particle
        Vector2 pursueAcc = Pursue(pursueParticle.pos, pursueParticle.vel, circleParticle.pos, circleParticle.vel);
        pursueParticle.acc = pursueAcc;
        pursueParticle.pos += pursueParticle.vel * dt; 
        pursueParticle.vel += pursueAcc/mass * dt;
        if(pursueParticle.vel.magnitude > maxSpeed){ pursueParticle.vel = pursueParticle.vel.normalized * maxSpeed;}

        // flee particle
        Vector2 fleeAcc = Flee(fleeParticle.pos, fleeParticle.vel, circleParticle.pos, maxAccelerationFlee);
        fleeParticle.acc = fleeAcc;
        fleeParticle.pos += fleeParticle.vel * dt; 
        fleeParticle.vel += fleeAcc/mass * dt;
        if(fleeParticle.vel.magnitude > fleeMaxSpeed){ fleeParticle.vel = fleeParticle.vel.normalized * fleeMaxSpeed;}

        circleParticleObj.transform.position = circleParticle.pos;
        seekParticleObj.transform.position = seekParticle.pos;
        pursueParticleObj.transform.position = pursueParticle.pos;
        fleeParticleObj.transform.position = fleeParticle.pos;

        DrawDirectionLine(seekParticle.pos, seekParticle.vel.normalized, Color.black);
        DrawDirectionLine(pursueParticle.pos, pursueParticle.vel.normalized, Color.black);
        DrawDirectionLine(fleeParticle.pos, fleeParticle.vel.normalized, Color.black);

        DrawDirectionLine(seekParticle.pos, seekParticle.acc.normalized, Color.yellow);
        DrawDirectionLine(pursueParticle.pos, pursueParticle.acc.normalized, Color.yellow);
        DrawDirectionLine(fleeParticle.pos, fleeParticle.acc.normalized, Color.yellow);
    }

    void Start()
    {
        // circle particle
        theta = Random.Range(0f, 2f * Mathf.PI);//random init
        circleParticle = new Particle{
            pos = circleCenter + new Vector2(Mathf.Cos(theta) * circleRadius, Mathf.Sin(theta) * circleRadius),
            vel = Vector2.zero,
        };
        circleParticleObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        circleParticleObj.name = "circle Particle";
        circleParticleObj.transform.SetParent(transform);
        circleParticleObj.transform.localScale = Vector3.one * partRadius;
        // do it like this the initial pos to be changable at scene
        circleParticleObj.transform.position = circleParticle.pos;
        circleParticleObj.GetComponent<Renderer>().material.color = Color.red; 
        Destroy(circleParticleObj.GetComponent<Collider>());

        // seek particle
        seekParticle = new Particle{
            pos = seekParticleSpawnPoint,
            vel = Vector2.zero
        };
        seekParticleObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        seekParticleObj.name = "seek Particle";
        seekParticleObj.transform.SetParent(transform);
        seekParticleObj.transform.localScale = Vector3.one * partRadius;
        seekParticleObj.transform.position = seekParticleSpawnPoint;
        seekParticleObj.GetComponent<Renderer>().material.color = Color.magenta; 
        Destroy(seekParticleObj.GetComponent<Collider>());

        // pursue particle
        pursueParticle = new Particle{
            pos = pursueParticleSpawnPoint,
            vel = Vector2.zero
        };
        pursueParticleObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        pursueParticleObj.name = "pursue Particle";
        pursueParticleObj.transform.SetParent(transform);
        pursueParticleObj.transform.localScale = Vector3.one * partRadius;
        pursueParticleObj.transform.position = pursueParticleSpawnPoint;
        pursueParticleObj.GetComponent<Renderer>().material.color = Color.blue; 
        Destroy(pursueParticleObj.GetComponent<Collider>());

        // flee particle
        fleeParticle = new Particle{
            pos = circleCenter,
            vel = Vector2.zero
        };

        fleeParticleObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        fleeParticleObj.name = "flee Particle";
        fleeParticleObj.transform.SetParent(transform);
        fleeParticleObj.transform.localScale = Vector3.one * partRadius;
        fleeParticleObj.transform.position = circleCenter;
        fleeParticleObj.GetComponent<Renderer>().material.color = Color.green; 
        Destroy(fleeParticleObj.GetComponent<Collider>());
    }

    void OnGUI() {
        //  legend for particles
        GUI.Box(new Rect(10, 10, 180, 145), "Legend");
        GUI.Label(new Rect(20, 35, 160, 20), "<color=red>●</color> Target");
        GUI.Label(new Rect(20, 55, 160, 20), "<color=magenta>●</color> Seek");
        GUI.Label(new Rect(20, 75, 160, 20), "<color=blue>●</color> Pursue");
        GUI.Label(new Rect(20, 95, 160, 20), "<color=green>●</color> Flee");
        GUI.Label(new Rect(20, 115, 160, 20), "<color=yellow>-</color> Velocity");
        GUI.Label(new Rect(20, 135, 160, 20), "<color=black>-</color> Acceleration");
        //timer
        GUI.Label(new Rect(20, 165, 200, 20), "Time: " + Time.timeSinceLevelLoad.ToString("F1") + " s");


    }
    //draw line for showing particle directions
    void DrawDirectionLine(Vector2 from, Vector2 dir, Color c) {
        Vector3 tip = from + dir;
        Debug.DrawLine(from, tip, c);
    }
}