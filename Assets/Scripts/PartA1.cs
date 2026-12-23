using System.Collections.Generic;
using UnityEngine;


public class PartA1 : MonoBehaviour
{
    class Particle
    {
        public Vector3 pos, vel, acc;
        public float mass = 1f;
        public float lifetime = 5f;
        public Color color;
        // must on unity, data + render
        public Transform view;


    }

    [Header("Spawner")] // clean view on inspector
    public Vector3 particleMainPos = new Vector3(0f,1f,0f);
    public float minSpeed = 1f;
    public float maxSpeed = 3f;

    [Header("Forces")]
    public Vector3 gravity = new Vector3(0f, -9.8f, 0f);
    public float repelStrength = 15f;
    public float k = 2f; // air res


    [Header("Box Collision")]
    public Vector3 boxMin = new Vector3(-1.5f, -1.5f, -1.5f);
    public Vector3 boxMax = new Vector3(1.5f, 1.5f, 1.5f);
    [Range(0f, 1f)] public float epsilon = 0.8f;

    [Header("Circle")]
    public Vector3 circleCenter = Vector3.zero; 
    public float circleRadius = 1.5f;
    public bool vertical = true;

    [Header("particles")]
    public float partDiam = 0.1f;
    [Header("Repel particle a")]
    public Transform aView;
    public float aDiam = 0.25f;
    public float aAngularSpeed = 1f;
    public float theta = 0f;



    List<Particle> particles = new List<Particle>();

    void Spawn()
    {
        Vector3 dir = Random.onUnitSphere;
        Particle p = new Particle
        {
            pos = particleMainPos,
            vel = dir * Random.Range(minSpeed,maxSpeed),
        };

        GameObject particleObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        particleObj.transform.SetParent(transform);//make the obj, child of the general Game object(visual clarity on hierchy)
        particleObj.name = "Particle";
        particleObj.transform.localScale = Vector3.one*partDiam;   
        particleObj.transform.position = p.pos;
        Renderer r = particleObj.GetComponent<Renderer>();
        r.material.color = Random.ColorHSV(0f, 1f, 0.7f, 1f, 0.8f, 1f);// bright color
        p.color = r.material.color;
        p.view = particleObj.transform;
        Destroy(particleObj.GetComponent<Collider>());//no set collider

        particles.Add(p);
    }

    void CollisionHandler(Particle p, float dt){
        // CHECK MULTIPLE WALL COLLISIONS, otherwise-> bugs
        // logic: on the whole dt, calculate all different collisions
        // 
        for (int iter = 0; iter < 3; iter++){
            float t_cont = dt; // contact time
            int axis = -1; // contact axis

            for(int i=0; i<3; i++){
                // iterate through axis 
                if(p.vel[i]==0.0f){ continue;} // if axis vel 0, skip
                //if vel is negative-> box minimums only possible hits, else maximums (+rad of the particle)
                float wall = p.vel[i] > 0.0f ? boxMax[i] - partDiam*0.5f : boxMin[i] + partDiam*0.5f;
                // find hit time
                float t = Mathf.Max(0.0f,(wall - p.pos[i])/p.vel[i]);
                if(t < t_cont){ t_cont = t; axis = i; }
            }
            if (axis == -1) {break;}
            p.pos += p.vel * t_cont; // move only untill collision time
            p.vel += p.acc * t_cont; 
            p.vel[axis] *= -epsilon;
            dt -= t_cont;
        }
        p.pos += p.vel * dt;
        p.vel += p.acc * dt;
    }


    void Step(Particle p, Vector3 aPos, float dt)
    {
        // gravity
        Vector3 forces = gravity * p.mass;

        // repel
        Vector3 d = p.pos - aPos; // dist vector
        float dist = d.magnitude; // ||a-q||
        if(dist < 0.01f){ dist = 0.01f;} // avoid huge forces
        forces += d.normalized *(repelStrength/dist); 
        forces += -k * p.vel;
        p.acc = forces/p.mass;  

        // epsilon, on collision
        CollisionHandler(p,dt);

    }

    Vector3 UpdateA(float dt)
    {
        theta += aAngularSpeed * dt;
        theta = Mathf.Repeat(theta, 2f * Mathf.PI); // wraps theta 0-2p
        if(vertical){
            return circleCenter + new Vector3(Mathf.Cos(theta) * circleRadius, Mathf.Sin(theta) * circleRadius,0.0f);
        }
        else{
            return circleCenter + new Vector3(Mathf.Cos(theta) * circleRadius, 0f, Mathf.Sin(theta) * circleRadius);
        }

    }

    void FixedUpdate() // have to use that name for unity
    {
        float dt = Time.fixedDeltaTime;
        Vector3 aPos = UpdateA(dt);
        Spawn();
        for (int i = particles.Count - 1; i >= 0; i--)// backward loop to not skip particles
        {
            Particle p = particles[i];
            p.lifetime -= dt;
            if (p.lifetime <= 0)
            {
                Destroy(p.view.gameObject); // thats how to delete the view i guess
                particles.RemoveAt(i);
                continue;
            }
            Step(p, aPos, dt);
            // update visual pos
            p.view.position = p.pos;
            aView.position = aPos;
        }
    }
    
    void Start()
    {
        GameObject aParticleObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        aParticleObj.name = "a Particle";
        aParticleObj.transform.SetParent(transform);
        aParticleObj.transform.localScale = Vector3.one * aDiam;
        // do it like this the initial pos to be changable at scene
        aParticleObj.transform.position = circleCenter + new Vector3(Mathf.Cos(theta) * circleRadius, 0f, Mathf.Sin(theta) * circleRadius);
        aParticleObj.GetComponent<Renderer>().material.color = Color.red; 
        Destroy(aParticleObj.GetComponent<Collider>());
        aView = aParticleObj.transform;
    }



    // draw bbox for scene view
    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Vector3 center = (boxMin + boxMax) / 2f;
        Vector3 size = boxMax - boxMin;
        Gizmos.DrawWireCube(center, size);
    }


}