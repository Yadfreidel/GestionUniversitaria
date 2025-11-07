using GestionUniversitaria.Entidades;
using GestionUniversitaria.Interfaces; // 🔹 Asegúrate de importar esta interfaz
using System;
using System.Collections.Generic;
using System.Linq;

namespace GestionUniversitaria.Modelos
{
    // 🔹 Implementa la interfaz IIdentificable
    public class Matricula : IIdentificable
    {
        public string Identificacion { get; set; }
        public Estudiante Estudiante { get; set; }
        public Curso Curso { get; set; }
        public List<decimal> Calificaciones { get; set; }

        public Matricula()
        {
            Calificaciones = new List<decimal>();
        }

        public Matricula(string idMatricula, Estudiante estudiante, Curso curso)
        {
            Identificacion = idMatricula;
            Estudiante = estudiante;
            Curso = curso;
            Calificaciones = new List<decimal>();
        }

        public void AgregarCalificacion(decimal calificacion)
        {
            Calificaciones.Add(calificacion);
        }

        public decimal CalcularPromedio()
        {
            if (Calificaciones == null || Calificaciones.Count == 0)
                return 0;

            return Calificaciones.Average();
        }

        public override string ToString()
        {
            return $"Matrícula: {Identificacion} | Estudiante: {Estudiante?.Nombre} | Curso: {Curso?.Nombre}";
        }
    }
}
