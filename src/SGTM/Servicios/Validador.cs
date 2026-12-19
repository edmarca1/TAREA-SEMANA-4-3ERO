using System.Globalization;

namespace SGTM.Servicios;

/// <summary>
/// Reglas de validación y conversión de los datos que ingresa el usuario.
/// Cada método devuelve el dato correcto o lanza ArgumentException con un mensaje claro.
/// </summary>
public static class Validador
{
    public const int EdadMaxima = 120;
    public const decimal ValorMaximo = 1000m;

    /// <summary>
    /// Comprueba una cédula ecuatoriana: 10 dígitos, código de provincia,
    /// tercer dígito y dígito verificador (algoritmo módulo 10).
    /// </summary>
    public static string ValidarCedula(string texto)
    {
        string cedula = ValidarNoVacio(texto);

        if (cedula.Length != 10)
        {
            throw new ArgumentException("La cédula debe tener exactamente 10 dígitos.");
        }

        foreach (char caracter in cedula)
        {
            if (!char.IsAsciiDigit(caracter))
            {
                throw new ArgumentException("La cédula solo puede contener números.");
            }
        }

        int provincia = int.Parse(cedula.Substring(0, 2));
        if ((provincia < 1 || provincia > 24) && provincia != 30)
        {
            throw new ArgumentException("Los dos primeros dígitos no corresponden a una provincia (01 a 24, o 30).");
        }

        if (ConvertirDigito(cedula[2]) > 6)
        {
            throw new ArgumentException("El tercer dígito no corresponde a una persona natural.");
        }

        if (CalcularDigitoVerificador(cedula) != ConvertirDigito(cedula[9]))
        {
            throw new ArgumentException("La cédula no es válida: el dígito verificador no coincide.");
        }

        return cedula;
    }

    /// <summary>
    /// Módulo 10: los dígitos en posición par (0, 2, 4...) se duplican y, si el
    /// resultado pasa de 9, se le resta 9. El verificador completa la siguiente decena.
    /// </summary>
    private static int CalcularDigitoVerificador(string cedula)
    {
        int suma = 0;

        for (int i = 0; i < 9; i++)
        {
            int digito = ConvertirDigito(cedula[i]);

            if (i % 2 == 0)
            {
                digito *= 2;
                if (digito > 9)
                {
                    digito -= 9;
                }
            }

            suma += digito;
        }

        // El segundo "% 10" convierte en 0 el caso en que la suma ya es múltiplo de 10.
        return (10 - suma % 10) % 10;
    }

    /// <summary>
    /// Conversión char -> int. Los caracteres '0' a '9' son consecutivos en Unicode,
    /// por eso '7' - '0' da el número 7.
    /// </summary>
    private static int ConvertirDigito(char caracter)
    {
        return caracter - '0';
    }

    public static string ValidarNombres(string texto)
    {
        string nombres = ValidarNoVacio(texto);

        foreach (char caracter in nombres)
        {
            if (!char.IsLetter(caracter) && caracter != ' ' && caracter != '-' && caracter != '\'')
            {
                throw new ArgumentException("El nombre solo puede contener letras y espacios.");
            }
        }

        // Separar y volver a unir elimina los espacios repetidos entre palabras.
        string[] palabras = nombres.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (palabras.Length < 2)
        {
            throw new ArgumentException("Ingrese al menos un nombre y un apellido.");
        }

        return string.Join(' ', palabras);
    }

    /// <summary>Conversión string -> int con control de errores.</summary>
    public static int ConvertirEntero(string texto)
    {
        string limpio = ValidarNoVacio(texto);

        try
        {
            return int.Parse(limpio, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
        }
        catch (FormatException)
        {
            throw new ArgumentException("Ingrese un número entero, sin letras ni decimales.");
        }
        catch (OverflowException)
        {
            throw new ArgumentException("El número ingresado es demasiado grande.");
        }
    }

    public static int ValidarEdad(int edad)
    {
        if (edad < 0 || edad > EdadMaxima)
        {
            throw new ArgumentException($"La edad debe estar entre 0 y {EdadMaxima} años.");
        }

        return edad;
    }

    /// <summary>
    /// Conversión string -> decimal. Acepta punto o coma como separador decimal,
    /// sin depender de la configuración regional de Windows.
    /// </summary>
    public static decimal ConvertirDecimal(string texto)
    {
        string limpio = ValidarNoVacio(texto).Replace(',', '.');

        // Más de dos decimales se rechaza: así "1.000" no se interpreta como 1 dólar.
        int posicionPunto = limpio.IndexOf('.');
        if (posicionPunto >= 0 && limpio.Length - posicionPunto - 1 > 2)
        {
            throw new ArgumentException("El valor admite máximo dos decimales y no lleva separador de miles.");
        }

        try
        {
            NumberStyles formato = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign;
            return decimal.Parse(limpio, formato, CultureInfo.InvariantCulture);
        }
        catch (FormatException)
        {
            throw new ArgumentException("El valor debe ser numérico. Ejemplo: 25.50");
        }
        catch (OverflowException)
        {
            throw new ArgumentException("El valor ingresado es demasiado grande.");
        }
    }

    public static decimal ValidarValor(decimal valor)
    {
        if (valor <= 0 || valor > ValorMaximo)
        {
            throw new ArgumentException($"El valor debe ser mayor que 0 y no superar {ValorMaximo} dólares.");
        }

        return valor;
    }

    /// <summary>Conversión string -> char -> bool para las preguntas de sí o no.</summary>
    public static bool ConvertirSiNo(string texto)
    {
        string limpio = ValidarNoVacio(texto);
        char opcion = char.ToUpperInvariant(limpio[0]);

        if (limpio.Length != 1 || (opcion != 'S' && opcion != 'N'))
        {
            throw new ArgumentException("Responda únicamente S (sí) o N (no).");
        }

        return opcion == 'S';
    }

    private static string ValidarNoVacio(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            throw new ArgumentException("Este dato es obligatorio y no puede quedar vacío.");
        }

        return texto.Trim();
    }
}
