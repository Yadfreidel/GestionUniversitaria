using System;
using System.Collections.Generic;
using System.Linq;
using GestionUniversitaria.Entidades;
using GestionUniversitaria.Modelos;
using GestionUniversitaria.Repositorios;

namespace GestionUniversitaria.Servicios
{
    public class GestorMatriculas
    {
        private readonly Repositorio<Estudiante> _repoEstudiantes;
        private readonly Repositorio<Curso> _repoCursos;
        private readonly Repositorio<Matricula> _repoMatriculas;

        public GestorMatriculas(
            Repositorio<Estudiante> repoEstudiantes,
            Repositorio<Curso> repoCursos,
            Repositorio<Matricula> repoMatriculas)
        {
            _repoEstudiantes = repoEstudiantes ?? throw new ArgumentNullException(nameof(repoEstudiantes));
            _repoCursos = repoCursos ?? throw new ArgumentNullException(nameof(repoCursos));
            _repoMatriculas = repoMatriculas ?? throw new ArgumentNullException(nameof(repoMatriculas));
        }

        /// <summary>
        /// Matricula un estudiante en un curso, verificando duplicados.
        /// </summary>
        public Matricula Matricular(Estudiante estudiante, Curso curso)
        {
            if (estudiante == null)
                throw new ArgumentNullException(nameof(estudiante));

            if (curso == null)
                throw new ArgumentNullException(nameof(curso));

            string idMatricula = $"{estudiante.Identificacion}_{curso.Identificacion}";

            if (_repoMatriculas.BuscarPorId(idMatricula) != null)
                throw new InvalidOperationException("Ya existe una matrícula para este estudiante en este curso.");

            var matricula = new Matricula(idMatricula, estudiante, curso);
            _repoMatriculas.Agregar(matricula);

            return matricula;
        }

        /// <summary>
        /// Obtiene todas las matrículas asociadas a un estudiante.
        /// </summary>
        public IEnumerable<Matricula> ObtenerMatriculasDeEstudiante(string idEstudiante)
        {
            if (string.IsNullOrWhiteSpace(idEstudiante))
                throw new ArgumentException("El ID del estudiante no puede estar vacío.", nameof(idEstudiante));

            return _repoMatriculas.Buscar(m => m.Estudiante.Identificacion == idEstudiante);
        }

        /// <summary>
        /// Obtiene todas las matrículas de un curso específico.
        /// </summary>
        public IEnumerable<Matricula> ObtenerMatriculasDeCurso(string codigoCurso)
        {
            if (string.IsNullOrWhiteSpace(codigoCurso))
                throw new ArgumentException("El código del curso no puede estar vacío.", nameof(codigoCurso));

            return _repoMatriculas.Buscar(m => m.Curso.Identificacion == codigoCurso);
        }

        // ------------------- NUEVAS CONSULTAS CON LINQ/LAMBDA -------------------

        /// <summary>
        /// Top 10 estudiantes con mejor promedio
        /// </summary>
        public List<Estudiante> Top10Estudiantes()
        {
            return _repoEstudiantes.Buscar(e => true)
                .OrderByDescending(e => e.Promedio)
                .Take(10)
                .ToList();
        }

        /// <summary>
        /// Estudiantes en riesgo (promedio < 7)
        /// </summary>
        public List<Estudiante> EstudiantesEnRiesgo()
        {
            return _repoEstudiantes.Buscar(e => true)
                .Where(e => e.Promedio < 7.0)
                .ToList();
        }

        /// <summary>
        /// Cursos más populares según cantidad de estudiantes matriculados
        /// </summary>
        public List<Curso> CursosMasPopulares()
        {
            return _repoCursos.Buscar(c => true)
                .OrderByDescending(c => _repoMatriculas.Buscar(m => m.Curso.Identificacion == c.Identificacion).Count())
                .ToList();
        }

        /// <summary>
        /// Promedio general de todos los estudiantes
        /// </summary>
        public double PromedioGeneral()
        {
            var estudiantes = _repoEstudiantes.Buscar(e => true);
            if (!estudiantes.Any()) return 0;
            return estudiantes.Average(e => e.Promedio);
        }

        /// <summary>
        /// Estadísticas por carrera (cantidad y promedio)
        /// </summary>
        public List<(string Carrera, int Cantidad, double PromedioCarrera)> EstadisticasPorCarrera()
        {
            return _repoEstudiantes.Buscar(e => true)
                .GroupBy(e => e.Carrera)
                .Select(g => (Carrera: g.Key, Cantidad: g.Count(), PromedioCarrera: g.Average(e => e.Promedio)))
                .ToList();
        }

        /// <summary>
        /// Búsqueda flexible de estudiantes con predicado
        /// </summary>
        public List<Estudiante> BuscarEstudiantes(Func<Estudiante, bool> predicado)
        {
            return _repoEstudiantes.Buscar(predicado).ToList();
        }

        /// <summary>
        /// Ejemplos de consultas adicionales con lambda
        /// </summary>
        public List<Estudiante> OrdenarPorNombre()
        {
            return _repoEstudiantes.Buscar(e => true)
                .OrderBy(e => e.Nombre)
                .ToList();
        }

        public List<Estudiante> FiltrarPorEdadMayorA(int edad)
        {
            return _repoEstudiantes.Buscar(e => true)
                .Where(e => e.Edad > edad)
                .ToList();
        }

        public List<Estudiante> FiltrarPromedioYCarrera(double promedioMin, string carrera)
        {
            return _repoEstudiantes.Buscar(e => true)
                .Where(e => e.Promedio >= promedioMin && e.Carrera == carrera)
                .OrderByDescending(e => e.Promedio)
                .ToList();
        }
    }
}
