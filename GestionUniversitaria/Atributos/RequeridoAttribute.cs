using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionUniversitaria.Atributos
{
    [AttributeUsage(AttributeTargets.Property)] // Solo para propiedades
    public class RequeridoAttribute : Attribute
    {
        public string Mensaje { get; }

        public RequeridoAttribute(string mensaje = "El campo es obligatorio.")
        {
            Mensaje = mensaje;
        }
    }
}
