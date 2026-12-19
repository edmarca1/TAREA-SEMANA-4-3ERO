using SGTM.Modelos;

namespace SGTM.Servicios;

/// <summary>
/// Administra los pacientes (vector) y la disponibilidad de turnos (matriz).
/// No lee ni escribe en la consola: solo contiene la lógica del sistema.
/// </summary>
public class GestionTurnos
{
    public const char Libre = 'L';
    public const char Ocupado = 'X';

    // Vectores con los catálogos fijos de la clínica.
    private readonly string[] _especialidades =
        { "Medicina General", "Pediatría", "Ginecología", "Cardiología", "Odontología" };
    private readonly string[] _dias =
        { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes" };
    private readonly string[] _horas =
        { "08:00", "09:00", "10:00", "11:00", "14:00", "15:00", "16:00", "17:00" };

    // Vector de pacientes. Las posiciones 0 .. _cantidad - 1 están ocupadas; el resto vale null.
    private readonly Paciente?[] _pacientes;
    private int _cantidad;

    // Matriz de disponibilidad: filas = días, columnas = horarios.
    private readonly char[,] _disponibilidad;

    public GestionTurnos()
    {
        // Hay un turno por celda, así que nunca habrá más pacientes que celdas.
        _pacientes = new Paciente?[_dias.Length * _horas.Length];
        _cantidad = 0;
        _disponibilidad = new char[_dias.Length, _horas.Length];

        for (int dia = 0; dia < _dias.Length; dia++)
        {
            for (int hora = 0; hora < _horas.Length; hora++)
            {
                _disponibilidad[dia, hora] = Libre;
            }
        }
    }

    // Se devuelven copias para que otras clases no puedan alterar los datos internos.
    public string[] Especialidades { get { return (string[])_especialidades.Clone(); } }
    public string[] Dias { get { return (string[])_dias.Clone(); } }
    public string[] Horas { get { return (string[])_horas.Clone(); } }

    public bool AgendaLlena { get { return _cantidad == _pacientes.Length; } }

    /// <summary>Agrega el paciente al vector y marca su turno como ocupado en la matriz.</summary>
    /// <exception cref="InvalidOperationException">Si la cédula o el turno ya están registrados.</exception>
    public void Registrar(Paciente paciente)
    {
        if (AgendaLlena)
        {
            throw new InvalidOperationException("No quedan turnos disponibles en la semana.");
        }

        if (BuscarPorCedula(paciente.Cedula) != null)
        {
            throw new InvalidOperationException("Ya existe un paciente registrado con esa cédula.");
        }

        Turno turno = paciente.Turno;
        if (Array.IndexOf(_especialidades, turno.Especialidad) < 0)
        {
            throw new InvalidOperationException("La especialidad no existe en la clínica.");
        }

        if (!EstaDisponible(turno.IndiceDia, turno.IndiceHora))
        {
            throw new InvalidOperationException("Ese turno ya está ocupado. Elija otro día u horario.");
        }

        // Las comprobaciones van primero: si algo falla, ni el vector ni la matriz cambian.
        _pacientes[_cantidad] = paciente;
        _cantidad++;
        _disponibilidad[turno.IndiceDia, turno.IndiceHora] = Ocupado;
    }

    /// <summary>Acceso directo a la celda: no hace falta recorrer la matriz.</summary>
    public bool EstaDisponible(int dia, int hora)
    {
        if (dia < 0 || dia >= _dias.Length || hora < 0 || hora >= _horas.Length)
        {
            throw new ArgumentException("El día o el horario no existe en la agenda.");
        }

        return _disponibilidad[dia, hora] == Libre;
    }

    /// <summary>Devuelve una copia de la matriz para poder mostrarla.</summary>
    public char[,] ObtenerDisponibilidad()
    {
        return (char[,])_disponibilidad.Clone();
    }

    /// <summary>Búsqueda lineal: compara posición por posición hasta encontrar la cédula.</summary>
    public Paciente? BuscarPorCedula(string cedula)
    {
        for (int i = 0; i < _cantidad; i++)
        {
            // El signo "!" indica al compilador que esta posición no es null.
            if (_pacientes[i]!.Cedula == cedula)
            {
                return _pacientes[i];
            }
        }

        return null;
    }

    /// <summary>Encuentra qué paciente ocupa un día y horario; null si está libre.</summary>
    public Paciente? BuscarPorTurno(int dia, int hora)
    {
        for (int i = 0; i < _cantidad; i++)
        {
            Turno turno = _pacientes[i]!.Turno;
            if (turno.IndiceDia == dia && turno.IndiceHora == hora)
            {
                return _pacientes[i];
            }
        }

        return null;
    }

    /// <summary>Devuelve un vector nuevo que contiene solo las posiciones ocupadas.</summary>
    public Paciente[] ObtenerPacientes()
    {
        Paciente[] resultado = new Paciente[_cantidad];

        for (int i = 0; i < _cantidad; i++)
        {
            resultado[i] = _pacientes[i]!;
        }

        return resultado;
    }

    /// <summary>
    /// Un vector tiene tamaño fijo, por eso se recorre dos veces:
    /// primero para contar las coincidencias y después para copiarlas.
    /// </summary>
    public Paciente[] FiltrarPorEspecialidad(string especialidad)
    {
        int coincidencias = 0;
        for (int i = 0; i < _cantidad; i++)
        {
            if (_pacientes[i]!.Turno.Especialidad == especialidad)
            {
                coincidencias++;
            }
        }

        Paciente[] resultado = new Paciente[coincidencias];
        int posicion = 0;
        for (int i = 0; i < _cantidad; i++)
        {
            if (_pacientes[i]!.Turno.Especialidad == especialidad)
            {
                resultado[posicion] = _pacientes[i]!;
                posicion++;
            }
        }

        return resultado;
    }

    /// <summary>Mismo procedimiento de contar y copiar, para la atención prioritaria.</summary>
    public Paciente[] FiltrarPrioritarios()
    {
        int coincidencias = 0;
        for (int i = 0; i < _cantidad; i++)
        {
            if (_pacientes[i]!.EsPrioritario)
            {
                coincidencias++;
            }
        }

        Paciente[] resultado = new Paciente[coincidencias];
        int posicion = 0;
        for (int i = 0; i < _cantidad; i++)
        {
            if (_pacientes[i]!.EsPrioritario)
            {
                resultado[posicion] = _pacientes[i]!;
                posicion++;
            }
        }

        return resultado;
    }

    /// <summary>Calcula los totales recorriendo la matriz y el vector.</summary>
    public Estadisticas GenerarEstadisticas()
    {
        int disponibles = 0;
        int ocupados = 0;

        for (int dia = 0; dia < _disponibilidad.GetLength(0); dia++)
        {
            for (int hora = 0; hora < _disponibilidad.GetLength(1); hora++)
            {
                if (_disponibilidad[dia, hora] == Libre)
                {
                    disponibles++;
                }
                else
                {
                    ocupados++;
                }
            }
        }

        int prioritarios = 0;
        int[] porEspecialidad = new int[_especialidades.Length];

        for (int i = 0; i < _cantidad; i++)
        {
            Paciente paciente = _pacientes[i]!;

            if (paciente.EsPrioritario)
            {
                prioritarios++;
            }

            int posicion = Array.IndexOf(_especialidades, paciente.Turno.Especialidad);
            porEspecialidad[posicion]++;
        }

        return new Estadisticas(_cantidad, disponibles, ocupados, prioritarios, porEspecialidad);
    }
}
