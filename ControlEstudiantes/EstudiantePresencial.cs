namespace ControlEstudiantes;

/// <summary>
/// Estudiante presencial. Nota final: 60% exámenes + 40% prácticas.
/// </summary>
public class EstudiantePresencial : Estudiante
{
    public EstudiantePresencial(string matricula, string nombre) : base(matricula, nombre) { }

    public override double CalcularNotaFinal()
        => PromedioPorTipo(TipoEvaluacion.Examen) * 0.60
         + PromedioPorTipo(TipoEvaluacion.Practica) * 0.40;

    public override string ObtenerModalidad() => "Presencial";
}