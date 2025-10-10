using UnityEngine;
using UnityEngine.AI;
using System.Collections;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Animator))]
public class EnemyAI : MonoBehaviour
{
    [Header("Detección")]
    public float detectRadius = 10f;
    public float attackRange = 2f;
    public LayerMask obstacleMask;

    [Header("Movimiento")]
    public float chaseSpeed = 5f;
    public float patrolSpeed = 2f;
    public float patrolRadius = 15f;
    public float waitTimeAtPoint = 2f;
    public float arriveThreshold = 0.5f;

    [Header("Rotación")]
    public Vector3 rotationOffset = Vector3.zero;
    public float rotationSpeed = 3f;

    private NavMeshAgent agent;
    private Transform player;
    private Animator anim;

    private bool isChasing = false;
    private bool waiting = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        agent.speed = patrolSpeed;
        SetRandomPatrolDestination();
    }

    void Update()
    {
        if (player != null)
        {
            float dist = Vector3.Distance(transform.position, player.position);

            if (dist <= detectRadius && HasLineOfSight())
            {
                if (!isChasing)
                {
                    isChasing = true;
                    StopAllCoroutines();
                    agent.speed = chaseSpeed;
                }

                // En rango de ataque → detenerse y atacar
                if (dist <= attackRange)
                {
                    agent.isStopped = true;
                    anim.SetBool("Attack", true);

                    // Girar suavemente hacia el Player
                    Vector3 dir = (player.position - transform.position).normalized;
                    dir.y = 0;
                    if (dir != Vector3.zero)
                    {
                        Quaternion lookRot = Quaternion.LookRotation(dir);
                        transform.rotation = Quaternion.Slerp(transform.rotation, lookRot * Quaternion.Euler(rotationOffset), Time.deltaTime * 5f);
                    }
                }
                else
                {
                    agent.isStopped = false;
                    agent.SetDestination(player.position);
                    anim.SetBool("Attack", false);
                }
            }
            else
            {
                if (isChasing)
                {
                    isChasing = false;
                    agent.speed = patrolSpeed;
                    anim.SetBool("Attack", false);
                    SetRandomPatrolDestination();
                }

                if (!isChasing && !waiting)
                {
                    if (!agent.pathPending && agent.remainingDistance <= arriveThreshold)
                    {
                        StartCoroutine(WaitAndPatrol());
                    }
                }
            }
        }
        else
        {
            if (!agent.hasPath) SetRandomPatrolDestination();
        }

        // Blend Tree locomoción
        float normalizedSpeed = agent.velocity.magnitude / chaseSpeed;
        anim.SetFloat("Speed", normalizedSpeed);

        // Mantener animaciones naturales
        anim.speed = 1f;

        // Giro suave mientras patrulla o persigue
        if (!agent.isStopped && agent.velocity.sqrMagnitude > 0.1f)
        {
            Quaternion targetRot = Quaternion.LookRotation(agent.velocity.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot * Quaternion.Euler(rotationOffset), Time.deltaTime * rotationSpeed);
        }
    }

    IEnumerator WaitAndPatrol()
    {
        waiting = true;
        yield return new WaitForSeconds(waitTimeAtPoint);
        SetRandomPatrolDestination();
        waiting = false;
    }

    void SetRandomPatrolDestination()
    {
        Vector3 randomPos;
        if (RandomNavMeshLocation(transform.position, patrolRadius, out randomPos))
        {
            if (NavMesh.SamplePosition(randomPos, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
            }
        }
    }

    bool RandomNavMeshLocation(Vector3 origin, float radius, out Vector3 result)
    {
        for (int i = 0; i < 30; i++)
        {
            Vector3 randomPoint = origin + Random.insideUnitSphere * radius;
            NavMeshHit hit;
            if (NavMesh.SamplePosition(randomPoint, out hit, 2.0f, NavMesh.AllAreas))
            {
                result = hit.position;
                return true;
            }
        }
        result = origin;
        return false;
    }

    bool HasLineOfSight()
    {
        Vector3 dirToPlayer = (player.position - transform.position).normalized;
        float distToPlayer = Vector3.Distance(transform.position, player.position);

        if (Physics.Raycast(transform.position + Vector3.up, dirToPlayer, out RaycastHit hit, distToPlayer, obstacleMask))
        {
            return false;
        }
        return true;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectRadius);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, patrolRadius);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
