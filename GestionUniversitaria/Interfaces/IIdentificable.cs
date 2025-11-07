using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionUniversitaria.Interfaces
{
    // Interfaz simple que obliga a exponer una Identificacion (solo lectura).
    public interface IIdentificable
    {
        string Identificacion { get; }
    }
}
