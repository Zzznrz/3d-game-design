using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EmemyChase : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] float detectionRange = 8f;
    public Vector3 patrolEnd;
    Vector3 home;
    NavMeshAgent agent;
    public Vector3 Center => transform.position + Vector3.up;
    float retaliateUntil;
    PlayerVitals vitals;
    bool returning;
    float nextAttack;
    int health = 100;
    LineRenderer ring;
    Material red, black, white;

    void Start()
    {
        vitals = player.GetComponent<PlayerVitals>();
        home = transform.position;
        agent = GetComponent<NavMeshAgent>();
        agent.speed = 1.6f;
        agent.stoppingDistance = .25f;
        agent.SetDestination(patrolEnd);
        red = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        red.color = new Color(2,.025f,.035f);
        white = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        white.color = new Color(1,.94f,.98f);
        black = new Material(white);
        black.color = new Color(.09f,.025f,.07f);
        GetComponentInChildren<MeshRenderer>().sharedMaterial = white;
        foreach (int side in new[]{-1,1})
        {
            Eye(side,.465f,.235f,.112f,black);
            Eye(side,.48f,.205f,.085f,white);
            Eye(side,.496f,.083f,.088f,black);
        }
        ring = gameObject.AddComponent<LineRenderer>();
        ring.sharedMaterial = red;
        ring.loop = true;
        ring.positionCount = 80;
        ring.widthMultiplier = .065f;
        DrawCircle();
    }

    void Eye(int side,float z,float width,float height,Material mat)
    {
        var eye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        eye.GetComponent<Collider>().enabled = false;
        eye.transform.SetParent(transform,false);
        eye.transform.localPosition = new Vector3(side*.155f,1.47f,z);
        eye.transform.localScale = new Vector3(width,height,.055f);
        eye.transform.localRotation = Quaternion.Euler(0,side*18,0);
        eye.GetComponent<Renderer>().sharedMaterial = mat;
    }

    void DrawCircle()
    {
        for (int i=0; i<ring.positionCount; i++)
        {
            float angle = i * 2 * Mathf.PI / ring.positionCount;
            var point = transform.position + new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle))*detectionRange;
            if (Physics.Raycast(point+Vector3.up,Vector3.down,out var ground,2,~(1<<2),QueryTriggerInteraction.Ignore))
                point.y = ground.point.y;
            ring.SetPosition(i,point+Vector3.up*.055f);
        }
    }

    void Update()
    {
        if (!agent.isOnNavMesh || !player) return;
        if (Time.frameCount % 4 == 0) DrawCircle();
        var delta = player.position - transform.position;
        bool inside = Mathf.Abs(delta.y)<3 && new Vector2(delta.x,delta.z).magnitude <= detectionRange;
        bool alert = inside || Time.time < retaliateUntil;
        agent.isStopped = alert;
        agent.updateRotation = !alert;
        if (!alert)
        {
            if (!agent.pathPending && agent.remainingDistance <= .35f)
            {
                returning = !returning;
                agent.SetDestination(returning ? home : patrolEnd);
            }
            return;
        }
        delta.y = 0;
        if (delta.sqrMagnitude > .001f) transform.forward = delta;
        if (Time.time < nextAttack) return;
        vitals.MarkCombat();
        nextAttack = Time.time + 2;
        var shot = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        shot.GetComponent<Collider>().enabled = false;
        shot.transform.position = transform.position + Vector3.up;
        shot.AddComponent<HarborPulse>().Launch(player.position + Vector3.up,true,transform,0,true);
    }

    public void ReceiveHit(int damage)
    {
        retaliateUntil = Time.time + 6f;
        health -= damage;
        var sfx = FindFirstObjectByType<HarborSfx>();
        if (health <= 0)
        {
            sfx?.PlayEnemyDeath();
            gameObject.SetActive(false);
        }
        else sfx?.PlayEnemyHit();
    }

    void OnDestroy()
    {
        Destroy(red);
        Destroy(white);
        Destroy(black);
    }
}
