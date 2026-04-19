using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LetterAnimation : MonoBehaviour
{
    public Image image;
    public Button boton;

    private Vector3 originalScale;
    private Vector3 originalPosition;
    private Color originalColor;

    private bool yaUsada = false;

    void Awake()
    {
        originalScale = transform.localScale;
        originalPosition = transform.localPosition;

        if (image != null)
            originalColor = image.color;
    }

    // 🔥 SE LLAMA CUANDO TOCAN EL BOTÓN
    public void AlPresionar()
    {
        if (yaUsada) return;

        yaUsada = true;

        // 🔒 desactivar botón
        if (boton != null)
            boton.interactable = false;

        // 🎨 gris
        if (image != null)
            image.color = new Color(0.6f, 0.6f, 0.6f, 0.5f);

        // ✨ animación
        StartCoroutine(PopAnimacion());
    }

    IEnumerator PopAnimacion()
    {
        Vector3 bigger = originalScale * 1.2f;
        float time = 0;

        while (time < 0.1f)
        {
            transform.localScale = Vector3.Lerp(originalScale, bigger, time / 0.1f);
            time += Time.deltaTime;
            yield return null;
        }

        time = 0;

        while (time < 0.1f)
        {
            transform.localScale = Vector3.Lerp(bigger, originalScale, time / 0.1f);
            time += Time.deltaTime;
            yield return null;
        }

        transform.localScale = originalScale;
    }
}