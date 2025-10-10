using UnityEngine;

public class ControlGlobalLuces : MonoBehaviour
{
    public Color colorNormal = Color.white;
    public Color colorAlerta = Color.red;
    public float velocidadCambio = 2f; // Velocidad del parpadeo

    private Light[] todasLasLuces;

    void Start()
    {
        // Encuentra todas las luces de la escena
        todasLasLuces = FindObjectsOfType<Light>();
    }

    void Update()
    {
        if (todasLasLuces == null || todasLasLuces.Length == 0) return;

        // Calculamos interpolación (sincronizado)
        float t = (Mathf.Sin(Time.time * velocidadCambio) + 1f) / 2f;

        foreach (Light luz in todasLasLuces)
        {
            if (luz != null)
            {
                luz.color = Color.Lerp(colorNormal, colorAlerta, t);
            }
        }
    }
}
