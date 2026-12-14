namespace ControlEstudiantes;

/// <summary>Docente que imparte una o más asignaturas.</summary>
public class Docente
{
    private readonly List<Asignatura> _asignaturas = new();

    public string Nombre { get; }
    public IReadOnlyList<Asignatura> Asignaturas => _asignaturas;

    public Docente(string nombre) => Nombre = nombre;

    public OperationResult AgregarAsignatura(string codigo, string nombre)
    {
        if (string.IsNullOrWhiteSpace(codigo) || string.IsNullOrWhiteSpace(nombre))
            return OperationResult.Fail("El código y el nombre de la asignatura son obligatorios.");

        if (BuscarAsignatura(codigo).success)
            return OperationResult.Fail($"Ya existe la asignatura {codigo}.");

        var asignatura = new Asignatura(codigo.Trim(), nombre.Trim());
        _asignaturas.Add(asignatura);
        return OperationResult.Ok("Asignatura creada correctamente.", asignatura);
    }

    public OperationResult BuscarAsignatura(string codigo)
    {
        var asignatura = _asignaturas.FirstOrDefault(a =>
            a.Codigo.Equals(codigo?.Trim(), StringComparison.OrdinalIgnoreCase));

        return asignatura == null
            ? OperationResult.Fail($"No existe la asignatura {codigo}.")
            : OperationResult.Ok("Asignatura encontrada.", asignatura);
    }
}