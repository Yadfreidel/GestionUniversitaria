using GestionUniversitaria.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GestionUniversitaria.Repositorios
{
    // Repositorio genérico que funciona con cualquier T que exponga Identificacion (IIdentificable)
    public class Repositorio<T> where T : IIdentificable
    {
        // Diccionario interno: clave = Identificacion, valor = objeto T
        private readonly Dictionary<string, T> items = new Dictionary<string, T>();

        // Agregar: inserta el item si no existe, si existe lanza InvalidOperationException
        public void Agregar(T item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item), "El item no puede ser null.");
            if (string.IsNullOrWhiteSpace(item.Identificacion)) throw new ArgumentException("Identificación inválida.", nameof(item));

            if (items.ContainsKey(item.Identificacion))
                throw new InvalidOperationException($"Ya existe un elemento con la identificación '{item.Identificacion}'.");

            items.Add(item.Identificacion, item);
        }

        // Eliminar: elimina el item por id; devuelve true si eliminó, false si no existía
        public bool Eliminar(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return false;
            return items.Remove(id);
        }

        // BuscarPorId: retorna el objeto si existe; devuelve default(T) (null) si no existe
        public T BuscarPorId(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return default;
            items.TryGetValue(id, out T encontrado);
            return encontrado;
        }

        // ObtenerTodos: devuelve una lista con una copia de los valores actuales
        public List<T> ObtenerTodos()
        {
            return items.Values.ToList();
        }

        // Buscar: recibe un predicado (Func<T,bool>) y devuelve IEnumerable<T> filtrado
        public IEnumerable<T> Buscar(Func<T, bool> predicado)
        {
            if (predicado == null) throw new ArgumentNullException(nameof(predicado));
            return items.Values.Where(predicado);
        }

        // Método auxiliar: verifica existencia
        public bool Existe(string id)
        {
            return !string.IsNullOrWhiteSpace(id) && items.ContainsKey(id);
        }

        // Propiedad Count: número de elementos
        public int Count => items.Count;

        // Vaciar repositorio (útil en pruebas)
        public void Limpiar()
        {
            items.Clear();
        }
    }
}
