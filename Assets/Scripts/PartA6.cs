using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;


public class PartA6 : MonoBehaviour
{
    // CLICK SCREEN, target particle will Arrive on each point
    class Particle
    {
        public Vector2 pos, vel, acc;
    }

    [Header("Particles")]
    public float partRadius = 0.25f;
    public float maxSpeed = 2.0f; // must, as particles overshoot
    public float mass = 1f;
    public bool smartVel = false;

    GameObject targetParticleObj;
    Particle targetParticle;
    [Header("Target particle")]
    public Vector2 spawnPos= new Vector2(0f,0f);
    public float maxAccelerationTarget = 2.0f;
    public float slowRad = 0.25f; // rad of the cirlce for Arrive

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

    Camera cam;
    Mouse mouse;
    Vector2 screenPos;
    Vector2 worldPos;

    List<Vector2> waypoints = new List<Vector2>();// target waypoints clicked by usr

    Vector2 Arrive(Vector2 pos, Vector2 vel, Vector2 tPos, float dt){
        Vector2 d = tPos - pos;
        float speedCoef;
        if(d.magnitude < partRadius){ return Vector2.zero;} //arrived
        if(d.magnitude > slowRad){ speedCoef = 1.0f;} // no speed penalty
        else{ speedCoef = d.magnitude/slowRad; } // penalty 
        Vector2 tVel = maxSpeed * speedCoef * d.normalized; // target vel with the penalty
        Vector2 tAcc = (tVel - vel)/dt;
        return tAcc;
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

    void Update(){
        // have to move out of fixed update, to register all clicks, non frame dependant
        // waypoints
        mouse = Mouse.current;
        if (mouse.leftButton.wasPressedThisFrame){
            cam = Camera.main;
            screenPos = mouse.position.ReadValue();
            worldPos = cam.ScreenToWorldPoint(screenPos);
            waypoints.Add(worldPos);
        }
    }

    void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;
        // target particle
        if(waypoints.Count > 0){
            Vector2 goal = waypoints[0];
            // if reached, remove
            if((goal-targetParticle.pos).magnitude<partRadius){ waypoints.RemoveAt(0);}
            else{
                targetParticle.acc = Arrive(targetParticle.pos,targetParticle.vel, goal,dt);
            }
            //koftis
            if(targetParticle.acc.magnitude>maxAccelerationTarget){ targetParticle.acc = targetParticle.acc.normalized*maxAccelerationTarget;} // if acceleration exeeds max, clamp it
        }
        targetParticle.pos += targetParticle.vel * dt; 
        targetParticle.vel += targetParticle.acc/mass * dt; 
        if(targetParticle.vel.magnitude > maxSpeed){ targetParticle.vel = targetParticle.vel.normalized * maxSpeed;}

        // seek particle
        Vector2 seekAcc = Seek(seekParticle.pos, seekParticle.vel, targetParticle.pos, maxAccelerationSeek);
        seekParticle.acc = seekAcc;
        seekParticle.pos += seekParticle.vel * dt; 
        seekParticle.vel += seekAcc/mass * dt; // only F is accs
        if(seekParticle.vel.magnitude > maxSpeed){ seekParticle.vel = seekParticle.vel.normalized * maxSpeed;}
        
        // pursue particle
        Vector2 pursueAcc = Pursue(pursueParticle.pos, pursueParticle.vel, targetParticle.pos, targetParticle.vel);
        pursueParticle.acc = pursueAcc;
        pursueParticle.pos += pursueParticle.vel * dt; 
        pursueParticle.vel += pursueAcc/mass * dt;
        if(pursueParticle.vel.magnitude > maxSpeed){ pursueParticle.vel = pursueParticle.vel.normalized * maxSpeed;}

        // flee particle
        Vector2 fleeAcc = Flee(fleeParticle.pos, fleeParticle.vel, targetParticle.pos, maxAccelerationFlee);
        fleeParticle.acc = fleeAcc;
        fleeParticle.pos += fleeParticle.vel * dt; 
        fleeParticle.vel += fleeAcc/mass * dt;
        if(fleeParticle.vel.magnitude > fleeMaxSpeed){ fleeParticle.vel = fleeParticle.vel.normalized * fleeMaxSpeed;}

        targetParticleObj.transform.position = targetParticle.pos;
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
        // target particle
        targetParticle = new Particle{
            pos = spawnPos,
            vel = Vector2.zero,
        };
        targetParticleObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        targetParticleObj.name = "target Particle";
        targetParticleObj.transform.SetParent(transform);
        targetParticleObj.transform.localScale = Vector3.one * partRadius;
        // do it like this the initial pos to be changable at scene
        targetParticleObj.transform.position = targetParticle.pos;
        targetParticleObj.GetComponent<Renderer>().material.color = Color.red; 
        Destroy(targetParticleObj.GetComponent<Collider>());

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
            pos = spawnPos,
            vel = Vector2.zero
        };

        fleeParticleObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        fleeParticleObj.name = "flee Particle";
        fleeParticleObj.transform.SetParent(transform);
        fleeParticleObj.transform.localScale = Vector3.one * partRadius;
        fleeParticleObj.transform.position = spawnPos;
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

    }
    //draw line for showing particle directions
    void DrawDirectionLine(Vector2 from, Vector2 dir, Color c) {
        Vector3 tip = from + dir;
        Debug.DrawLine(from, tip, c);
    }

    void OnDrawGizmos(){
        // draw waypoints
        Gizmos.color = Color.cyan;
        float s = 0.1f;
        // draw an X
        foreach (Vector2 w in waypoints){
            Gizmos.DrawLine(w + new Vector2(-s, -s), w + new Vector2(s, s));
            Gizmos.DrawLine(w + new Vector2(-s, s),  w + new Vector2(s, -s));
        }
    }
}