using UnityEngine;

public class HarborPulse : MonoBehaviour
{
    Transform owner;
    EmemyChase tracking;
    bool enemyShot;
    Vector3 velocity;
    int damage;
    Material glow;

    public void Launch(Vector3 target, bool special, Transform player, float charge = 0, bool hostile = false, EmemyChase locked = null)
    {
        tracking = locked;
        if (tracking) target = tracking.Center;
        owner = player;
        enemyShot = hostile;
        damage = hostile ? 20 : special ? 60 + Mathf.RoundToInt(charge * 40) : 20;
        velocity = (target - transform.position).normalized * (hostile ? 9 : special ? 24 : 95);
        transform.localScale = Vector3.one * (hostile ? .46f : special ? .32f + charge * .48f : .045f);
        glow = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        glow.color = hostile ? new Color(4,.03f,.02f) : special ? new Color(.1f, 2, 5) : new Color(4, 1.7f, .3f);
        GetComponent<Renderer>().sharedMaterial = glow;
        var trail = gameObject.AddComponent<TrailRenderer>();
        trail.sharedMaterial = glow;
        trail.time = special ? .18f : .045f;
        trail.startWidth = transform.localScale.x;
        trail.endWidth = 0;
        Destroy(gameObject, 100 / velocity.magnitude);
    }

    void Update()
    {
        if (tracking && tracking.isActiveAndEnabled)
            velocity = (tracking.Center - transform.position).normalized * velocity.magnitude;
        var step = velocity * Time.deltaTime;
        RaycastHit closest = default;
        foreach (var hit in Physics.SphereCastAll(transform.position, transform.localScale.x / 2, velocity.normalized, step.magnitude, enemyShot ? ~0 : ~(1 << 2), QueryTriggerInteraction.Ignore))
        {
            if (hit.transform.IsChildOf(owner)) continue;
            if (!closest.collider || hit.distance < closest.distance) closest = hit;
        }
        if (!closest.collider)
        {
            transform.position += step;
            return;
        }
        var enemy = closest.collider.GetComponentInParent<EmemyChase>();
        if (enemyShot)
        {
            var player = closest.collider.GetComponentInParent<PlayerVitals>();
            if (player) player.TakeHit(damage, "Patrol");
        }
        else if (enemy) enemy.ReceiveHit(damage);
        Destroy(gameObject);
    }

    void OnDestroy()
    {
        Destroy(glow);
    }
}
