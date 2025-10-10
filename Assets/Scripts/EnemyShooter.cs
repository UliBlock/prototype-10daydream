using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    [Header("Detección")]
    public float detectRadius = 10f;
    public LayerMask obstacleMask;

    [Header("Bola de energía")]
    public GameObject chargeBallPrefab;
    public Transform firePoint;
    public float chargeTime = 2f;
    public float maxScale = 2f;
    public float shootForce = 20f;
    public float ballLifetime = 5f;

    [Header("Rotación")]
    public float velocidadRotacion = 5f;
    [Tooltip("Activa esto si el enemigo rota al revés al mirar al jugador")]
    public bool invertirRotacion = false;

    [Header("Efectos opcionales")]
    [Tooltip("Partículas que se activan al momento de disparar la bola (opcional)")]
    public ParticleSystem disparoParticulas;  // 👈 NUEVO

    private Transform player;
    private GameObject chargingBall;
    private float chargeTimer = 0f;
    private bool isCharging = false;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            Debug.Log("✅ Player encontrado: " + player.name);
        }
        else
        {
            Debug.LogError("❌ No se encontró ningún objeto con tag 'Player'");
        }

        // Asegurar que las partículas estén apagadas al inicio
        if (disparoParticulas != null)
            disparoParticulas.Stop();
    }

    void Update()
    {
        if (player == null) return;

        // Rotar hacia el player
        Vector3 direccion = (player.position - transform.position).normalized;
        direccion.y = 0f;

        if (direccion != Vector3.zero)
        {
            if (invertirRotacion)
                direccion = -direccion;

            Quaternion rotacionDeseada = Quaternion.LookRotation(direccion);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotacionDeseada, Time.deltaTime * velocidadRotacion);
        }

        // Detectar jugador
        float dist = Vector3.Distance(transform.position, player.position);
        if (!isCharging && dist <= detectRadius && HasLineOfSight())
        {
            StartCharging();
        }

        // Proceso de carga
        if (isCharging)
        {
            HandleCharging();
        }
    }

    void StartCharging()
    {
        isCharging = true;
        chargeTimer = 0f;

        if (chargeBallPrefab == null || firePoint == null)
        {
            Debug.LogError("❌ Falta asignar chargeBallPrefab o firePoint");
            return;
        }

        chargingBall = Instantiate(chargeBallPrefab, firePoint.position, firePoint.rotation, firePoint);
        chargingBall.transform.localScale = Vector3.zero;

        Debug.Log("⚡ Iniciando carga...");
    }

    void HandleCharging()
    {
        if (chargingBall == null) return;

        chargeTimer += Time.deltaTime;
        float t = Mathf.Clamp01(chargeTimer / chargeTime);
        chargingBall.transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one * maxScale, t);

        if (chargeTimer >= chargeTime)
        {
            ShootBall();
        }
    }

    void ShootBall()
    {
        if (chargingBall == null) return;

        chargingBall.transform.parent = null;

        Rigidbody rb = chargingBall.GetComponent<Rigidbody>();
        if (rb == null)
            rb = chargingBall.AddComponent<Rigidbody>();

        rb.isKinematic = false;
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        Vector3 dir = (player.position - firePoint.position).normalized;
        rb.velocity = dir * shootForce;

        Destroy(chargingBall, ballLifetime);

        // 🔥 Activar partículas SOLO en el momento del disparo
        if (disparoParticulas != null)
        {
            disparoParticulas.transform.position = firePoint.position;
            disparoParticulas.transform.rotation = firePoint.rotation;
            disparoParticulas.Play();
        }

        chargingBall = null;
        isCharging = false;
        chargeTimer = 0f;

        Debug.Log("💥 Bola disparada");
    }

    bool HasLineOfSight()
    {
        Vector3 dirToPlayer = (player.position - transform.position).normalized;
        float distToPlayer = Vector3.Distance(transform.position, player.position);

        if (Physics.Raycast(transform.position + Vector3.up, dirToPlayer, distToPlayer, obstacleMask))
        {
            return false;
        }
        return true;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectRadius);
    }
}
