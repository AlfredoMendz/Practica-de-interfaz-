
using System.ComponentModel;

namespace InterfacesGenerica
{
    public class ClienteRepositorio : IClienteRepositorio
    {
        private List<string> _list = new();
        public void Agregar (string item)
        {
            _list.Add(item);
            Console.WriteLine($"elemento '{item}' agregado .");
        }

        public bool Eliminar(string item)
        {
            bool eliminado = _list.Remove(item);
            
            if (eliminado)
            
                Console.WriteLine("Elimando.");
            
            else
            
                Console.WriteLine("elemento no encontrado");
            
            return eliminado;
        }

        public List<string> obtenerTdos() => _list;
        
    }
}
