using UnityEngine;

public class DestroyEnemyOnHit : MonoBehaviour
{
    // Este método se llama cuando el objeto con este script colisiona con otro collider
    private void OnCollisionEnter(Collision collision)
    {
        // Verifica si el objeto que tocamos tiene el tag "Enemy"
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // Destruye al enemigo
            Destroy(collision.gameObject);

            // (Opcional) también puedes destruir este prefab si quieres
            // Destroy(gameObject);
        }
    }

    // Si usas triggers en lugar de colisiones físicas (isTrigger = true)
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            Destroy(other.gameObject);
            // Destroy(gameObject); // opcional
        }
    }
}
