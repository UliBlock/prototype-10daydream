using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Configuración del enemigo")]
    [Tooltip("Vida inicial del enemigo")]
    public int vida = 3;  // Vida editable desde el Inspector

    [Header("Tag que causa daño")]
    [Tooltip("Tag de los objetos que le hacen daño al enemigo")]
    public string tagQueDaña = "Objeto";

    private void OnTriggerEnter(Collider other)
    {
        // Si el objeto que colisiona tiene el tag correcto
        if (other.CompareTag(tagQueDaña))
        {
            vida -= 1; // Restamos 1 de vida
            Debug.Log("Vida del enemigo: " + vida);

            // Destruir el objeto que causó daño (opcional)
            Destroy(other.gameObject);

            // Si la vida llega a 0 o menos, destruimos al enemigo
            if (vida <= 0)
            {
                Destroy(gameObject); // Desaparece el enemigo
                Debug.Log("Enemigo destruido");
            }
        }
    }
}
