namespace ControlEstudiantes;

/// <summary>
/// Clase base abstracta para todo tipo de estudiante.
/// Define los datos comunes y los métodos que las clases derivadas deben sobrescribir.
/// </summary>
public abstract class Estudiante
{
    public const double NotaAprobacion = 70;

    private readonly List<Calificacion> _calificaciones = new();

    public string Matricula { get; }
    public string Nombre { get; }

    // Solo lectura desde afuera (encapsulamiento)
    public IReadOnlyList<Calificacion> Calificaciones => _calificaciones;

    protected Estudiante(string matricula, string nombre)
    {
        Matricula = matricula;
        Nombre = nombre;
    }

    /// <summary>Registra una calificación validando que esté entre 0 y 100.</summary>
    public OperationResult RegistrarCalificacion(string descripcion, TipoEvaluacion tipo, double nota)
    {
        if (string.IsNullOrWhiteSpace(descripcion))
            return OperationResult.Fail("La descripción de la evaluación no puede estar vacía.");

        if (nota < 0 || nota > 100)
            return OperationResult.Fail("La nota debe estar entre 0 y 100.");

        var calificacion = new Calificacion(descripcion.Trim(), tipo, nota);
        _calificaciones.Add(calificacion);
        return OperationResult.Ok("Calificación registrada correctamente.", calificacion);
    }

    /// <summary>Promedio de las notas de un tipo de evaluación (0 si no hay notas).</summary>
    protected double PromedioPorTipo(TipoEvaluacion tipo)
    {
        var notas = _calificaciones.Where(c => c.Tipo == tipo).Select(c => c.Nota).ToList();
        return notas.Count == 0 ? 0 : notas.Average();
    }

    /// <summary>Cada tipo de estudiante calcula su nota final con su propia ponderación.</summary>
    public abstract double CalcularNotaFinal();

    /// <summary>Texto con el tipo de modalidad (Presencial / A distancia).</summary>
    public abstract string ObtenerModalidad();

    public bool EstaAprobado() => CalcularNotaFinal() >= NotaAprobacion;

    /// <summary>Muestra los datos del estudiante. Las clases hijas pueden sobrescribirlo.</summary>
    public virtual string MostrarDatos()
    {
        string estado = EstaAprobado() ? "APROBADO" : "REPROBADO";
        return $"{Matricula,-10} {Nombre,-25} {ObtenerModalidad(),-12} {CalcularNotaFinal(),6:F2}  {estado}";
    }
}
