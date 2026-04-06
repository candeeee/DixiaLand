using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class JuegoPalabra : MonoBehaviour
{
    // ==============================
    // 📚 PALABRAS POR NIVEL
    // ==============================
    public string[] nivel1 = { "CASA" };               // Nivel 1: 4 letras
    public string[] nivel2 = { "PERRO", "MANOS" };     // Nivel 2: 5 letras
    public string[] nivel3 = { "PELOTA", "VENTANA" };  // Nivel 3: 6-7 letras

    // ==============================
    // 🧠 CONTROL DEL JUEGO
    // ==============================
    int nivelActual = 1;
    int indicePalabra = 0;
    string palabraActual;
    int posicionActual = 0;

    // ==============================
    // 🎮 REFERENCIAS DE UNITY
    // ==============================
    public GameObject slotPrefab;       // Prefab de slot (Image + Text)
    public Transform slotsPanel;        // Panel donde se instancian los slots

    public Image[] slots;               // Fondo de cada slot
    public TextMeshProUGUI[] letrasSlots; // Texto de cada slot

    public GameObject panelFinal;       // Panel que aparece al terminar el juego

    public GameObject botonPrefab;      // Prefab de botón con TextMeshPro
    public Transform letrasPanel;       // Panel donde se crean los botones de letras

    // ==============================
    // 🚀 INICIO DEL JUEGO
    // ==============================
    void Start()
    {
        CargarPalabra();
    }

    // ==============================
    // 🔤 CUANDO EL JUGADOR TOCA UNA LETRA
    // ==============================
    public void SeleccionarLetra(string letra)
    {
        if (posicionActual >= palabraActual.Length)
            return;

        letrasSlots[posicionActual].text = letra;

        if (letra == palabraActual[posicionActual].ToString())
        {
            slots[posicionActual].color = new Color(0.6f, 1f, 0.6f); // Verde
        }
        else
        {
            slots[posicionActual].color = new Color(1f, 0.5f, 0.5f);   // Rojo
        }

        posicionActual++;

        if (posicionActual == palabraActual.Length)
        {
            Invoke("MostrarResultado", 0.5f);
        }
    }

    // ==============================
    // ✅ VERIFICAR SI LA PALABRA ES CORRECTA
    // ==============================
    bool VerificarPalabra()
    {
        string resultado = "";
        foreach (TextMeshProUGUI t in letrasSlots)
            resultado += t.text;

        return resultado == palabraActual;
    }

    // ==============================
    // 🔁 CUANDO TERMINA UNA PALABRA
    // ==============================
    void MostrarResultado()
    {
        if (VerificarPalabra())
        {
            // Avanzar al siguiente nivel o palabra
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
                panelFinal.SetActive(true);
                return;
            }

            CargarPalabra();
        }
        else
        {
            Debug.Log("Intentar de nuevo");
        }
    }

    // ==============================
    // 🔤 CARGAR PALABRA SEGÚN NIVEL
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
    // 🧱 CREAR SLOTS DINÁMICOS
    // ==============================
    void PrepararSlots()
    {
        // Borra los slots anteriores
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
    // 🔀 MEZCLAR LETRAS Y CREAR BOTONES
    // ==============================
    void CrearBotonesLetras()
    {
        // Borra botones anteriores
        foreach (Transform child in letrasPanel)
            Destroy(child.gameObject);

        string[] letrasDesordenadas = MezclarLetras(palabraActual);

        for (int i = 0; i < letrasDesordenadas.Length; i++)
        {
            GameObject boton = Instantiate(botonPrefab, letrasPanel);
            TextMeshProUGUI textoBoton = boton.GetComponentInChildren<TextMeshProUGUI>();
            textoBoton.text = letrasDesordenadas[i];

            string letra = letrasDesordenadas[i]; // captura local para listener
            boton.GetComponent<Button>().onClick.AddListener(() => SeleccionarLetra(letra));
        }
    }

    // ==============================
    // 🔀 FUNCION PARA MEZCLAR LETRAS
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