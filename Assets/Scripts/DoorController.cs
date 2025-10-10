using System.Collections.Generic;
using UnityEngine;

public class DoorController : MonoBehaviour
{
    [Header("Enemigos que controlan esta puerta")]
    public List<GameObject> enemigos;

    [Header("Puerta a mover")]
    public Transform puerta;

    [Header("Parámetros de animación")]
    public float alturaSubida = 5f;
    public float velocidad = 2f;

    private bool abriendo = false;

    void Update()
    {
        // Limpia la lista de enemigos destruidos
        enemigos.RemoveAll(e => e == null);

        // Si ya no quedan enemigos, abre la puerta
        if (enemigos.Count == 0 && !abriendo)
        {
            abriendo = true;
            StartCoroutine(SubirPuerta());
        }
    }

    private System.Collections.IEnumerator SubirPuerta()
    {
        Vector3 posInicial = puerta.position;
        Vector3 posFinal = posInicial + Vector3.up * alturaSubida;

        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * velocidad;
            puerta.position = Vector3.Lerp(posInicial, posFinal, t);
            yield return null;
        }
    }
}
