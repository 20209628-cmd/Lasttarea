namespace ControlEstudiantes;

/// <summary>Tipos de evaluación permitidos.</summary>
public enum TipoEvaluacion
{
    Examen = 1,
    Practica = 2
}

/// <summary>Representa una nota obtenida por un estudiante en un examen o práctica.</summary>
public class Calificacion
{
    public string Descripcion { get; }
    public TipoEvaluacion Tipo { get; }
    public double Nota { get; }

    public Calificacion(string descripcion, TipoEvaluacion tipo, double nota)
    {
        Descripcion = descripcion;
        Tipo = tipo;
        Nota = nota;
    }
}