
using UnityEngine;
using System.Collections.Generic;

public class PartA5 : MonoBehaviour
{
    class Particle
    {
        public Vector3 pos, vel, acc;
        public GameObject obj;// better save all object, tidier
    }

    List<Particle> particles = new List<Particle>();

    [Header("Sphere")]
    public Vector3 sphereCenter = new Vector3(0f,0f,0f);
    public float sphereRad = 5.0f;

    [Header("Particles")]
    public int nParticles = 40;
    public float partDiam = 0.25f;
    public float pMass = 1.0f;
    public float pMaxSpeed = 15.0f;
    public float elastic = 1.0f;

    [Header("repel")]
    public float repelStrength = 5f;

    void sphereCollisionHandler(Particle p, float dt){
        float wall = sphereRad - partDiam * 0.5f; // from center
        Vector3 d = p.pos - sphereCenter;
        if(Vector3.Dot(p.vel,d)<0){return;} // if not going away from center
        if(d.sqrMagnitude < wall * wall) {return;}

        // d + p.vel*t (same vel) particle trajectory 
        // when the trajectories magnitude == wall -> calculate time
        // ||d + p.vel*t||**2 = wall**2 (square them, to avoid sqrt on distance calc)
        // p.vel*p.vel t**2 + 2(d * p.vel) t + d*d - wall, so just solve the eq
        // a = p.vel *p.vel, b=2(d*p.vel),c = d*d - wall**2
        // SOS: TIME SHOULD BE NEGATIVE, as i calculate the collisions AFTER they happen
        float a = Vector3.Dot(p.vel,p.vel);
        if (a == 0f) {return;} // 0 division
        float b = 2.0f*Vector3.Dot(d,p.vel);
        float c = Vector3.Dot(d,d) - wall*wall;
        float descr = Mathf.Max(0.0f,b*b-4.0f*a*c); // avoid negatives
        float t = (-b + Mathf.Sqrt(descr)) / (2.0f*a); // only calc the positive AND go negative
        t = Mathf.Clamp(t,-dt,0.0f);// for NaN avoidance, dont know why happens
        p.pos += p.vel * t; // collision pos
        Vector3 n = (p.pos -sphereCenter).normalized; // n on the calculated hit point
        // reflect velocity, known eq from rays
        p.vel -= (1.0f+elastic)*Vector3.Dot(p.vel,n)*n; // with elastic 
        p.pos -= p.vel*t; //GO BACK in time
    }

    Vector3[] calculateForces(){
        Vector3[] forceBuffer = new Vector3[nParticles];// buffer to save the forces on iteration, its faster 
        for(int i=0; i<nParticles; i++){
            Particle p = particles[i];
            for(int j=nParticles-1; j>i; j--){
                Particle d = particles[j];
                Vector3 pd = p.pos-d.pos;
                // if particles very close, dont go to infinity, and if are 0,0,0 (at the start), make random directions
                if (pd.magnitude < 0.01f) pd = Random.onUnitSphere * 0.01f;
                Vector3 f = repelStrength * pd.normalized / pd.magnitude;
                forceBuffer[i] += f;
                forceBuffer[j] -= f;
            }
        }
        return forceBuffer;
    }


    void FixedUpdate(){
        float dt = Time.fixedDeltaTime;
        // forces
        Vector3[] forces = calculateForces();

        for (int i = particles.Count - 1; i >= 0; i--)// backward loop to not skip particles
        {
            Particle p = particles[i];
            p.acc = forces[i]/pMass;
            p.vel += p.acc * dt;
            // vel koftis
            if(p.vel.magnitude > pMaxSpeed){
                p.vel = p.vel.normalized *pMaxSpeed;
            }
            p.pos += p.vel * dt;
            // sphere collisions
            sphereCollisionHandler(p,dt);
            // update visual pos
            p.obj.transform.position = p.pos;
        }

    }

    void Start(){
        // spawn particles @ the center
        for(int i=0;i<nParticles;i++){
            Particle p = new Particle{
                pos = sphereCenter,
                // vel = Random.insideUnitSphere * 2f// rand vel for start
                vel = Vector3.zero
            };
            p.obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            p.obj.name = "particle " + i;
            p.obj.transform.SetParent(transform);
            p.obj.transform.localScale = Vector3.one * partDiam;
            p.obj.transform.position = p.pos;
            // rand color, formula for bright colors
            p.obj.GetComponent<Renderer>().material.color = Random.ColorHSV(0f, 1f, 0.7f, 1f, 0.8f, 1f);
            Destroy(p.obj.GetComponent<Collider>());
            particles.Add(p);
        }
    }


    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(sphereCenter, sphereRad);   // outline only
    }
}