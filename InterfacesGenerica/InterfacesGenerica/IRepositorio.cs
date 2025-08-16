namespace InterfacesGenerica
{
    public interface IRepositorio<T>
    {
        void Agregar(T item);
        IEnumerable<T> ObtenerTodos();
    }
}
