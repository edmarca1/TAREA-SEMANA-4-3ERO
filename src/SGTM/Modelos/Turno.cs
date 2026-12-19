namespace SGTM.Modelos;

/// <summary>
/// Registro (struct) que agrupa los tres datos que definen un turno médico.
/// Es "readonly": una vez creado no se modifica, lo que evita errores al copiarlo.
/// </summary>
public readonly struct Turno
{
    public string Especialidad { get; }

    /// <summary>Fila de la matriz de disponibilidad (0 = lunes).</summary>
    public int IndiceDia { get; }

    /// <summary>Columna de la matriz de disponibilidad (0 = primer horario).</summary>
    public int IndiceHora { get; }

    public Turno(string especialidad, int indiceDia, int indiceHora)
    {
        Especialidad = especialidad;
        IndiceDia = indiceDia;
        IndiceHora = indiceHora;
    }
}
