using System.Globalization;
using SGTM.Modelos;
using SGTM.Servicios;

namespace SGTM.Interfaz;

/// <summary>
/// Controla la interacción con el usuario: muestra el menú, pide los datos
/// y presenta los resultados que calcula GestionTurnos.
/// </summary>
public class Menu
{
    private const int OpcionSalir = 7;
    private const int LargoMaximoNombre = 28;

    private readonly GestionTurnos _gestion;

    public Menu(GestionTurnos gestion)
    {
        _gestion = gestion;
    }

    /// <summary>Repite el menú hasta que el usuario elige salir.</summary>
    public void Ejecutar()
    {
        int opcion;

        do
        {
            opcion = LeerOpcionPrincipal();

            try
            {
                EjecutarOpcion(opcion);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine();
                Pantalla.Aviso("Operación cancelada. No se guardó ningún cambio.");
            }
            catch (InvalidOperationException ex)
            {
                Pantalla.Error(ex.Message);
            }
            catch (ArgumentException ex)
            {
                Pantalla.Error(ex.Message);
            }

            if (opcion != OpcionSalir)
            {
                Pantalla.Pausa();
            }
        } while (opcion != OpcionSalir);
    }

    private int LeerOpcionPrincipal()
    {
        Pantalla.Encabezado("MENÚ PRINCIPAL");
        Console.WriteLine("  1. Registrar paciente y turno");
        Console.WriteLine("  2. Visualizar todos los pacientes");
        Console.WriteLine("  3. Consultar paciente por cédula");
        Console.WriteLine("  4. Consultar turnos por especialidad");
        Console.WriteLine("  5. Consultar disponibilidad por día y horario");
        Console.WriteLine("  6. Mostrar reporte estadístico");
        Console.WriteLine("  7. Salir");
        Console.WriteLine();

        while (true)
        {
            try
            {
                return PedirEnteroEnRango("Seleccione una opción (1-7)", 1, OpcionSalir);
            }
            catch (OperationCanceledException)
            {
                Pantalla.Aviso("No hay ninguna operación en curso. Para salir elija 7.");
            }
        }
    }

    private void EjecutarOpcion(int opcion)
    {
        switch (opcion)
        {
            case 1:
                RegistrarPaciente();
                break;
            case 2:
                MostrarPacientes();
                break;
            case 3:
                ConsultarPorCedula();
                break;
            case 4:
                ConsultarPorEspecialidad();
                break;
            case 5:
                ConsultarDisponibilidad();
                break;
            case 6:
                MostrarReporte();
                break;
            case OpcionSalir:
                Console.WriteLine();
                Console.WriteLine("Gracias por utilizar el SGTM. Hasta pronto.");
                break;
        }
    }

    // ---------------------------------------------------------------- Opción 1

    private void RegistrarPaciente()
    {
        Pantalla.Encabezado("REGISTRO DE PACIENTE Y TURNO");

        if (_gestion.AgendaLlena)
        {
            Pantalla.Aviso("No quedan turnos disponibles en la semana.");
            return;
        }

        Console.WriteLine($"Escriba \"{Pantalla.PalabraCancelar}\" en cualquier momento para volver al menú.");
        Console.WriteLine();

        string cedula = PedirCedula();
        if (_gestion.BuscarPorCedula(cedula) != null)
        {
            Pantalla.Error("Ya existe un paciente registrado con esa cédula.");
            return;
        }

        string nombres = PedirNombres();
        int edad = PedirEnteroEnRango("Edad (años cumplidos)", 0, Validador.EdadMaxima);
        string especialidad = PedirEspecialidad();
        Turno turno = PedirTurno(especialidad);
        decimal valor = PedirValor();
        bool prioritario = PedirSiNo("¿Requiere atención prioritaria? (S/N)");

        Paciente paciente = new Paciente(cedula, nombres, edad, turno, valor, prioritario);

        Pantalla.Subtitulo("Resumen del registro");
        MostrarFicha(paciente);

        if (!PedirSiNo("¿Confirma el registro? (S/N)"))
        {
            Pantalla.Aviso("Registro descartado.");
            return;
        }

        _gestion.Registrar(paciente);
        Console.WriteLine();
        Pantalla.Exito($"Turno registrado: {DescribirTurno(turno)} para {paciente.Nombres}.");
    }

    private Turno PedirTurno(string especialidad)
    {
        string[] dias = _gestion.Dias;
        string[] horas = _gestion.Horas;

        Pantalla.Subtitulo("Turnos de la semana");
        MostrarMatriz();

        while (true)
        {
            int dia = PedirOpcion("Día", dias);
            int hora = PedirOpcion("Horario", horas);

            if (_gestion.EstaDisponible(dia, hora))
            {
                return new Turno(especialidad, dia, hora);
            }

            Pantalla.Error($"El turno del {dias[dia]} a las {horas[hora]} ya está ocupado. Elija otro.");
        }
    }

    // ---------------------------------------------------------------- Opción 2

    private void MostrarPacientes()
    {
        Pantalla.Encabezado("PACIENTES REGISTRADOS");
        MostrarTablaPacientes(_gestion.ObtenerPacientes(), "Todavía no hay pacientes registrados.");
    }

    // ---------------------------------------------------------------- Opción 3

    private void ConsultarPorCedula()
    {
        Pantalla.Encabezado("CONSULTA POR CÉDULA");
        string cedula = PedirCedula();
        Paciente? paciente = _gestion.BuscarPorCedula(cedula);

        Console.WriteLine();
        if (paciente == null)
        {
            Pantalla.Aviso($"No existe un paciente registrado con la cédula {cedula}.");
            return;
        }

        MostrarFicha(paciente);
    }

    // ---------------------------------------------------------------- Opción 4

    private void ConsultarPorEspecialidad()
    {
        Pantalla.Encabezado("CONSULTA POR ESPECIALIDAD");
        string especialidad = PedirEspecialidad();

        Pantalla.Subtitulo("Turnos de " + especialidad);
        MostrarTablaPacientes(_gestion.FiltrarPorEspecialidad(especialidad),
                              "No hay turnos registrados en esta especialidad.");
    }

    // ---------------------------------------------------------------- Opción 5

    private void ConsultarDisponibilidad()
    {
        Pantalla.Encabezado("DISPONIBILIDAD POR DÍA Y HORARIO");
        MostrarMatriz();
        Console.WriteLine();

        if (!PedirSiNo("¿Desea consultar un turno específico? (S/N)"))
        {
            return;
        }

        int dia = PedirOpcion("Día", _gestion.Dias);
        int hora = PedirOpcion("Horario", _gestion.Horas);
        string descripcion = $"{_gestion.Dias[dia]} a las {_gestion.Horas[hora]}";

        Console.WriteLine();
        Paciente? paciente = _gestion.BuscarPorTurno(dia, hora);
        if (paciente == null)
        {
            Pantalla.Exito($"El turno del {descripcion} está disponible.");
        }
        else
        {
            Pantalla.Aviso($"El turno del {descripcion} está ocupado por {paciente.Nombres} " +
                           $"({paciente.Turno.Especialidad}).");
        }
    }

    // ---------------------------------------------------------------- Opción 6

    private void MostrarReporte()
    {
        Pantalla.Encabezado("REPORTE ESTADÍSTICO");
        Estadisticas datos = _gestion.GenerarEstadisticas();

        string[,] resumen =
        {
            { "Total de pacientes registrados", datos.TotalPacientes.ToString() },
            { "Turnos disponibles", datos.TurnosDisponibles.ToString() },
            { "Turnos ocupados", datos.TurnosOcupados.ToString() },
            { "Pacientes con atención prioritaria", datos.PacientesPrioritarios.ToString() },
            { "Ocupación de la agenda", datos.PorcentajeOcupacion.ToString("F1", CultureInfo.InvariantCulture) + " %" }
        };
        Pantalla.Tabla(new string[] { "Indicador", "Resultado" }, resumen);

        Pantalla.Subtitulo("Consultas por especialidad");
        string[] especialidades = _gestion.Especialidades;
        string[,] conteo = new string[especialidades.Length, 2];
        for (int i = 0; i < especialidades.Length; i++)
        {
            conteo[i, 0] = especialidades[i];
            conteo[i, 1] = datos.ConsultasPorEspecialidad[i].ToString();
        }
        Pantalla.Tabla(new string[] { "Especialidad", "Consultas" }, conteo);

        Pantalla.Subtitulo("Pacientes con atención prioritaria");
        MostrarTablaPacientes(_gestion.FiltrarPrioritarios(), "No hay pacientes con atención prioritaria.");

        Pantalla.Subtitulo("Disponibilidad por día y horario");
        MostrarMatriz();
    }

    // ------------------------------------------------------ Salida de resultados

    /// <summary>Recorre la matriz con dos ciclos anidados: días en filas, horarios en columnas.</summary>
    private void MostrarMatriz()
    {
        string[] dias = _gestion.Dias;
        string[] horas = _gestion.Horas;
        char[,] disponibilidad = _gestion.ObtenerDisponibilidad();

        string[] titulos = new string[horas.Length + 1];
        titulos[0] = "Día";
        for (int hora = 0; hora < horas.Length; hora++)
        {
            titulos[hora + 1] = horas[hora];
        }

        string[,] celdas = new string[dias.Length, horas.Length + 1];
        for (int dia = 0; dia < dias.Length; dia++)
        {
            celdas[dia, 0] = dias[dia];
            for (int hora = 0; hora < horas.Length; hora++)
            {
                celdas[dia, hora + 1] = "  " + disponibilidad[dia, hora];
            }
        }

        Pantalla.Tabla(titulos, celdas);
        Console.WriteLine($"{GestionTurnos.Libre} = libre    {GestionTurnos.Ocupado} = ocupado");
    }

    private void MostrarTablaPacientes(Paciente[] pacientes, string mensajeVacio)
    {
        if (pacientes.Length == 0)
        {
            Pantalla.Aviso(mensajeVacio);
            return;
        }

        string[] titulos = { "N.", "Cédula", "Nombres", "Edad", "Especialidad", "Día", "Hora", "Valor", "Prior." };
        string[,] celdas = new string[pacientes.Length, titulos.Length];

        for (int i = 0; i < pacientes.Length; i++)
        {
            Paciente p = pacientes[i];
            celdas[i, 0] = (i + 1).ToString();
            celdas[i, 1] = p.Cedula;
            celdas[i, 2] = Recortar(p.Nombres);
            celdas[i, 3] = p.Edad.ToString();
            celdas[i, 4] = p.Turno.Especialidad;
            celdas[i, 5] = _gestion.Dias[p.Turno.IndiceDia];
            celdas[i, 6] = _gestion.Horas[p.Turno.IndiceHora];
            celdas[i, 7] = FormatearDinero(p.ValorConsulta);
            celdas[i, 8] = p.EsPrioritario ? "Sí" : "No";
        }

        Pantalla.Tabla(titulos, celdas);
        Console.WriteLine($"Total: {pacientes.Length}");
    }

    private void MostrarFicha(Paciente p)
    {
        string[,] celdas =
        {
            { "Cédula", p.Cedula },
            { "Nombres completos", p.Nombres },
            { "Edad", p.Edad + " años" },
            { "Especialidad", p.Turno.Especialidad },
            { "Turno", DescribirTurno(p.Turno) },
            { "Valor de la consulta", FormatearDinero(p.ValorConsulta) },
            { "Atención prioritaria", p.EsPrioritario ? "Sí" : "No" }
        };
        Pantalla.Tabla(new string[] { "Dato", "Detalle" }, celdas);
    }

    private string DescribirTurno(Turno turno)
    {
        return $"{_gestion.Dias[turno.IndiceDia]} a las {_gestion.Horas[turno.IndiceHora]}";
    }

    private static string FormatearDinero(decimal valor)
    {
        return "$" + valor.ToString("F2", CultureInfo.InvariantCulture);
    }

    private static string Recortar(string texto)
    {
        return texto.Length <= LargoMaximoNombre
            ? texto
            : texto.Substring(0, LargoMaximoNombre - 3) + "...";
    }

    // -------------------------------------------------------- Entrada de datos
    // Todos estos métodos siguen el mismo patrón: pedir el dato, validarlo y,
    // si Validador lanza una excepción, mostrar el mensaje y volver a pedirlo.

    private static string PedirCedula()
    {
        while (true)
        {
            try
            {
                return Validador.ValidarCedula(Pantalla.Pedir("Cédula (10 dígitos)"));
            }
            catch (ArgumentException ex)
            {
                Pantalla.Error(ex.Message);
            }
        }
    }

    private static string PedirNombres()
    {
        while (true)
        {
            try
            {
                return Validador.ValidarNombres(Pantalla.Pedir("Nombres completos"));
            }
            catch (ArgumentException ex)
            {
                Pantalla.Error(ex.Message);
            }
        }
    }

    private static decimal PedirValor()
    {
        while (true)
        {
            try
            {
                decimal valor = Validador.ConvertirDecimal(Pantalla.Pedir("Valor de la consulta en dólares"));
                return Validador.ValidarValor(valor);
            }
            catch (ArgumentException ex)
            {
                Pantalla.Error(ex.Message);
            }
        }
    }

    private static bool PedirSiNo(string pregunta)
    {
        while (true)
        {
            try
            {
                return Validador.ConvertirSiNo(Pantalla.Pedir(pregunta));
            }
            catch (ArgumentException ex)
            {
                Pantalla.Error(ex.Message);
            }
        }
    }

    private static int PedirEnteroEnRango(string etiqueta, int minimo, int maximo)
    {
        while (true)
        {
            try
            {
                int numero = Validador.ConvertirEntero(Pantalla.Pedir(etiqueta));
                if (numero >= minimo && numero <= maximo)
                {
                    return numero;
                }

                Pantalla.Error($"Ingrese un número entre {minimo} y {maximo}.");
            }
            catch (ArgumentException ex)
            {
                Pantalla.Error(ex.Message);
            }
        }
    }

    private string PedirEspecialidad()
    {
        string[] especialidades = _gestion.Especialidades;
        return especialidades[PedirOpcion("Especialidad", especialidades)];
    }

    /// <summary>Muestra un vector como lista numerada y devuelve el índice elegido (desde 0).</summary>
    private static int PedirOpcion(string titulo, string[] opciones)
    {
        Console.WriteLine();
        Console.WriteLine(titulo + ":");
        for (int i = 0; i < opciones.Length; i++)
        {
            Console.WriteLine($"  {i + 1}. {opciones[i]}");
        }

        // El usuario cuenta desde 1 y el vector desde 0.
        return PedirEnteroEnRango($"Seleccione (1-{opciones.Length})", 1, opciones.Length) - 1;
    }
}
