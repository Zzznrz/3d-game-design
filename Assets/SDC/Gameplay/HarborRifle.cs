using UnityEngine;

public class HarborRifle : MonoBehaviour
{
    public Transform tip;
    Transform model, body;
    Transform right, left, elbowR, elbowL, handR, handL;
    Transform thighL, thighR, shinL, shinR;
    float jump, landing;
    bool wasAirborne;

    public void Setup(HarborExplorer player)
    {
        body = player.visual;
        foreach (var bone in player.animator.GetComponentsInChildren<Transform>(true))
        {
            switch (bone.name)
            {
                case "DEF-thigh.L": thighL = bone; break;
                case "DEF-thigh.R": thighR = bone; break;
                case "DEF-shin.L": shinL = bone; break;
                case "DEF-shin.R": shinR = bone; break;
                case "DEF-upper_arm.R": right = bone; break;
                case "DEF-upper_arm.L": left = bone; break;
                case "DEF-forearm.R": elbowR = bone; break;
                case "DEF-forearm.L": elbowL = bone; break;
                case "DEF-hand.R": handR = bone; break;
                case "DEF-hand.L": handL = bone; break;
            }
        }
        model = Instantiate(Resources.Load<GameObject>("M7/M7"), transform).transform;
        model.localScale = Vector3.one * 1.22f;
        foreach (var part in model.GetComponentsInChildren<Renderer>())
        {
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.SetFloat("_Smoothness", .17f);
            mat.mainTexture = Resources.Load<Texture2D>("M7/" + part.name);
            part.sharedMaterial = mat;
        }
        tip = new GameObject("Pulse Origin").transform;
        tip.SetParent(model,false);
        tip.localPosition = new Vector3(0,.08f,.5f);
    }

    public void JumpPose(bool airborne, float speed)
    {
        if (wasAirborne && !airborne) landing = 1;
        wasAirborne = airborne;
        landing = Mathf.MoveTowards(landing, 0, Time.deltaTime * 4);
        jump = Mathf.MoveTowards(jump, airborne ? 1 : 0, Time.deltaTime * 9);
        if (!thighL || !thighR || !shinL || !shinR) return;
        float lift = Mathf.SmoothStep(0, 1, (speed + 8) / 12);
        float tuck = jump * lift;
        float bend = landing * 16;
        thighL.Rotate(body.right, -12 * jump - 43 * tuck - bend, Space.World);
        thighR.Rotate(body.right, 8 * tuck - bend, Space.World);
        shinL.Rotate(body.right, 15 * jump + 43 * tuck + 2 * bend, Space.World);
        shinR.Rotate(body.right, 20 * jump + 52 * tuck + 2 * bend, Space.World);
    }

    public void Pose(bool aiming, Vector3 direction)
    {
        var forward = aiming ? direction : body.forward - body.right*.52f - Vector3.up*.38f;
        var anchor = transform.position + Vector3.up*1.25f + body.right*.18f;
        if (right && left) anchor = (right.position+left.position)*.5f + body.right*.17f;
        model.SetPositionAndRotation(anchor + body.forward*.22f - Vector3.up*(aiming?.12f:.24f), Quaternion.LookRotation(forward));
        Reach(right,elbowR,handR,model.position,body.right);
        Reach(left,elbowL,handL,model.TransformPoint(0,.015f,.25f),-body.right);
    }

    void Reach(Transform arm,Transform elbow,Transform hand,Vector3 target,Vector3 side)
    {
        if (!arm || !elbow || !hand) return;
        var line = target-arm.position;
        var bend = Vector3.ProjectOnPlane(Vector3.down+side*.45f,line).normalized;
        float a = Vector3.Distance(arm.position,elbow.position);
        float b = Vector3.Distance(hand.position,elbow.position);
        float x = (a*a-b*b+line.sqrMagnitude)/(2*Mathf.Max(.001f,line.magnitude));
        var offset = line.normalized*x + bend*Mathf.Sqrt(Mathf.Max(0,a*a-x*x));
        arm.rotation = Quaternion.FromToRotation(elbow.position-arm.position,offset)*arm.rotation;
        elbow.rotation = Quaternion.FromToRotation(hand.position-elbow.position,target-elbow.position)*elbow.rotation;
    }

    void OnDestroy()
    {
        if (model)
            foreach (var part in model.GetComponentsInChildren<Renderer>()) Destroy(part.sharedMaterial);
    }
}
