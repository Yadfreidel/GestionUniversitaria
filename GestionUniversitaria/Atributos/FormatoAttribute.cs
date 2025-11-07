using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace GestionUniversitaria.Atributos
{
    [AttributeUsage(AttributeTargets.Property)] // Solo propiedades string
    public class FormatoAttribute : Attribute
    {
        public string Patron { get; }
        public string Mensaje { get; }

        public FormatoAttribute(string patron, string mensaje = "Formato inválido.")
        {
            Patron = patron;
            Mensaje = mensaje;
        }

        public bool EsValido(string valor)
        {
            return Regex.IsMatch(valor, Patron);
        }
    }
}
