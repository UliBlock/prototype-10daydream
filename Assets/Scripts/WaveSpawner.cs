using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class Wave
{
    public GameObject[] enemies; // Enemigos de esta oleada
}

public class WaveSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public Transform[] spawnPoints; // Los puntos de spawn
    public GameObject spawnEffect; // Partículas al aparecer
    public float spawnDelay = 0.5f; // Tiempo entre efecto y enemigo

    [Header("Waves")]
    public Wave[] waves; // Todas las oleadas que quieras

    [Header("Barrier Settings")]
    public Transform[] barriers; // Array con las barreras que bajan
    public float barrierDownY = -2f; // Altura final cuando bajan
    public float barrierUpY = 2f; // Altura final cuando suben
    public float barrierSpeed = 2f; // Velocidad de movimiento de las barreras

    [Header("Exit Door")]
    public Transform exitDoor; // Puerta que se abrirá al terminar todas las oleadas
    public float exitDoorOpenY = 5f; // Altura final de la puerta abierta

    private int currentWave = 0;
    private List<GameObject> spawnedEnemies = new List<GameObject>();
    private bool waveStarted = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!waveStarted && other.CompareTag("Player"))
        {
            waveStarted = true;

            if (barriers.Length > 0)
            {
                // Baja todas las barreras simultáneamente
                foreach (Transform b in barriers)
                {
                    StartCoroutine(MoveObject(b, barrierDownY));
                }
            }

            StartCoroutine(StartWave(currentWave));
        }
    }

    private IEnumerator MoveObject(Transform obj, float targetY)
    {
        if (obj == null) yield break;

        Vector3 targetPos = new Vector3(obj.position.x, targetY, obj.position.z);
        while (Vector3.Distance(obj.position, targetPos) > 0.01f)
        {
            obj.position = Vector3.MoveTowards(obj.position, targetPos, barrierSpeed * Time.deltaTime);
            yield return null;
        }
    }

    private IEnumerator StartWave(int waveIndex)
    {
        if (waveIndex >= waves.Length)
        {
            // Todas las oleadas terminadas: abrir puerta y subir barreras
            if (exitDoor != null)
                StartCoroutine(MoveObject(exitDoor, exitDoorOpenY));

            if (barriers.Length > 0)
            {
                foreach (Transform b in barriers)
                {
                    StartCoroutine(MoveObject(b, barrierUpY));
                }
            }
            yield break;
        }

        Wave wave = waves[waveIndex];

        for (int i = 0; i < wave.enemies.Length; i++)
        {
            Transform spawnPoint = spawnPoints[i % spawnPoints.Length];

            // Partículas
            if (spawnEffect != null)
            {
                Instantiate(spawnEffect, spawnPoint.position, Quaternion.identity);
            }

            yield return new WaitForSeconds(spawnDelay);

            // Instanciamos enemigo
            GameObject enemy = Instantiate(wave.enemies[i], spawnPoint.position, Quaternion.identity);
            spawnedEnemies.Add(enemy);
        }

        // Esperar hasta que todos los enemigos sean destruidos
        while (spawnedEnemies.Count > 0)
        {
            spawnedEnemies.RemoveAll(e => e == null); // Limpiar enemigos destruidos
            yield return null;
        }

        // Pasar a la siguiente oleada
        currentWave++;
        StartCoroutine(StartWave(currentWave));
    }
}
