using System.Text;

namespace ControlEstudiantes;

/// <summary>
/// Grupo de una asignatura. Guarda sus estudiantes en un ARRAY de tamaño fijo
/// (no se usan bases de datos; todo vive en memoria).
/// </summary>
public class Grupo
{
    private const int CapacidadMaxima = 40;

    private readonly Estudiante?[] _estudiantes = new Estudiante?[CapacidadMaxima];
    private int _cantidad;

    public string Codigo { get; }
    public int Cantidad => _cantidad;

    public Grupo(string codigo) => Codigo = codigo;

    /// <summary>Agrega un estudiante validando capacidad y matrícula duplicada.</summary>
    public OperationResult AgregarEstudiante(Estudiante estudiante)
    {
        if (_cantidad >= CapacidadMaxima)
            return OperationResult.Fail($"El grupo {Codigo} alcanzó su capacidad máxima ({CapacidadMaxima}).");

        if (BuscarEstudiante(estudiante.Matricula).success)
            return OperationResult.Fail($"Ya existe un estudiante con la matrícula {estudiante.Matricula} en este grupo.");

        _estudiantes[_cantidad++] = estudiante;
        return OperationResult.Ok("Estudiante agregado correctamente.", estudiante);
    }

    /// <summary>Busca un estudiante por matrícula.</summary>
    public OperationResult BuscarEstudiante(string matricula)
    {
        for (int i = 0; i < _cantidad; i++)
        {
            if (_estudiantes[i]!.Matricula.Equals(matricula, StringComparison.OrdinalIgnoreCase))
                return OperationResult.Ok("Estudiante encontrado.", _estudiantes[i]);
        }
        return OperationResult.Fail($"No se encontró el estudiante con matrícula {matricula}.");
    }

    /// <summary>Genera el listado de calificaciones del grupo (usa polimorfismo en MostrarDatos).</summary>
    public OperationResult GenerarListado()
    {
        if (_cantidad == 0)
            return OperationResult.Fail($"El grupo {Codigo} no tiene estudiantes registrados.");

        var sb = new StringBuilder();
        sb.AppendLine($"{"Matrícula",-10} {"Nombre",-25} {"Modalidad",-12} {"Final",6}  Estado");
        sb.AppendLine(new string('-', 75));
        for (int i = 0; i < _cantidad; i++)
            sb.AppendLine(_estudiantes[i]!.MostrarDatos());

        return OperationResult.Ok("Listado generado correctamente.", sb.ToString());
    }

    /// <summary>Calcula el porcentaje de estudiantes con nota final >= 70.</summary>
    public OperationResult CalcularPorcentajeAprobados()
    {
        if (_cantidad == 0)
            return OperationResult.Fail($"El grupo {Codigo} no tiene estudiantes para calcular el porcentaje.");

        int aprobados = 0;
        for (int i = 0; i < _cantidad; i++)
            if (_estudiantes[i]!.EstaAprobado()) aprobados++;

        double porcentaje = (double)aprobados / _cantidad * 100;
        return OperationResult.Ok(
            $"Aprobados: {aprobados} de {_cantidad}.",
            porcentaje);
    }
}