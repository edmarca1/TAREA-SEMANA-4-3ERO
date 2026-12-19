namespace SGTM.Interfaz;

/// <summary>
/// Utilidades de presentación: encabezados, mensajes, lectura de datos y tablas.
/// </summary>
public static class Pantalla
{
    private const int Ancho = 78;

    /// <summary>Palabra con la que el usuario abandona la operación actual.</summary>
    public const string PalabraCancelar = "cancelar";

    public static void Encabezado(string titulo)
    {
        // Si la salida se redirige a un archivo no existe pantalla que limpiar.
        if (!Console.IsOutputRedirected)
        {
            Console.Clear();
        }

        string linea = new string('=', Ancho);
        Console.WriteLine(linea);
        Console.WriteLine(Centrar("SISTEMA DE GESTIÓN DE TURNOS MÉDICOS (SGTM)"));
        Console.WriteLine(Centrar(titulo));
        Console.WriteLine(linea);
        Console.WriteLine();
    }

    public static void Subtitulo(string texto)
    {
        Console.WriteLine();
        Console.WriteLine(texto);
        Console.WriteLine(new string('-', texto.Length));
    }

    public static void Exito(string mensaje)
    {
        EscribirEnColor("[OK] " + mensaje, ConsoleColor.Green);
    }

    public static void Error(string mensaje)
    {
        EscribirEnColor("[ERROR] " + mensaje, ConsoleColor.Red);
    }

    public static void Aviso(string mensaje)
    {
        EscribirEnColor("[AVISO] " + mensaje, ConsoleColor.Yellow);
    }

    public static void Pausa()
    {
        Console.WriteLine();
        Console.Write("Presione ENTER para volver al menú...");
        LeerLinea();
    }

    /// <summary>Muestra una etiqueta y devuelve lo que escribe el usuario.</summary>
    /// <exception cref="OperationCanceledException">Si el usuario escribe "cancelar".</exception>
    public static string Pedir(string etiqueta)
    {
        Console.Write(etiqueta + ": ");
        string texto = LeerLinea();

        if (texto.Trim().Equals(PalabraCancelar, StringComparison.OrdinalIgnoreCase))
        {
            throw new OperationCanceledException();
        }

        return texto;
    }

    private static string LeerLinea()
    {
        // ReadLine devuelve null cuando la entrada se cierra (por ejemplo, con Ctrl+Z).
        string? texto = Console.ReadLine();
        if (texto == null)
        {
            throw new EndOfStreamException("La entrada de datos se cerró.");
        }

        return texto;
    }

    /// <summary>
    /// Dibuja una tabla de texto. Recibe un vector con los títulos y una matriz
    /// con las celdas, y ajusta cada columna a su contenido más largo.
    /// </summary>
    public static void Tabla(string[] titulos, string[,] celdas)
    {
        int filas = celdas.GetLength(0);
        int columnas = titulos.Length;
        int[] anchos = new int[columnas];

        for (int c = 0; c < columnas; c++)
        {
            anchos[c] = titulos[c].Length;
            for (int f = 0; f < filas; f++)
            {
                anchos[c] = Math.Max(anchos[c], celdas[f, c].Length);
            }
        }

        string separador = "+";
        string cabecera = "|";
        for (int c = 0; c < columnas; c++)
        {
            separador += new string('-', anchos[c] + 2) + "+";
            cabecera += " " + titulos[c].PadRight(anchos[c]) + " |";
        }

        Console.WriteLine(separador);
        Console.WriteLine(cabecera);
        Console.WriteLine(separador);

        for (int f = 0; f < filas; f++)
        {
            string fila = "|";
            for (int c = 0; c < columnas; c++)
            {
                fila += " " + celdas[f, c].PadRight(anchos[c]) + " |";
            }
            Console.WriteLine(fila);
        }

        Console.WriteLine(separador);
    }

    private static string Centrar(string texto)
    {
        int margen = Math.Max(0, (Ancho - texto.Length) / 2);
        return new string(' ', margen) + texto;
    }

    private static void EscribirEnColor(string texto, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(texto);
        Console.ResetColor();
    }
}
