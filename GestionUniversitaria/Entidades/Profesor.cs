using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionUniversitaria.Entidades
{
    public class Profesor : Persona
    {
        private string departamento;
        private decimal salarioBase;

        public string Departamento
        {
            get => departamento;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El departamento no puede estar vacío.");
                departamento = value.Trim();
            }
        }

        public TipoContrato TipoContrato { get; set; }

        public decimal SalarioBase
        {
            get => salarioBase;
            set
            {
                if (value < 0)
                    throw new ArgumentException("El salario no puede ser negativo.");
                salarioBase = value;
            }
        }

        public Profesor(string identificacion, string nombre, string apellido, DateTime fechaNacimiento,
                        string departamento, TipoContrato tipoContrato, decimal salarioBase)
            : base(identificacion, nombre, apellido, fechaNacimiento)
        {
            if (Edad < 25)
                throw new ArgumentException("La edad mínima para un profesor es 25 años.");
            Departamento = departamento;
            TipoContrato = tipoContrato;
            SalarioBase = salarioBase;
        }

        public override string ObtenerRol() => "Profesor";

        public override string ToString()
        {
            return base.ToString() + $", Departamento: {Departamento}, Contrato: {TipoContrato}, Salario: {SalarioBase:C}";
        }
    }
}
