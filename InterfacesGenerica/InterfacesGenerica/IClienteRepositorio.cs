using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfacesGenerica
{
    public interface IClienteRepositorio
    {
        void Agregar(string item);
        bool Eliminar(string item);

        List<string> obtenerTdos();
    }
}
