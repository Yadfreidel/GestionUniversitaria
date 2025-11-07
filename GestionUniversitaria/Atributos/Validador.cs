using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionUniversitaria.Atributos
{
    public static class Validador
    {
        public static List<string> Validar(object instancia)
        {
            var errores = new List<string>();

            if (instancia == null)
            {
                errores.Add("La instancia no puede ser nula.");
                return errores;
            }

            var tipo = instancia.GetType();
            var propiedades = tipo.GetProperties();

            foreach (var prop in propiedades)
            {
                var valor = prop.GetValue(instancia);
                var atributos = prop.GetCustomAttributes(true);

                foreach (var atributo in atributos)
                {
                    switch (atributo)
                    {
                        case RequeridoAttribute req when valor == null || string.IsNullOrWhiteSpace(valor.ToString()):
                            errores.Add($"{prop.Name}: {req.Mensaje}");
                            break;

                        case ValidacionRangoAttribute rango when valor is IConvertible:
                            double valNum = Convert.ToDouble(valor);
                            if (valNum < rango.Min || valNum > rango.Max)
                                errores.Add($"{prop.Name}: {rango.Mensaje}");
                            break;

                        case FormatoAttribute formato when valor is string strVal:
                            if (!formato.EsValido(strVal))
                                errores.Add($"{prop.Name}: {formato.Mensaje}");
                            break;
                    }
                }
            }

            return errores;
        }
    }
}
