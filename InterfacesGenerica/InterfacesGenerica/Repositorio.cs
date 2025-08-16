
namespace InterfacesGenerica
{
    public class Repositorio<T> : IRepositorio<T>
    {
        private List<T> _items = new();
        public void Agregar(T item) => _items.Add(item);
        

        public IEnumerable<T> ObtenerTodos() => _items;

    }

}
