using GestionUniversitaria.Atributos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionUniversitaria.Entidades
{
    public class Estudiante : Persona
    {
        public double Promedio { get; set; }

        private string carrera;
        private string numeroMatricula;

        [Requerido("La carrera es obligatoria.")]
        public string Carrera
        {
            get => carrera;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("La carrera no puede estar vacía.");
                carrera = value.Trim();
            }
        }

        [Requerido("El número de matrícula es obligatorio.")]
        [Formato(@"^[A-Z]{3}-\d{4}$", "El número de matrícula debe tener el formato XXX-0000.")]
        public string NumeroMatricula
        {
            get => numeroMatricula;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El número de matrícula no puede estar vacío.");
                numeroMatricula = value.Trim();
            }
        }

        [ValidacionRango(15, 100, "La edad mínima para un estudiante es 15 años.")]
        public int Edad => CalcularEdad(FechaNacimiento);

        public Estudiante(string identificacion, string nombre, string apellido, DateTime fechaNacimiento,
                          string carrera, string numeroMatricula)
            : base(identificacion, nombre, apellido, fechaNacimiento)
        {
            Carrera = carrera;
            NumeroMatricula = numeroMatricula;

            if (Edad < 15)
                throw new ArgumentException("La edad mínima para un estudiante es 15 años.");
        }

        public override string ObtenerRol() => "Estudiante";

        public override string ToString()
        {
            return base.ToString() + $", Carrera: {Carrera}, Matrícula: {NumeroMatricula}";
        }

        private int CalcularEdad(DateTime fechaNacimiento)
        {
            var hoy = DateTime.Today;
            var edad = hoy.Year - fechaNacimiento.Year;
            if (fechaNacimiento.Date > hoy.AddYears(-edad)) edad--;
            return edad;
        }

    }
}
