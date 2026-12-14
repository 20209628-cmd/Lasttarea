namespace ControlEstudiantes;

/// <summary>Asignatura impartida por un docente; contiene uno o más grupos.</summary>
public class Asignatura
{
    private readonly List<Grupo> _grupos = new();

    public string Codigo { get; }
    public string Nombre { get; }
    public IReadOnlyList<Grupo> Grupos => _grupos;

    public Asignatura(string codigo, string nombre)
    {
        Codigo = codigo;
        Nombre = nombre;
    }

    public OperationResult AgregarGrupo(string codigoGrupo)
    {
        if (string.IsNullOrWhiteSpace(codigoGrupo))
            return OperationResult.Fail("El código del grupo no puede estar vacío.");

        if (BuscarGrupo(codigoGrupo).success)
            return OperationResult.Fail($"El grupo {codigoGrupo} ya existe en {Nombre}.");

        var grupo = new Grupo(codigoGrupo.Trim());
        _grupos.Add(grupo);
        return OperationResult.Ok("Grupo creado correctamente.", grupo);
    }

    public OperationResult BuscarGrupo(string codigoGrupo)
    {
        var grupo = _grupos.FirstOrDefault(g =>
            g.Codigo.Equals(codigoGrupo?.Trim(), StringComparison.OrdinalIgnoreCase));

        return grupo == null
            ? OperationResult.Fail($"No existe el grupo {codigoGrupo} en {Nombre}.")
            : OperationResult.Ok("Grupo encontrado.", grupo);
    }
}