using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace SistemaUniversitario
{
    class Program
    {
        // Listas de datos
        static List<Estudiante> estudiantes = new List<Estudiante>();
        static List<Profesor> profesores = new List<Profesor>();
        static List<Curso> cursos = new List<Curso>();
        static List<Matricula> matriculas = new List<Matricula>();

        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== SISTEMA UNIVERSITARIO AVANZADO ===");
            Console.ResetColor();

            // Datos iniciales
            CargarDatosIniciales();

            int opcion;
            do
            {
                MostrarMenu();
                Console.Write("Seleccione una opción: ");
                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    MostrarError("Debe ingresar un número válido.");
                    continue;
                }

                try
                {
                    switch (opcion)
                    {
                        case 1: GestionarEstudiantes(); break;
                        case 2: GestionarProfesores(); break;
                        case 3: GestionarCursos(); break;
                        case 4: MatricularEstudiante(); break;
                        case 5: RegistrarCalificaciones(); break;
                        case 6: VerReportes(); break;
                        case 7: ConsultasAvanzadas(); break;
                        case 8: AnalisisReflection(); break;
                        case 9:
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("Saliendo del sistema...");
                            Console.ResetColor();
                            break;
                        default:
                            MostrarError("Opción no válida.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    MostrarError($"Error: {ex.Message}");
                }

            } while (opcion != 9);
        }

        static void MostrarMenu()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n==== MENÚ PRINCIPAL ====");
            Console.ResetColor();
            Console.WriteLine("1. Gestionar Estudiantes");
            Console.WriteLine("2. Gestionar Profesores");
            Console.WriteLine("3. Gestionar Cursos");
            Console.WriteLine("4. Matricular Estudiante");
            Console.WriteLine("5. Registrar Calificaciones");
            Console.WriteLine("6. Ver Reportes");
            Console.WriteLine("7. Consultas Avanzadas");
            Console.WriteLine("8. Análisis con Reflection");
            Console.WriteLine("9. Salir");
        }

        // ==================== DATOS INICIALES ====================
        static void CargarDatosIniciales()
        {
            estudiantes.Add(new Estudiante { Nombre = "Juan Pérez", Matricula = "2024-001", Carrera = "Ingeniería", Promedio = 8.5 });
            estudiantes.Add(new Estudiante { Nombre = "María López", Matricula = "2024-002", Carrera = "Medicina", Promedio = 9.2 });
            estudiantes.Add(new Estudiante { Nombre = "Pedro Gómez", Matricula = "2024-003", Carrera = "Arquitectura", Promedio = 6.8 });

            profesores.Add(new Profesor { Nombre = "Carlos Rodríguez", Departamento = "Matemáticas", Especialidad = "Cálculo" });
            profesores.Add(new Profesor { Nombre = "Ana Torres", Departamento = "Historia", Especialidad = "Historia Universal" });

            var c1 = new Curso { Nombre = "Cálculo I", Profesor = profesores[0] };
            var c2 = new Curso { Nombre = "Historia Universal", Profesor = profesores[1] };
            cursos.AddRange(new[] { c1, c2 });

            matriculas.Add(new Matricula { Estudiante = estudiantes[0], Curso = c1, Calificaciones = new List<double> { 8.5, 9.0 } });
            matriculas.Add(new Matricula { Estudiante = estudiantes[1], Curso = c2, Calificaciones = new List<double> { 9.5, 9.0 } });
        }

        // ==================== GESTIÓN DE ESTUDIANTES ====================
        static void GestionarEstudiantes()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n--- Gestión de Estudiantes ---");
            Console.ResetColor();
            Console.WriteLine("1. Agregar\n2. Listar\n3. Buscar\n4. Modificar\n5. Eliminar");
            Console.Write("Seleccione una opción: ");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1": AgregarEstudiante(); break;
                case "2": ListarEstudiantes(); break;
                case "3": BuscarEstudiante(); break;
                case "4": ModificarEstudiante(); break;
                case "5": EliminarEstudiante(); break;
                default: MostrarError("Opción no válida."); break;
            }
        }

        static void AgregarEstudiante()
        {
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();
            Console.Write("Matrícula: ");
            string matricula = Console.ReadLine();
            Console.Write("Carrera: ");
            string carrera = Console.ReadLine();

            estudiantes.Add(new Estudiante { Nombre = nombre, Matricula = matricula, Carrera = carrera, Promedio = 0 });
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Estudiante agregado correctamente.");
            Console.ResetColor();
        }

        static void ListarEstudiantes()
        {
            if (!estudiantes.Any())
            {
                MostrarError("No hay estudiantes registrados.");
                return;
            }

            Console.WriteLine("\n--- Lista de Estudiantes ---");
            foreach (var e in estudiantes)
                Console.WriteLine($"Matrícula: {e.Matricula} | Nombre: {e.Nombre} | Carrera: {e.Carrera} | Promedio: {e.Promedio}");
        }

        static void BuscarEstudiante()
        {
            Console.Write("Ingrese matrícula a buscar: ");
            string mat = Console.ReadLine();
            var estudiante = estudiantes.FirstOrDefault(e => e.Matricula == mat);

            if (estudiante == null) MostrarError("Estudiante no encontrado.");
            else Console.WriteLine($"Nombre: {estudiante.Nombre} | Carrera: {estudiante.Carrera} | Promedio: {estudiante.Promedio}");
        }

        static void ModificarEstudiante()
        {
            Console.Write("Ingrese matrícula a modificar: ");
            string mat = Console.ReadLine();
            var estudiante = estudiantes.FirstOrDefault(e => e.Matricula == mat);

            if (estudiante == null) { MostrarError("No encontrado."); return; }

            Console.Write("Nuevo nombre: ");
            estudiante.Nombre = Console.ReadLine();
            Console.Write("Nueva carrera: ");
            estudiante.Carrera = Console.ReadLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Estudiante modificado correctamente.");
            Console.ResetColor();
        }

        static void EliminarEstudiante()
        {
            Console.Write("Ingrese matrícula a eliminar: ");
            string mat = Console.ReadLine();
            var estudiante = estudiantes.FirstOrDefault(e => e.Matricula == mat);

            if (estudiante == null) { MostrarError("No encontrado."); return; }

            estudiantes.Remove(estudiante);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Estudiante eliminado correctamente.");
            Console.ResetColor();
        }

        // ==================== PROFESORES ====================
        static void GestionarProfesores()
        {
            Console.WriteLine("\n--- Gestión de Profesores ---");
            Console.WriteLine("1. Agregar\n2. Listar\n3. Buscar\n4. Modificar\n5. Eliminar");
            Console.Write("Seleccione una opción: ");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1": AgregarProfesor(); break;
                case "2": ListarProfesores(); break;
                case "3": BuscarProfesor(); break;
                case "4": ModificarProfesor(); break;
                case "5": EliminarProfesor(); break;
                default: MostrarError("Opción no válida."); break;
            }
        }

        static void AgregarProfesor()
        {
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();
            Console.Write("Departamento: ");
            string departamento = Console.ReadLine();
            Console.Write("Especialidad: ");
            string especialidad = Console.ReadLine();

            profesores.Add(new Profesor { Nombre = nombre, Departamento = departamento, Especialidad = especialidad });

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Profesor agregado correctamente.");
            Console.ResetColor();
        }

        static void ListarProfesores()
        {
            if (!profesores.Any())
            {
                MostrarError("No hay profesores registrados.");
                return;
            }
            Console.WriteLine("\n--- Lista de Profesores ---");
            foreach (var p in profesores)
                Console.WriteLine($"Nombre: {p.Nombre} | Departamento: {p.Departamento} | Especialidad: {p.Especialidad}");
        }

        static void BuscarProfesor()
        {
            Console.Write("Ingrese nombre: ");
            string nombre = Console.ReadLine();
            var profesor = profesores.FirstOrDefault(p => p.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));

            if (profesor == null) MostrarError("Profesor no encontrado.");
            else Console.WriteLine($"Depto: {profesor.Departamento}, Especialidad: {profesor.Especialidad}");
        }

        static void ModificarProfesor()
        {
            Console.Write("Ingrese nombre del profesor: ");
            string nombre = Console.ReadLine();
            var profesor = profesores.FirstOrDefault(p => p.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));

            if (profesor == null) { MostrarError("No encontrado."); return; }

            Console.Write("Nuevo departamento: ");
            profesor.Departamento = Console.ReadLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Profesor modificado correctamente.");
            Console.ResetColor();
        }

        static void EliminarProfesor()
        {
            Console.Write("Ingrese nombre a eliminar: ");
            string nombre = Console.ReadLine();
            var profesor = profesores.FirstOrDefault(p => p.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));

            if (profesor == null) { MostrarError("No encontrado."); return; }

            profesores.Remove(profesor);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Profesor eliminado correctamente.");
            Console.ResetColor();
        }

        // ==================== CURSOS ====================
        static void GestionarCursos()
        {
            Console.WriteLine("\n--- Gestión de Cursos ---");
            Console.WriteLine("1. Agregar\n2. Listar\n3. Asignar Profesor");
            Console.Write("Seleccione una opción: ");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1": RegistrarCurso(); break;
                case "2": ListarCursos(); break;
                case "3": AsignarProfesor(); break;
                default: MostrarError("Opción no válida."); break;
            }
        }

        static void RegistrarCurso()
        {
            Console.Write("Nombre del curso: ");
            string nombre = Console.ReadLine();
            cursos.Add(new Curso { Nombre = nombre });
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Curso registrado correctamente.");
            Console.ResetColor();
        }

        static void ListarCursos()
        {
            if (!cursos.Any())
            {
                MostrarError("No hay cursos registrados.");
                return;
            }
            Console.WriteLine("\n--- Lista de Cursos ---");
            foreach (var c in cursos)
                Console.WriteLine($"Curso: {c.Nombre} | Profesor: {(c.Profesor != null ? c.Profesor.Nombre : "No asignado")}");
        }

        static void AsignarProfesor()
        {
            Console.Write("Ingrese nombre del curso: ");
            string cursoNombre = Console.ReadLine();
            var curso = cursos.FirstOrDefault(c => c.Nombre.Equals(cursoNombre, StringComparison.OrdinalIgnoreCase));

            if (curso == null) { MostrarError("Curso no encontrado."); return; }

            Console.Write("Ingrese nombre del profesor: ");
            string profNombre = Console.ReadLine();
            var profesor = profesores.FirstOrDefault(p => p.Nombre.Equals(profNombre, StringComparison.OrdinalIgnoreCase));

            if (profesor == null) { MostrarError("Profesor no encontrado."); return; }

            curso.Profesor = profesor;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Profesor asignado correctamente.");
            Console.ResetColor();
        }

        // ==================== MATRÍCULAS ====================
        static void MatricularEstudiante()
        {
            Console.Write("Ingrese matrícula del estudiante: ");
            string mat = Console.ReadLine();
            var estudiante = estudiantes.FirstOrDefault(e => e.Matricula == mat);
            if (estudiante == null) { MostrarError("Estudiante no encontrado."); return; }

            Console.Write("Ingrese nombre del curso: ");
            string cursoNombre = Console.ReadLine();
            var curso = cursos.FirstOrDefault(c => c.Nombre.Equals(cursoNombre, StringComparison.OrdinalIgnoreCase));
            if (curso == null) { MostrarError("Curso no encontrado."); return; }

            var matricula = new Matricula { Estudiante = estudiante, Curso = curso };
            matriculas.Add(matricula);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Estudiante matriculado correctamente.");
            Console.ResetColor();
        }

        // ==================== CALIFICACIONES ====================
        static void RegistrarCalificaciones()
        {
            Console.Write("Ingrese matrícula del estudiante: ");
            string mat = Console.ReadLine();
            var matricula = matriculas.FirstOrDefault(m => m.Estudiante.Matricula == mat);

            if (matricula == null)
            {
                MostrarError("Matrícula no encontrada.");
                return;
            }

            Console.Write("Ingrese calificación (0-100): ");
            if (!double.TryParse(Console.ReadLine(), out double nota) || nota < 0 || nota > 100)
            {
                MostrarError("Calificación inválida.");
                return;
            }

            matricula.Calificaciones.Add(nota);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Calificación registrada correctamente.");
            Console.ResetColor();
        }

        // ==================== REPORTES ====================
        static void VerReportes()
        {
            Console.WriteLine("\n--- Reportes ---");
            Console.WriteLine("1. Estudiantes\n2. Cursos\n3. Estadísticas");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1": ListarEstudiantes(); break;
                case "2": ListarCursos(); break;
                case "3":
                    Console.WriteLine($"Total estudiantes: {estudiantes.Count}, Total cursos: {cursos.Count}");
                    break;
                default:
                    MostrarError("Opción no válida.");
                    break;
            }
        }

        // ==================== CONSULTAS AVANZADAS ====================
        static void ConsultasAvanzadas()
        {
            Console.WriteLine("\n--- Consultas Avanzadas ---");
            Console.WriteLine("1. Top 3 Estudiantes");
            Console.WriteLine("2. Estudiantes en Riesgo (Promedio < 7)");
            Console.WriteLine("3. Cursos Más Populares");
            Console.Write("Seleccione una opción: ");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    var top = estudiantes.OrderByDescending(e => e.Promedio).Take(3);
                    foreach (var e in top)
                        Console.WriteLine($"{e.Nombre} - Promedio: {e.Promedio}");
                    break;

                case "2":
                    var riesgo = estudiantes.Where(e => e.Promedio < 7);
                    foreach (var e in riesgo)
                        Console.WriteLine($"{e.Nombre} - Promedio: {e.Promedio}");
                    break;

                case "3":
                    var populares = cursos.OrderByDescending(c => matriculas.Count(m => m.Curso == c)).Take(3);
                    foreach (var c in populares)
                        Console.WriteLine($"{c.Nombre} - Matrículas: {matriculas.Count(m => m.Curso == c)}");
                    break;

                default:
                    MostrarError("Opción no válida.");
                    break;
            }
        }

        // ==================== REFLECTION ====================
        static void AnalisisReflection()
        {
            Console.WriteLine("\n--- Análisis con Reflection ---");
            var tipo = typeof(Estudiante);
            Console.WriteLine($"Clase: {tipo.Name}");
            Console.WriteLine("Propiedades:");
            foreach (var prop in tipo.GetProperties())
                Console.WriteLine($"- {prop.Name} ({prop.PropertyType.Name})");
        }

        // ==================== UTILIDADES ====================
        static void MostrarError(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(mensaje);
            Console.ResetColor();
        }
    }

    // ===== CLASES MODELO =====
    class Estudiante
    {
        public string Nombre { get; set; }
        public string Matricula { get; set; }
        public string Carrera { get; set; }
        public double Promedio { get; set; }
    }

    class Profesor
    {
        public string Nombre { get; set; }
        public string Departamento { get; set; }
        public string Especialidad { get; set; }
    }

    class Curso
    {
        public string Nombre { get; set; }
        public Profesor Profesor { get; set; }
    }

    class Matricula
    {
        public Estudiante Estudiante { get; set; }
        public Curso Curso { get; set; }
        public List<double> Calificaciones { get; set; } = new List<double>();
    }
}

