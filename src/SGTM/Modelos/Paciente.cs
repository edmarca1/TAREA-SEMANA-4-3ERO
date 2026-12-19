using SGTM.Servicios;

namespace SGTM.Modelos;

/// <summary>
/// Representa a un paciente de la clínica junto con su turno.
/// Los atributos son privados; solo se leen mediante propiedades y
/// solo se asignan desde el constructor, siempre después de validarlos.
/// </summary>
public class Paciente
{
    private string _cedula = "";
    private string _nombres = "";
    private int _edad;
    private decimal _valorConsulta;
    private bool _esPrioritario;
    private Turno _turno;

    public string Cedula
    {
        get { return _cedula; }
        private set { _cedula = Validador.ValidarCedula(value); }
    }

    public string Nombres
    {
        get { return _nombres; }
        private set { _nombres = Validador.ValidarNombres(value); }
    }

    public int Edad
    {
        get { return _edad; }
        private set { _edad = Validador.ValidarEdad(value); }
    }

    public decimal ValorConsulta
    {
        get { return _valorConsulta; }
        private set { _valorConsulta = Validador.ValidarValor(value); }
    }

    public bool EsPrioritario
    {
        get { return _esPrioritario; }
        private set { _esPrioritario = value; }
    }

    public Turno Turno
    {
        get { return _turno; }
        private set { _turno = value; }
    }

    /// <exception cref="ArgumentException">Si algún dato no es válido.</exception>
    public Paciente(string cedula, string nombres, int edad, Turno turno,
                    decimal valorConsulta, bool esPrioritario)
    {
        Cedula = cedula;
        Nombres = nombres;
        Edad = edad;
        Turno = turno;
        ValorConsulta = valorConsulta;
        EsPrioritario = esPrioritario;
    }
}
