using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyChaser : MonoBehaviour
{
    public float chaseSpeed = 4f;
    public float speedRampPerSecond = 0.08f;
    public float catchDistance = 1.3f;

    Transform player;
    NavMeshAgent agent;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
        agent.speed = chaseSpeed;
    }

    void Update()
    {
        if (player == null || GameManager.Instance == null || GameManager.Instance.IsGameOver)
        {
            agent.isStopped = true;
            return;
        }

        chaseSpeed += speedRampPerSecond * Time.deltaTime;
        agent.speed = chaseSpeed;
        agent.isStopped = false;
        agent.SetDestination(player.position);

        float dist = Vector3.Distance(transform.position, player.position);
        if (dist <= catchDistance)
        {
            GameManager.Instance.OnPlayerCaught();
        }
    }
}
