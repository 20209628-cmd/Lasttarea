using ControlEstudiantes;

// Punto de entrada: menú de consola con entrada de datos por teclado.
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.Write("Nombre del docente: ");
string nombreDocente = Console.ReadLine() ?? "Docente";
var docente = new Docente(string.IsNullOrWhiteSpace(nombreDocente) ? "Docente" : nombreDocente.Trim());

bool salir = false;
while (!salir)
{
    Console.WriteLine($"\n===== CONTROL DE ESTUDIANTES - {docente.Nombre} =====");
    Console.WriteLine("1. Crear asignatura");
    Console.WriteLine("2. Crear grupo en una asignatura");
    Console.WriteLine("3. Agregar estudiante a un grupo");
    Console.WriteLine("4. Registrar calificación (examen/práctica)");
    Console.WriteLine("5. Mostrar listado de calificaciones del grupo");
    Console.WriteLine("6. Calcular porcentaje de aprobados del grupo");
    Console.WriteLine("0. Salir");
    Console.Write("Seleccione una opción: ");

    switch (Console.ReadLine())
    {
        case "1": CrearAsignatura(); break;
        case "2": CrearGrupo(); break;
        case "3": AgregarEstudiante(); break;
        case "4": RegistrarCalificacion(); break;
        case "5": MostrarListado(); break;
        case "6": MostrarPorcentaje(); break;
        case "0": salir = true; break;
        default: Console.WriteLine("Opción inválida."); break;
    }
}

// ---------- Helpers de entrada ----------

string Leer(string etiqueta)
{
    Console.Write(etiqueta);
    return Console.ReadLine()?.Trim() ?? string.Empty;
}

void Mostrar(OperationResult r)
    => Console.WriteLine($"{(r.success ? "[OK]" : "[ERROR]")} {r.message}");

/// <summary>Pide asignatura y grupo; devuelve el grupo si ambos existen.</summary>
Grupo? SeleccionarGrupo()
{
    var rAsig = docente.BuscarAsignatura(Leer("Código de la asignatura: "));
    if (!rAsig.success) { Mostrar(rAsig); return null; }

    Asignatura asignatura = rAsig.data;
    var rGrupo = asignatura.BuscarGrupo(Leer("Código del grupo: "));
    if (!rGrupo.success) { Mostrar(rGrupo); return null; }

    return rGrupo.data;
}

// ---------- Opciones del menú ----------

void CrearAsignatura()
    => Mostrar(docente.AgregarAsignatura(Leer("Código: "), Leer("Nombre: ")));

void CrearGrupo()
{
    var rAsig = docente.BuscarAsignatura(Leer("Código de la asignatura: "));
    if (!rAsig.success) { Mostrar(rAsig); return; }

    Asignatura asignatura = rAsig.data;
    Mostrar(asignatura.AgregarGrupo(Leer("Código del nuevo grupo: ")));
}

void AgregarEstudiante()
{
    Grupo? grupo = SeleccionarGrupo();
    if (grupo == null) return;

    string matricula = Leer("Matrícula: ");
    string nombre = Leer("Nombre: ");
    if (matricula == "" || nombre == "")
    {
        Mostrar(OperationResult.Fail("Matrícula y nombre son obligatorios."));
        return;
    }

    string modalidad = Leer("Modalidad (1=Presencial, 2=A distancia): ");
    Estudiante? estudiante = modalidad switch
    {
        "1" => new EstudiantePresencial(matricula, nombre),
        "2" => new EstudianteDistancia(matricula, nombre),
        _ => null
    };

    if (estudiante == null)
    {
        Mostrar(OperationResult.Fail("Modalidad inválida."));
        return;
    }

    Mostrar(grupo.AgregarEstudiante(estudiante));
}

void RegistrarCalificacion()
{
    Grupo? grupo = SeleccionarGrupo();
    if (grupo == null) return;

    var rEst = grupo.BuscarEstudiante(Leer("Matrícula del estudiante: "));
    if (!rEst.success) { Mostrar(rEst); return; }
    Estudiante estudiante = rEst.data;

    string tipoTxt = Leer("Tipo (1=Examen, 2=Práctica): ");
    if (tipoTxt != "1" && tipoTxt != "2")
    {
        Mostrar(OperationResult.Fail("Tipo de evaluación inválido."));
        return;
    }

    string descripcion = Leer("Descripción (ej. Parcial 1): ");

    if (!double.TryParse(Leer("Nota (0-100): "), out double nota))
    {
        Mostrar(OperationResult.Fail("La nota debe ser un número válido."));
        return;
    }

    Mostrar(estudiante.RegistrarCalificacion(descripcion, (TipoEvaluacion)int.Parse(tipoTxt), nota));
}

void MostrarListado()
{
    Grupo? grupo = SeleccionarGrupo();
    if (grupo == null) return;

    var r = grupo.GenerarListado();
    if (r.success) Console.WriteLine("\n" + r.data);
    else Mostrar(r);
}

void MostrarPorcentaje()
{
    Grupo? grupo = SeleccionarGrupo();
    if (grupo == null) return;

    var r = grupo.CalcularPorcentajeAprobados();
    if (r.success) Console.WriteLine($"[OK] {r.message} Porcentaje de aprobados: {r.data:F2}%");
    else Mostrar(r);
}