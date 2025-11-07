using GestionUniversitaria.Interfaces;
using GestionUniversitaria.Entidades;
using System;

namespace GestionUniversitaria.Modelos
{
    public class Curso : IIdentificable
    {
        // Implementación de la interfaz
        public string Identificacion { get; private set; }

        // Propiedades propias del curso
        public string Nombre { get; set; }
        public int Creditos { get; set; }
        public Profesor ProfesorAsignado { get; set; }

        public Curso(string codigo, string nombre, int creditos, Profesor profesorAsignado = null)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                throw new ArgumentException("El código del curso no puede estar vacío.");

            Identificacion = codigo.Trim();
            Nombre = nombre;
            Creditos = creditos;
            ProfesorAsignado = profesorAsignado;
        }

        public override string ToString()
        {
            var profesor = ProfesorAsignado != null
                ? $"{ProfesorAsignado.Nombre} {ProfesorAsignado.Apellido}"
                : "Sin asignar";

            return $"[{Identificacion}] {Nombre} - Créditos: {Creditos} - Profesor: {profesor}";
        }
    }
}
