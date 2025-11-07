using GestionUniversitaria.Interfaces;
using System;

namespace GestionUniversitaria.Entidades
{
    public enum TipoContrato
    {
        TiempoCompleto,
        MedioTiempo,
        Contratado
    }

    public abstract class Persona : IIdentificable
    {
        private string identificacion;
        private string nombre;
        private string apellido;
        private DateTime fechaNacimiento;

        // ✅ Implementación de la interfaz IIdentificable
        public string Id => Identificacion;

        public string Identificacion
        {
            get => identificacion;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("La identificación no puede estar vacía.");
                identificacion = value.Trim();
            }
        }

        public string Nombre
        {
            get => nombre;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El nombre no puede estar vacío.");
                nombre = value.Trim();
            }
        }

        public string Apellido
        {
            get => apellido;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El apellido no puede estar vacío.");
                apellido = value.Trim();
            }
        }

        public DateTime FechaNacimiento
        {
            get => fechaNacimiento;
            set
            {
                if (value > DateTime.Now)
                    throw new ArgumentException("La fecha de nacimiento no puede ser en el futuro.");
                fechaNacimiento = value.Date;
            }
        }

        public int Edad
        {
            get
            {
                var hoy = DateTime.Today;
                int edad = hoy.Year - FechaNacimiento.Year;
                if (FechaNacimiento.Date > hoy.AddYears(-edad)) edad--;
                return edad;
            }
        }

        protected Persona(string identificacion, string nombre, string apellido, DateTime fechaNacimiento)
        {
            Identificacion = identificacion;
            Nombre = nombre;
            Apellido = apellido;
            FechaNacimiento = fechaNacimiento;
        }

        // Método abstracto que se implementará en clases hijas (Ej: Estudiante, Profesor)
        public abstract string ObtenerRol();

        public override string ToString()
        {
            return $"{ObtenerRol()}: {Nombre} {Apellido} (ID: {Identificacion}), Edad: {Edad}";
        }
    }
}
