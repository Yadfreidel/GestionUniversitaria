using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionUniversitaria.Atributos
{
    [AttributeUsage(AttributeTargets.Property)] // Solo propiedades numéricas
    public class ValidacionRangoAttribute : Attribute
    {
        public double Min { get; }
        public double Max { get; }
        public string Mensaje { get; }

        public ValidacionRangoAttribute(double min, double max, string mensaje = "Valor fuera de rango.")
        {
            Min = min;
            Max = max;
            Mensaje = mensaje;
        }
    }
}
