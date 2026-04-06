using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarNivel : MonoBehaviour
{
    public void CambiarEscena(string nombre)
    {
        if (ControladorNiveles.instance != null)
        {
            ControladorNiveles.instance.AumentarNiveles();
        }
        SceneManager.LoadScene(nombre);
    }
}


