using UnityEngine;

public class PanelGane : MonoBehaviour
{
    public int respuestaCorrecta = 1; // Cambia esto al número correcto de tu respuesta 

    public GameObject panelFin; // ← el panel

    public void VerificarRespuesta(int respuestaJugador)
    {
        if (respuestaJugador == respuestaCorrecta)
        {
            Debug.Log("Correcto 🎉");
            MostrarPanel();
        }
        else
        {
            Debug.Log("Incorrecto ❌");
        }
    }

    void MostrarPanel()
    {
        panelFin.SetActive(true);
    }
} 

