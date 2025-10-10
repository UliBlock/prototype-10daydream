using UnityEngine;

public class ExplosionAlColisionar : MonoBehaviour
{
    public GameObject particulasExplosion; // Prefab de partículas
    public float tiempoAutoDestruccion = 1f;
    public AudioClip sonidoExplosion; // 🎵 Sonido de la explosión
    public float volumen = 1f;

    private bool fueLanzado = false;

    public void ActivarLanzamiento()
    {
        fueLanzado = true;
    }

    void OnCollisionEnter(Collision other)
    {
        if (!fueLanzado) return;

        // Revisar el objeto raíz en caso de que el collider esté en un hijo
        GameObject target = other.transform.root.gameObject;

        if (target.CompareTag("Enemy"))
        {
            Destroy(target);
            Debug.Log($"Enemy destruido: {target.name}");
        }

        if (particulasExplosion != null)
        {
            GameObject explosion = Instantiate(particulasExplosion, transform.position, Quaternion.identity);
            Destroy(explosion, tiempoAutoDestruccion);
        }

        if (sonidoExplosion != null)
        {
            AudioSource.PlayClipAtPoint(sonidoExplosion, transform.position, volumen);
        }

        Destroy(gameObject);
    }

}
