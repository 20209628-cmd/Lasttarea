namespace ControlEstudiantes;

/// <summary>
/// Modelo de respuesta estándar para todas las operaciones del sistema.
/// En lugar de lanzar excepciones al usuario, cada método devuelve este objeto.
/// </summary>
public class OperationResult
{
    public string message { get; set; } = string.Empty; // Mensaje descriptivo
    public bool success { get; set; }                   // true si la operación fue exitosa
    public dynamic? data { get; set; }                  // Datos devueltos (opcional)

    public static OperationResult Ok(string message, dynamic? data = null)
        => new OperationResult { success = true, message = message, data = data };

    public static OperationResult Fail(string message)
        => new OperationResult { success = false, message = message, data = null };
}