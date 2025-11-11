using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CollectedPaperUI : MonoBehaviour
{
    public TMP_Text collectedText;    // Asignar en el Inspector (UI Text)
    public float displaySeconds = 3f;

    private Coroutine hideCoroutine;

    void Awake()
    {
        if (collectedText == null)
            collectedText = GetComponentInChildren<TMP_Text>() ?? FindAnyObjectByType<TMP_Text>();

        if (collectedText == null)
            Debug.LogWarning("CollectedPaperUI: no se encontró TMP_Text en los hijos ni en la escena. Asigna el componente en el Inspector.");

        //ocultar texto
        gameObject.SetActive(false);

    }

    public void ShowCollected(string message = "Recogiste Papel")
    {
        if (collectedText != null)
            collectedText.text = message;

        gameObject.SetActive(true);

        if (hideCoroutine != null) StopCoroutine(hideCoroutine);
        hideCoroutine = StartCoroutine(HideAfterSeconds(displaySeconds));
    }

    IEnumerator HideAfterSeconds(float t)
    {
        yield return new WaitForSeconds(t);
        gameObject.SetActive(false);
    }
}
