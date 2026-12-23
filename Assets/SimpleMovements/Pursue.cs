using UnityEngine;

public class Pursue:MonoBehaviour
{
    public Transform target;
    public float maxSpeed = 3f;
    public float maxAcceleration = 5f;
    public float maxPredictionTime = 2f;

    Vector3 vel;
    Vector3 targetVel;
    Vector3 lastTargetPos;

    Vector3 Seek(Vector3 pos, Vector3 tPos, float maxAcc){
        // classic-vel pos
        Vector3 d = (tPos - pos).normalized;
        return d * maxAcc;
    }
    Vector3 PursueF(Vector3 pos, Vector3 tPos, Vector3 tVel){
        float time = (tPos - pos).magnitude/maxSpeed;
        if(time>maxPredictionTime){ time=maxPredictionTime;}
        Vector3 tPosPred = tPos + tVel*time;
        return Seek(pos, tPosPred, maxAcceleration);
    }

    void Start(){
        if(target!=null){lastTargetPos = target.position;}
    }

    void Update(){
        if (target==null) {return;}
        float dt = Time.deltaTime;
        if (dt<=0f) {return;} // avoid /0

        // target vel from its movement
        targetVel = (target.position - lastTargetPos)/dt;
        lastTargetPos = target.position;

        Vector3 acc = PursueF(transform.position, target.position, targetVel);
        transform.position += vel*dt;
        vel += acc*dt;
        // freno
        if(vel.magnitude>maxSpeed){vel = vel.normalized*maxSpeed;}

        if (vel.sqrMagnitude > 0.0001f){// look forward == look at ur vel dir
            transform.rotation = Quaternion.LookRotation(vel);
        }
    }
}