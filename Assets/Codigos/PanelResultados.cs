using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class PanelResultados : MonoBehaviour
{
    public GameObject panelFin;
    public TextMeshProUGUI textoResultado;

    public int numeroNivel;

    public void MostrarResultados(int correctas, int incorrectas, List<string> errores)
    {
        Debug.Log("MOSTRANDO PANEL");

        // 🔹 Guardar resultados globales
        ResultadosGlobales.totalCorrectas += correctas;
        ResultadosGlobales.totalIncorrectas += incorrectas;

        foreach (string error in errores)
        {
            ResultadosGlobales.todosErrores.Add("Nivel " + numeroNivel + ": " + error);
        }

        // 🚫 Niveles 1–5 → pasar automáticamente
        if (numeroNivel < 6)
        {
            StartCoroutine(PasarAlSiguienteNivel());
            return;
        }

        // 🔥 Nivel 6 → mostrar panel final
        panelFin.SetActive(true);
        StartCoroutine(AnimacionEntrada());

        string resultado = "";

        resultado += "RESULTADOS FINALES\n\n";
        resultado += "Correctas totales: " + ResultadosGlobales.totalCorrectas + "\n";
        resultado += "Incorrectas totales: " + ResultadosGlobales.totalIncorrectas + "\n\n";

        if (ResultadosGlobales.todosErrores.Count > 0)
        {
            resultado += "Correcciones:\n";

            foreach (string error in ResultadosGlobales.todosErrores)
            {
                resultado += error + "\n";
            }
        }
        else
        {
            resultado += "Perfecto! No hubo errores en todo el juego 🎉";
        }

        textoResultado.text = resultado;
    }

    // 🔹 Corrutina para pasar de nivel automáticamente
    IEnumerator PasarAlSiguienteNivel()
    {
        yield return new WaitForSeconds(1.5f);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    // 🔹 Animación del panel
    IEnumerator AnimacionEntrada()
    {
        panelFin.transform.localScale = Vector3.zero;

        float tiempo = 0;
        float duracion = 0.3f;

        while (tiempo < duracion)
        {
            panelFin.transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, tiempo / duracion);
            tiempo += Time.deltaTime;
            yield return null;
        }

        panelFin.transform.localScale = Vector3.one;
    }

    // 🔹 Botón (solo se usa en nivel 6)
    public void SiguienteNivel()
    {
        Debug.Log("Fin del juego");
        // Acá después podés volver al menú si querés
    }
}