using UnityEngine;
using UnityEngine.AI;
using System.Collections;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Animator))]
public class EnemyExploder : MonoBehaviour
{
    [Header("Detección y ataque")]
    public float detectRadius = 10f;
    public float explosionRange = 3f;
    public float explosionDamage = 30f;
    public LayerMask damageLayers; // capas que reciben daño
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

    [Header("Explosión")]
    public GameObject explosionEffectPrefab;
    public bool destroyAfterExplosion = true;
    public float destroyDelay = 0.5f;

    private NavMeshAgent agent;
    private Transform player;
    private Animator anim;

    private bool isChasing = false;
    private bool waiting = false;
    private bool hasExploded = false;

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
        if (hasExploded) return;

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

                // Si llega al rango de explosión
                if (dist <= explosionRange)
                {
                    Explode();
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

        // Giro suave
        if (!agent.isStopped && agent.velocity.sqrMagnitude > 0.1f)
        {
            Quaternion targetRot = Quaternion.LookRotation(agent.velocity.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot * Quaternion.Euler(rotationOffset), Time.deltaTime * rotationSpeed);
        }
    }

    void Explode()
    {
        if (hasExploded) return;
        hasExploded = true;

        agent.isStopped = true;
        anim.SetTrigger("Explode"); // si tienes animación de explosión

        // Crear efecto visual
        if (explosionEffectPrefab != null)
        {
            Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
        }

        // Detectar objetos en área
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, explosionRange, damageLayers);
        foreach (Collider hit in hitColliders)
        {
            if (hit.CompareTag("Player"))
            {
                BarraManager barra = hit.GetComponent<BarraManager>();
                if (barra != null)
                {
                    barra.vidaActual -= explosionDamage;
                    Debug.Log("💥 Daño de explosión al jugador: -" + explosionDamage);
                }
            }
            else
            {
                // Puedes aplicar daño a otros objetos si lo deseas
            }
        }

        // Destruir tras un pequeño retardo
        if (destroyAfterExplosion)
            Destroy(gameObject, destroyDelay);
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
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, explosionRange);
    }
}
