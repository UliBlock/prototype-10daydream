using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class TutorialAutoText : MonoBehaviour
{
    [Header("Mensajes del tutorial")]
    [TextArea(3, 5)]
    public string[] messages; // Lista de mensajes a mostrar
    public TextMeshProUGUI textMeshPro;
    public float delay = 0.05f; // Tiempo entre letras
    public float timePerMessage = 2f; // Tiempo que cada mensaje permanece completo en pantalla

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip typeSound;

    private int currentMessageIndex = 0;

    void Start()
    {
        textMeshPro.alignment = TextAlignmentOptions.Center;
        textMeshPro.text = "";
        ShowCurrentMessage();
    }

    void ShowCurrentMessage()
    {
        StopAllCoroutines();
        textMeshPro.text = messages[currentMessageIndex];
        textMeshPro.maxVisibleCharacters = 0;
        StartCoroutine(TypeText(messages[currentMessageIndex]));
    }

    IEnumerator TypeText(string message)
    {
        textMeshPro.ForceMeshUpdate();
        int totalChars = message.Length;

        for (int i = 0; i <= totalChars; i++)
        {
            textMeshPro.maxVisibleCharacters = i;

            if (i < totalChars && !char.IsWhiteSpace(message[i]) && typeSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(typeSound);
            }

            yield return new WaitForSeconds(delay);
        }

        // Esperar unos segundos con el texto completo en pantalla
        yield return new WaitForSeconds(timePerMessage);

        // Pasar al siguiente mensaje si hay
        if (currentMessageIndex < messages.Length - 1)
        {
            currentMessageIndex++;
            ShowCurrentMessage();
        }
        else
        {
            // Cuando no hay más mensajes, puedes ocultar el texto
            textMeshPro.text = "";
        }
    }
}
