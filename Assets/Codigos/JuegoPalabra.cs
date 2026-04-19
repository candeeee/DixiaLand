using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class JuegoPalabra : MonoBehaviour
{
    // ==============================
    // PALABRAS POR NIVEL
    // ==============================
    public string[] nivel1 = { "CASA" };
    public string[] nivel2 = { "PERRO", "MANOS" };
    public string[] nivel3 = { "PELOTA", "CONEJO" };

    // ==============================
    // CONTROL DEL JUEGO
    // ==============================
    int nivelActual = 1;
    int indicePalabra = 0;
    string palabraActual;
    int posicionActual = 0;

    // ==============================
    // RESULTADOS
    // ==============================
    int correctas = 0;
    int incorrectas = 0;

    string palabraJugador = "";
    List<string> errores = new List<string>();

    // ==============================
    // REFERENCIAS DE UNITY
    // ==============================
    public GameObject slotPrefab;
    public Transform slotsPanel;

    public Image[] slots;
    public TextMeshProUGUI[] letrasSlots;

    public PanelResultados panelFinal;

    public GameObject botonPrefab;
    public Transform letrasPanel;

    // ==============================
    // INICIO DEL JUEGO
    // ==============================
    void Start()
    {
        ResultadosGlobales.Limpiar();
        CargarPalabra();
    }

    // ==============================
    // CUANDO EL JUGADOR TOCA UNA LETRA
    // ==============================
    public void SeleccionarLetra(string letra)
    {
        if (posicionActual >= palabraActual.Length)
            return;

        letrasSlots[posicionActual].text = letra;

        palabraJugador += letra;

        if (letra == palabraActual[posicionActual].ToString())
        {
            slots[posicionActual].color = new Color(0.6f, 1f, 0.6f);
        }
        else
        {
            slots[posicionActual].color = new Color(1f, 0.5f, 0.5f);
        }

        posicionActual++;

        if (posicionActual == palabraActual.Length)
        {
            Invoke("MostrarResultado", 0.5f);
        }
    }

    // ==============================
    // VERIFICAR PALABRA
    // ==============================
    bool VerificarPalabra()
    {
        return palabraJugador == palabraActual;
    }

    // ==============================
    // CUANDO TERMINA UNA PALABRA
    // ==============================
    void MostrarResultado()
    {
        bool esCorrecta = VerificarPalabra();

        if (esCorrecta)
        {
            correctas++;
        }
        else
        {
            incorrectas++;
            errores.Add(palabraJugador + " -> " + palabraActual);
        }

        palabraJugador = "";

        if (nivelActual == 1)
        {
            nivelActual = 2;
            indicePalabra = 0;
        }
        else if (nivelActual == 2)
        {
            indicePalabra++;

            if (indicePalabra >= nivel2.Length)
            {
                nivelActual = 3;
                indicePalabra = 0;
            }
        }
        else if (nivelActual == 3)
        {
            indicePalabra++;

            if (indicePalabra >= nivel3.Length)
            {
                panelFinal.MostrarResultados(correctas, incorrectas, errores);
                return;
            }
        }

        CargarPalabra();
    }

    // ==============================
    // CARGAR PALABRA
    // ==============================
    void CargarPalabra()
    {
        if (nivelActual == 1)
            palabraActual = nivel1[indicePalabra];
        else if (nivelActual == 2)
            palabraActual = nivel2[indicePalabra];
        else if (nivelActual == 3)
            palabraActual = nivel3[indicePalabra];

        PrepararSlots();
        CrearBotonesLetras();
    }

    // ==============================
    // CREAR SLOTS
    // ==============================
    void PrepararSlots()
    {
        foreach (Transform child in slotsPanel)
            Destroy(child.gameObject);

        letrasSlots = new TextMeshProUGUI[palabraActual.Length];
        slots = new Image[palabraActual.Length];

        for (int i = 0; i < palabraActual.Length; i++)
        {
            GameObject nuevoSlot = Instantiate(slotPrefab, slotsPanel);
            slots[i] = nuevoSlot.GetComponent<Image>();
            letrasSlots[i] = nuevoSlot.GetComponentInChildren<TextMeshProUGUI>();
        }

        posicionActual = 0;
    }

    // ==============================
    // CREAR BOTONES (🔥 MODIFICADO)
    // ==============================
    void CrearBotonesLetras()
    {
        foreach (Transform child in letrasPanel)
            Destroy(child.gameObject);

        string[] letrasDesordenadas = MezclarLetras(palabraActual);

        for (int i = 0; i < letrasDesordenadas.Length; i++)
        {
            GameObject boton = Instantiate(botonPrefab, letrasPanel);

            TextMeshProUGUI textoBoton = boton.GetComponentInChildren<TextMeshProUGUI>();
            textoBoton.text = letrasDesordenadas[i];

            string letra = letrasDesordenadas[i];

            Button btn = boton.GetComponent<Button>();
            LetterAnimation anim = boton.GetComponent<LetterAnimation>();

            btn.onClick.AddListener(() =>
            {
                anim.AlPresionar();      // 🔥 animación + bloqueo
                SeleccionarLetra(letra); // 🔤 tu lógica original
            });
        }
    }

    // ==============================
    // MEZCLAR LETRAS
    // ==============================
    string[] MezclarLetras(string palabra)
    {
        char[] letras = palabra.ToCharArray();
        System.Random rnd = new System.Random();

        for (int i = 0; i < letras.Length; i++)
        {
            int j = rnd.Next(i, letras.Length);
            char temp = letras[i];
            letras[i] = letras[j];
            letras[j] = temp;
        }

        string[] resultado = new string[letras.Length];
        for (int i = 0; i < letras.Length; i++)
            resultado[i] = letras[i].ToString();

        return resultado;
    }
}