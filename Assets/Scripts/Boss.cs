using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class BossIntroTrigger : MonoBehaviour
{
    [Header("=== Boss Settings ===")]
    public Transform boss;
    public Vector3 targetPosition;
    public Vector3 startPosition;
    public float moveSpeed = 5f;
    public AudioClip bossLaughClip;
    public float laughVolume = 1f;

    [Header("=== UI Settings ===")]
    public CanvasGroup whiteScreen;
    public CanvasGroup blackScreen;
    public TextMeshProUGUI bossNameText;
    public string bossName = "THE RADIANCE";
    public float fadeSpeed = 2f;
    public float displayTime = 2f;
    public float textFadeSpeed = 2f;

    [Header("=== Audio Settings ===")]
    public AudioSource finalMusic;
    public float fadeOutDuration = 2f;
    public float fadeInDuration = 1.5f;
    public AudioSource[] introSounds;

    [Header("=== Camera Settings ===")]
    public Transform playerCamera;
    public MonoBehaviour cameraController;
    public float cameraLookSpeed = 2f;

    [Header("=== Player Settings ===")]
    public MonoBehaviour playerController;
    public Transform playerTransform;

    [Header("=== Barrier Settings ===")]
    public Transform[] barriers;
    public Vector3 barrierOffset = new Vector3(0, -5, 0);
    public float barrierSpeed = 2f;

    [Header("=== Boss Head Settings ===")]
    public Transform bossHead;
    public float headIdleAmplitude = 0.5f;
    public float headIdleSpeed = 2f;

    [Header("=== Boss Arm Settings ===")]
    public Transform leftArm;
    public Transform rightArm;
    public float armRotationAmplitude = 5f;
    public float armRotationSpeed = 2f;

    [Header("=== Attack 1 Settings ===")]
    public Transform spawnPoint;
    public GameObject[] enemyPrefabs;
    public float armAttackAmplitude = 10f;
    public float armAttackSpeed = 5f;
    public float attackDuration = 1f;
    public float attackStartDelay = 2f;
    public float enemySeparation = 2f;

    [Header("=== Attack 2 Settings ===")]
    public GameObject lightningIndicatorPrefab;
    public GameObject lightningPrefab;
    public AudioClip warningSound;
    public float warningTime = 1.0f;
    public float lightningSpawnHeight = 10f;
    public float attack2Duration = 5f;
    public float indicatorInterval = 0.5f;
    public float armCircleSpeed = 5f;
    public float armCircleAmplitude = 15f;

    [Header("=== Attack 3 Settings ===")]
    public GameObject energyBallPrefab;
    public Transform ballSpawnPoint;
    public float headRotationSpeed = 180f;
    public float preAttackDelay = 1f;
    public float timeBetweenBalls = 0.3f;
    public float ballShootForce = 20f;

    [Header("=== Phase Settings ===")]
    public int attacksPerWave = 5;
    public int totalWaves = 3;
    public int enemiesPerWave = 4;
    public AudioClip bossDeathSound;
    public ParticleSystem bossDeathParticles;
    public string endSceneName = "Final";

    private bool sequenceStarted = false;
    private List<GameObject> spawnedEnemies = new List<GameObject>();
    private int attackCount = 0;
    private int wavesCleared = 0;

    private void Start()
    {
        if (whiteScreen != null) whiteScreen.alpha = 0;
        if (blackScreen != null) blackScreen.alpha = 0;
        if (bossNameText != null) bossNameText.alpha = 0;
        if (finalMusic != null) finalMusic.volume = 0f;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!sequenceStarted && other.CompareTag("Player"))
        {
            sequenceStarted = true;
            StartCoroutine(BossIntroSequence());
        }
    }

    private IEnumerator BossIntroSequence()
    {
        if (cameraController != null) cameraController.enabled = false;
        if (playerController != null) playerController.enabled = false;

        // 🔊 Risa mientras se mueve el boss
        if (bossLaughClip != null)
            AudioSource.PlayClipAtPoint(bossLaughClip, boss.position, laughVolume);

        if (introSounds != null)
        {
            foreach (var sound in introSounds)
                if (sound != null)
                    sound.Play();
        }

        StartCoroutine(FadeOutAllAudio());
        if (barriers != null && barriers.Length > 0)
            StartCoroutine(LowerBarriers());
        yield return StartCoroutine(LookAtBoss());

        while (Vector3.Distance(boss.position, targetPosition) > 0.05f)
        {
            boss.position = Vector3.MoveTowards(boss.position, targetPosition, moveSpeed * Time.deltaTime);
            yield return null;
        }

        yield return StartCoroutine(ShowBossTitleWithFade());

        yield return new WaitForSeconds(attackStartDelay);
        if (cameraController != null) cameraController.enabled = true;
        if (playerController != null) playerController.enabled = true;

        if (bossHead != null)
            StartCoroutine(BossHeadIdle(bossHead));

        if (leftArm != null)
            StartCoroutine(ArmsIdle(leftArm));
        if (rightArm != null)
            StartCoroutine(ArmsIdle(rightArm));

        StartCoroutine(RandomAttackLoop());
    }

    private IEnumerator ShowBossTitleWithFade()
    {
        if (whiteScreen == null || bossNameText == null) yield break;
        if (finalMusic != null)
        {
            finalMusic.Play();
            StartCoroutine(FadeIn(finalMusic, fadeInDuration));
        }

        while (whiteScreen.alpha < 1f)
        {
            whiteScreen.alpha += Time.deltaTime * fadeSpeed;
            yield return null;
        }
        bossNameText.text = bossName;
        while (bossNameText.alpha < 1f)
        {
            bossNameText.alpha += Time.deltaTime * textFadeSpeed;
            yield return null;
        }
        yield return new WaitForSeconds(displayTime);
        while (whiteScreen.alpha > 0f || bossNameText.alpha > 0f)
        {
            whiteScreen.alpha -= Time.deltaTime * fadeSpeed;
            bossNameText.alpha -= Time.deltaTime * textFadeSpeed;
            yield return null;
        }
        bossNameText.text = "";
    }

    private IEnumerator FadeOutAllAudio()
    {
        AudioSource[] allSources = FindObjectsOfType<AudioSource>();
        float startTime = Time.time;
        float[] startVolumes = new float[allSources.Length];
        for (int i = 0; i < allSources.Length; i++) startVolumes[i] = allSources[i].volume;
        while (Time.time < startTime + fadeOutDuration)
        {
            float t = (Time.time - startTime) / fadeOutDuration;
            for (int i = 0; i < allSources.Length; i++)
                if (allSources[i] != null && allSources[i] != finalMusic)
                    allSources[i].volume = Mathf.Lerp(startVolumes[i], 0f, t);
            yield return null;
        }
        foreach (var s in allSources)
            if (s != null && s != finalMusic) s.volume = 0f;
    }

    private IEnumerator FadeIn(AudioSource audioSource, float duration)
    {
        float startTime = Time.time;
        audioSource.volume = 0f;
        while (Time.time < startTime + duration)
        {
            float t = (Time.time - startTime) / duration;
            audioSource.volume = Mathf.Lerp(0f, 1f, t);
            yield return null;
        }
        audioSource.volume = 1f;
    }

    private IEnumerator BossHeadIdle(Transform head)
    {
        Vector3 startPos = head.localPosition;
        float timer = 0f;
        while (true)
        {
            timer += Time.deltaTime * headIdleSpeed;
            float newY = startPos.y + Mathf.Sin(timer) * headIdleAmplitude;
            head.localPosition = new Vector3(startPos.x, newY, startPos.z);
            yield return null;
        }
    }

    private IEnumerator ArmsIdle(Transform arm)
    {
        Vector3 startRot = arm.localEulerAngles;
        float timer = 0f;
        while (true)
        {
            timer += Time.deltaTime * armRotationSpeed;
            float rotX = startRot.x + Mathf.Sin(timer) * armRotationAmplitude;
            arm.localEulerAngles = new Vector3(rotX, startRot.y, startRot.z);
            yield return null;
        }
    }

    private IEnumerator RandomAttackLoop()
    {
        while (true)
        {
            int choice = Random.Range(0, 3);
            if (choice == 0)
                yield return StartCoroutine(Attack1());
            else if (choice == 1)
                yield return StartCoroutine(Attack2());
            else
                yield return StartCoroutine(Attack3());

            attackCount++;
            if (attackCount % attacksPerWave == 0)
                yield return StartCoroutine(SpawnEnemyWave());

            if (wavesCleared >= totalWaves)
            {
                yield return StartCoroutine(BossDefeatSequence());
                yield break;
            }

            yield return new WaitForSeconds(Random.Range(1f, 3f));
        }
    }

    // === ATAQUE 1 ===
    private IEnumerator Attack1()
    {
        // 👇 NUEVO: animación previa — brazos de lado a lado
        if (leftArm != null && rightArm != null)
            yield return StartCoroutine(SwayArmsSideToSide());

        if (enemyPrefabs.Length == 0 || spawnPoint == null) yield break;
        Vector3 leftPos = spawnPoint.position + spawnPoint.right * -enemySeparation;
        Vector3 rightPos = spawnPoint.position + spawnPoint.right * enemySeparation;

        GameObject e1 = Instantiate(enemyPrefabs[Random.Range(0, enemyPrefabs.Length)], leftPos, Quaternion.identity);
        GameObject e2 = Instantiate(enemyPrefabs[Random.Range(0, enemyPrefabs.Length)], rightPos, Quaternion.identity);
        spawnedEnemies.Add(e1);
        spawnedEnemies.Add(e2);

        yield return new WaitForSeconds(2f);
    }

    // === ATAQUE 2 ===
    private IEnumerator Attack2()
    {
        // 👇 NUEVO: animación previa — brazos alternando arriba y abajo
        if (leftArm != null && rightArm != null)
            yield return StartCoroutine(AlternateArmsUpDown());

        if (lightningIndicatorPrefab == null || lightningPrefab == null) yield break;
        float timer = 0f;
        float indicatorTimer = 0f;
        while (timer < attack2Duration)
        {
            timer += Time.deltaTime;
            indicatorTimer += Time.deltaTime;
            if (indicatorTimer >= indicatorInterval)
            {
                indicatorTimer = 0f;
                Vector3 playerPos = playerTransform.position;
                if (Physics.Raycast(playerPos + Vector3.up * 5f, Vector3.down, out RaycastHit hit, 10f))
                {
                    Vector3 spawnPos = hit.point;
                    Quaternion flatRot = Quaternion.Euler(90f, 0f, 0f);
                    GameObject quad = Instantiate(lightningIndicatorPrefab, spawnPos, flatRot);
                    if (warningSound != null)
                        AudioSource.PlayClipAtPoint(warningSound, spawnPos);
                    StartCoroutine(FallLightningWithQuad(spawnPos, quad));
                }
            }
            yield return null;
        }
    }

    private IEnumerator FallLightningWithQuad(Vector3 position, GameObject quad)
    {
        yield return new WaitForSeconds(warningTime);
        if (lightningPrefab != null)
        {
            Vector3 spawnPos = position + Vector3.up * lightningSpawnHeight;
            GameObject lightning = Instantiate(lightningPrefab, spawnPos, Quaternion.identity);
            float fallTime = 0.3f;
            float elapsed = 0f;
            while (elapsed < fallTime)
            {
                elapsed += Time.deltaTime;
                lightning.transform.position = Vector3.Lerp(spawnPos, position, elapsed / fallTime);
                yield return null;
            }
            Destroy(lightning, 0.5f);
        }
        if (quad != null) Destroy(quad);
    }

    private IEnumerator Attack3()
    {
        if (bossHead == null || energyBallPrefab == null || ballSpawnPoint == null) yield break;
        yield return new WaitForSeconds(preAttackDelay);

        float rotation = 0f;
        float fullRotation = 360f;
        float elapsed = 0f;

        StartCoroutine(FireRafaga());

        while (elapsed < fullRotation / headRotationSpeed)
        {
            elapsed += Time.deltaTime;
            rotation = elapsed * headRotationSpeed;
            bossHead.localRotation = Quaternion.Euler(rotation, 0f, 0f);
            yield return null;
        }

        bossHead.localRotation = Quaternion.identity;
    }

    private IEnumerator FireRafaga()
    {
        for (int i = 0; i < 3; i++)
        {
            GameObject ball = Instantiate(energyBallPrefab, ballSpawnPoint.position, ballSpawnPoint.rotation);
            Rigidbody rb = ball.GetComponent<Rigidbody>();
            if (rb == null) rb = ball.AddComponent<Rigidbody>();
            rb.useGravity = false;
            Vector3 dir = (playerTransform.position - ballSpawnPoint.position).normalized;
            rb.velocity = dir * ballShootForce;
            yield return new WaitForSeconds(timeBetweenBalls);
        }
    }

    // === NUEVAS CORRUTINAS DE BRAZOS ===
    private IEnumerator SwayArmsSideToSide()
    {
        float duration = 1.2f;
        float timer = 0f;
        Vector3 leftStart = leftArm.localEulerAngles;
        Vector3 rightStart = rightArm.localEulerAngles;

        while (timer < duration)
        {
            timer += Time.deltaTime * armAttackSpeed;
            float sway = Mathf.Sin(timer * Mathf.PI * 2f) * armAttackAmplitude;

            leftArm.localEulerAngles = new Vector3(leftStart.x, leftStart.y, leftStart.z + sway);
            rightArm.localEulerAngles = new Vector3(rightStart.x, rightStart.y, rightStart.z - sway);
            yield return null;
        }

        leftArm.localEulerAngles = leftStart;
        rightArm.localEulerAngles = rightStart;
    }

    private IEnumerator AlternateArmsUpDown()
    {
        float duration = 1.2f;
        float timer = 0f;
        Vector3 leftStart = leftArm.localEulerAngles;
        Vector3 rightStart = rightArm.localEulerAngles;

        while (timer < duration)
        {
            timer += Time.deltaTime * armAttackSpeed;
            float lift = Mathf.Sin(timer * Mathf.PI * 2f) * (armAttackAmplitude * 1.5f);

            leftArm.localEulerAngles = new Vector3(leftStart.x + lift, leftStart.y, leftStart.z);
            rightArm.localEulerAngles = new Vector3(rightStart.x - lift, rightStart.y, rightStart.z);
            yield return null;
        }

        leftArm.localEulerAngles = leftStart;
        rightArm.localEulerAngles = rightStart;
    }

    // === RESTO IGUAL ===
    private IEnumerator SpawnEnemyWave()
    {
        for (int i = 0; i < enemiesPerWave; i++)
        {
            Vector3 offset = new Vector3(Random.Range(-5f, 5f), 0, Random.Range(-5f, 5f));
            GameObject enemy = Instantiate(enemyPrefabs[Random.Range(0, enemyPrefabs.Length)], spawnPoint.position + offset, Quaternion.identity);
            spawnedEnemies.Add(enemy);
        }

        while (spawnedEnemies.Exists(e => e != null))
            yield return null;

        wavesCleared++;
    }

    private IEnumerator BossDefeatSequence()
    {
        if (bossDeathSound != null)
            AudioSource.PlayClipAtPoint(bossDeathSound, boss.position);

        if (bossDeathParticles != null)
            bossDeathParticles.Play();

        float fadeTime = 2f;
        Renderer[] rends = boss.GetComponentsInChildren<Renderer>();
        float elapsed = 0f;
        while (elapsed < fadeTime)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeTime);
            foreach (var r in rends)
                if (r.material.HasProperty("_Color"))
                    r.material.color = new Color(r.material.color.r, r.material.color.g, r.material.color.b, alpha);
            yield return null;
        }

        while (Vector3.Distance(boss.position, startPosition) > 0.05f)
        {
            boss.position = Vector3.MoveTowards(boss.position, startPosition, moveSpeed * Time.deltaTime);
            yield return null;
        }

        yield return StartCoroutine(PlayerFadeOutAndEnd());
    }

    private IEnumerator PlayerFadeOutAndEnd()
    {
        if (blackScreen == null) yield break;
        blackScreen.alpha = 0;

        while (blackScreen.alpha < 1f)
        {
            blackScreen.alpha += Time.deltaTime * 0.8f;
            yield return null;
        }

        yield return new WaitForSeconds(1.5f);
        SceneManager.LoadScene(endSceneName);
    }

    private IEnumerator LowerBarriers()
    {
        foreach (Transform barrier in barriers)
        {
            if (barrier == null) continue;
            Vector3 startPos = barrier.position;
            Vector3 endPos = startPos + barrierOffset;
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * barrierSpeed;
                barrier.position = Vector3.Lerp(startPos, endPos, t);
                yield return null;
            }
        }
    }

    private IEnumerator LookAtBoss()
    {
        if (playerCamera == null || boss == null) yield break;
        Quaternion initRot = playerCamera.rotation;
        Quaternion targetRot = Quaternion.LookRotation(boss.position - playerCamera.position);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * cameraLookSpeed;
            playerCamera.rotation = Quaternion.Slerp(initRot, targetRot, t);
            yield return null;
        }
    }
}
