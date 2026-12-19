using System.Text;
using SGTM.Interfaz;
using SGTM.Servicios;

namespace SGTM;

/// <summary>Punto de entrada: prepara la consola e inicia el menú.</summary>
internal static class Program
{
    private static void Main()
    {
        ConfigurarConsola();

        try
        {
            GestionTurnos gestion = new GestionTurnos();
            Menu menu = new Menu(gestion);
            menu.Ejecutar();
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine();
            Pantalla.Aviso("La entrada de datos se cerró. El sistema ha finalizado.");
        }
        catch (Exception ex)
        {
            // Última barrera: cualquier error no previsto se informa sin cerrar bruscamente.
            Pantalla.Error("Ocurrió un error inesperado: " + ex.Message);
        }
    }

    /// <summary>Configura la consola para mostrar y leer tildes y la letra ñ.</summary>
    private static void ConfigurarConsola()
    {
        Console.OutputEncoding = Encoding.UTF8;

        if (Console.IsInputRedirected)
        {
            Console.InputEncoding = Encoding.UTF8;
        }
        else if (OperatingSystem.IsWindows())
        {
            // En la consola de Windows la lectura de tildes es fiable en UTF-16 ("Unicode" en .NET).
            Console.InputEncoding = Encoding.Unicode;
        }
    }
}
