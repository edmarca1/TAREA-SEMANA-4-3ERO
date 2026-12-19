namespace SGTM.Modelos;

/// <summary>
/// Registro (struct) que reúne los resultados del reporte,
/// para que un solo método pueda devolverlos todos juntos.
/// </summary>
public readonly struct Estadisticas
{
    public int TotalPacientes { get; }
    public int TurnosDisponibles { get; }
    public int TurnosOcupados { get; }
    public int PacientesPrioritarios { get; }
    public double PorcentajeOcupacion { get; }

    /// <summary>Vector paralelo a GestionTurnos.Especialidades: misma posición, misma especialidad.</summary>
    public int[] ConsultasPorEspecialidad { get; }

    public Estadisticas(int totalPacientes, int disponibles, int ocupados,
                        int prioritarios, int[] consultasPorEspecialidad)
    {
        TotalPacientes = totalPacientes;
        TurnosDisponibles = disponibles;
        TurnosOcupados = ocupados;
        PacientesPrioritarios = prioritarios;
        ConsultasPorEspecialidad = consultasPorEspecialidad;

        // Conversión explícita int -> double: sin ella, la división entre enteros
        // descartaría los decimales (3 / 40 daría 0).
        PorcentajeOcupacion = (double)ocupados / (disponibles + ocupados) * 100;
    }
}
