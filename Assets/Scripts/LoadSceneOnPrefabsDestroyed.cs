using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadSceneOnPrefabsDestroyed : MonoBehaviour
{
    [Header("Prefabs a vigilar (instancias en escena)")]
    public List<GameObject> objectsToWatch = new List<GameObject>();

    [Header("Transición de escena")]
    public string nextScene;
    public float fadeDuration = 1f;
    public Image fadeImage;

    private bool isTransitioning = false;

    void Start()
    {
        if (fadeImage != null)
            fadeImage.color = new Color(0, 0, 0, 0);
    }

    void Update()
    {
        if (!isTransitioning && AllDestroyed())
        {
            StartCoroutine(TransitionToNextScene());
        }
    }

    bool AllDestroyed()
    {
        // Si alguno aún existe, devuelve false
        foreach (var obj in objectsToWatch)
        {
            if (obj != null)
                return false;
        }
        return true;
    }

    System.Collections.IEnumerator TransitionToNextScene()
    {
        isTransitioning = true;

        if (fadeImage != null)
        {
            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.Clamp01(elapsed / fadeDuration);
                fadeImage.color = new Color(0, 0, 0, alpha);
                yield return null;
            }
        }

        if (!string.IsNullOrEmpty(nextScene))
        {
            SceneManager.LoadScene(nextScene);
        }
    }
}
