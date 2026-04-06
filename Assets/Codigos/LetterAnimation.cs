using System.Collections;
using UnityEngine;
using UnityEngine.UI; // 🧩 Necesario para manejar colores en UI (Image)

public class LetterAnimation : MonoBehaviour
{
    public Image image; // 🎨 Referencia a la imagen del botón/letra

    private Vector3 originalScale; // 📏 Guarda el tamaño original
    private Vector3 originalPosition; // 📍 Guarda la posición original
    private Color originalColor; // 🎨 Guarda el color original

    void Awake()
    {
        originalScale = transform.localScale; // 📏 Guardamos el tamaño inicial
        originalPosition = transform.localPosition; // 📍 Guardamos la posición inicial

        if (image != null)
            originalColor = image.color; // 🎨 Guardamos el color original
    }

    // 🟢 ANIMACIÓN DE CORRECTO (Bounce + verde)
    public IEnumerator CorrectAnimation()
    {
        Vector3 biggerScale = originalScale * 1.2f; // 🔍 Tamaño un poco más grande

        float duration = 0.1f; // ⏱ Tiempo de animación
        float time = 0;

        // 🎨 Cambiamos a verde
        if (image != null)
            image.color = Color.green;

        // ⬆️ Agrandar
        while (time < duration)
        {
            transform.localScale = Vector3.Lerp(originalScale, biggerScale, time / duration); // 🔄 Interpolación suave
            time += Time.deltaTime; // ⏱ Avanza el tiempo
            yield return null; // ⏭ Espera al siguiente frame
        }

        time = 0;

        // ⬇️ Volver al tamaño original
        while (time < duration)
        {
            transform.localScale = Vector3.Lerp(biggerScale, originalScale, time / duration); // 🔄 Vuelve suavemente
            time += Time.deltaTime;
            yield return null;
        }

        transform.localScale = originalScale; // 📏 Asegura tamaño exacto

        yield return new WaitForSeconds(0.1f); // ⏳ Pequeña pausa

        // 🎨 Volver al color original
        if (image != null)
            image.color = originalColor;
    }

    // 🔴 ANIMACIÓN DE ERROR (Shake + rojo)
    public IEnumerator IncorrectAnimation()
    {
        float duration = 0.2f; // ⏱ Duración del shake
        float strength = 10f; // 💥 Intensidad del movimiento

        float time = 0;

        // 🎨 Cambiamos a rojo
        if (image != null)
            image.color = Color.red;

        while (time < duration)
        {
            float offsetX = Random.Range(-1f, 1f) * strength; // 🎲 Movimiento aleatorio izquierda/derecha
            transform.localPosition = originalPosition + new Vector3(offsetX, 0, 0); // 📍 Aplicamos el movimiento

            time += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalPosition; // 📍 Volvemos a posición original

        yield return new WaitForSeconds(0.1f); // ⏳ Pequeña pausa

        // 🎨 Volver al color original
        if (image != null)
            image.color = originalColor;
    }
}