namespace ControlEstudiantes;

/// <summary>
/// Estudiante a distancia. Nota final: 50% exámenes + 50% prácticas
/// (las prácticas pesan más porque se realizan en la plataforma virtual).
/// </summary>
public class EstudianteDistancia : Estudiante
{
    // Constructor de 2 argumentos: matrícula y nombre (los pasa a la clase base)
    public EstudianteDistancia(string matricula, string nombre) : base(matricula, nombre) { }

    public override double CalcularNotaFinal()
        => PromedioPorTipo(TipoEvaluacion.Examen) * 0.50
         + PromedioPorTipo(TipoEvaluacion.Practica) * 0.50;

    public override string ObtenerModalidad() => "A distancia";

    // Sobreescritura adicional: se indica visualmente que es modalidad virtual.
    public override string MostrarDatos() => base.MostrarDatos() + "  [Virtual]";
}