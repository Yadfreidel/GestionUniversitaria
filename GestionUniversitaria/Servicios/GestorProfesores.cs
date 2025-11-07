using GestionUniversitaria.Entidades;
using GestionUniversitaria.Repositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionUniversitaria.Servicios
{
    public class GestorProfesores
    {
        private readonly Repositorio<Profesor> _repoProfesores;

        public GestorProfesores(Repositorio<Profesor> repoProfesores)
        {
            _repoProfesores = repoProfesores ?? throw new ArgumentNullException(nameof(repoProfesores));
        }

        // Agregar un profesor
        public void AgregarProfesor(Profesor profesor)
        {
            if (profesor == null) throw new ArgumentNullException(nameof(profesor));
            _repoProfesores.Agregar(profesor);
        }

        // Listar todos los profesores
        public List<Profesor> ListarProfesores()
        {
            return _repoProfesores.Buscar(p => true).ToList();
        }

        // Buscar profesor por ID
        public Profesor BuscarProfesorPorId(string id)
        {
            return _repoProfesores.BuscarPorId(id);
        }

        // Modificar profesor (reemplaza los datos existentes)
        public void ModificarProfesor(Profesor profesor)
        {
            if (profesor == null) throw new ArgumentNullException(nameof(profesor));
            var existente = _repoProfesores.BuscarPorId(profesor.Identificacion);
            if (existente == null)
                throw new InvalidOperationException("Profesor no encontrado.");

            // Eliminar y agregar nuevamente
            _repoProfesores.Eliminar(profesor.Identificacion);
            _repoProfesores.Agregar(profesor);
        }

        // Eliminar profesor por ID
        public bool EliminarProfesor(string id)
        {
            return _repoProfesores.Eliminar(id);
        }
    }
}
