using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EmemyChase : MonoBehaviour
{
    // 在 Unity 里拖入场景中实际控制JINX的玩家对象。
    [SerializeField] private Transform player;

    //玩家靠近到8米开始追，离开到12米停止追逐。
    [SerializeField] private float detectionRange = 8f;
    [SerializeField] private float loseRange = 12f;


    private NavMeshAgent agent;
    private bool isChasing;
    private float nextPathUpdate;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        // 使用敌人身上的导航组件，在距离玩家约 1.2 米时停下。
        agent = GetComponent<NavMeshAgent>();
        agent.stoppingDistance = 1.2f;

        // 开始测试时检查玩家绑定和敌人站位，方便从 Console 定位问题。
        if (player == null || !agent.isOnNavMesh)
        {
            Debug.LogWarning("请检查 Enemy Chase 的 Player 已绑定，且敌人脚底位于蓝色导航地面上。", this);
            enabled = false;
        }
    }

    // Update is called once per frame
    private void Update()
    {
        // 根据玩家距离决定是否开始或结束追逐。
        float distance = Vector3.Distance(transform.position, player.position);
        if (isChasing && distance > loseRange) 
        {
            isChasing = false;
            agent.ResetPath();
            return;
        }
        if (! isChasing && distance <= detectionRange)
        {
            isChasing = true;
        }
        //追逐时每0.2s 更新一次目的地，让敌人跟随移动中的玩家
        if(isChasing && Time.time >= nextPathUpdate)
        {
            agent.SetDestination(player.position);
            nextPathUpdate = Time.time + 0.2f;
        }
    }
}
