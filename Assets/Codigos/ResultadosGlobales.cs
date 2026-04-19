using System.Collections.Generic;

public static class ResultadosGlobales
{
    // Totales acumulados
    public static int totalCorrectas = 0;
    public static int totalIncorrectas = 0;

    // Lista de errores de todos los niveles
    public static List<string> todosErrores = new List<string>();

    // Limpiar datos (usar al empezar una partida nueva)
    public static void Limpiar()
    {
        totalCorrectas = 0;
        totalIncorrectas = 0;
        todosErrores.Clear();
    }
}