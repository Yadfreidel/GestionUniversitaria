using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionUniversitaria.Servicios
{
    public class AnalizadorReflection
    {
        // Muestra todas las propiedades de un tipo
        public void MostrarPropiedades(Type tipo)
        {
            foreach (var prop in tipo.GetProperties())
            {
                Console.WriteLine($"{prop.Name} ({prop.PropertyType.Name})");
            }
        }

        // Muestra todos los métodos públicos
        public void MostrarMetodos(Type tipo)
        {
            foreach (var metodo in tipo.GetMethods())
            {
                Console.WriteLine(metodo.Name);
            }
        }

        // Crear instancia dinámica
        public object CrearInstanciaDinamica(Type tipo, params object[] parametros)
        {
            return Activator.CreateInstance(tipo, parametros);
        }

        // Invocar un método dinámicamente
        public object InvocarMetodo(object instancia, string nombreMetodo, params object[] parametros)
        {
            var metodo = instancia.GetType().GetMethod(nombreMetodo);
            return metodo.Invoke(instancia, parametros);
        }
    }
}
