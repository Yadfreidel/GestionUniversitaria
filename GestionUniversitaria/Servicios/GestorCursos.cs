using GestionUniversitaria.Entidades;
using GestionUniversitaria.Modelos;
using GestionUniversitaria.Repositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionUniversitaria.Servicios
{
    public class GestorCursos
    {
        private readonly Repositorio<Curso> _repoCursos;

        public GestorCursos(Repositorio<Curso> repoCursos)
        {
            _repoCursos = repoCursos ?? throw new ArgumentNullException(nameof(repoCursos));
        }

        // Agregar un curso
        public void AgregarCurso(Curso curso)
        {
            if (curso == null) throw new ArgumentNullException(nameof(curso));
            _repoCursos.Agregar(curso);
        }

        // Listar todos los cursos
        public List<Curso> ListarCursos()
        {
            return _repoCursos.Buscar(c => true).ToList();
        }

        // Buscar curso por código
        public Curso BuscarCursoPorId(string codigo)
        {
            return _repoCursos.BuscarPorId(codigo);
        }

        // Asignar profesor a un curso
        public void AsignarProfesor(string codigoCurso, Profesor profesor)
        {
            if (string.IsNullOrWhiteSpace(codigoCurso))
                throw new ArgumentException("El código del curso no puede estar vacío.", nameof(codigoCurso));
            if (profesor == null)
                throw new ArgumentNullException(nameof(profesor));

            var curso = _repoCursos.BuscarPorId(codigoCurso);
            if (curso == null)
                throw new InvalidOperationException("Curso no encontrado.");

            curso.ProfesorAsignado = profesor;
        }

        // Modificar curso (reemplaza datos existentes)
        public void ModificarCurso(Curso curso)
        {
            if (curso == null) throw new ArgumentNullException(nameof(curso));
            var existente = _repoCursos.BuscarPorId(curso.Identificacion);
            if (existente == null)
                throw new InvalidOperationException("Curso no encontrado.");

            _repoCursos.Eliminar(curso.Identificacion);
            _repoCursos.Agregar(curso);
        }

        // Eliminar curso por código
        public bool EliminarCurso(string codigo)
        {
            return _repoCursos.Eliminar(codigo);
        }
    }

}
