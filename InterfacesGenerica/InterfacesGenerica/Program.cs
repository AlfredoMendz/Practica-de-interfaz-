using InterfacesGenerica;

Console.WriteLine("Interfaces");

IClienteRepositorio clienteRepositorio = new ClienteRepositorio();

clienteRepositorio.Agregar("Juan");
clienteRepositorio.Agregar("Ana");
clienteRepositorio.Agregar("Pedro");


Console.WriteLine("Listado actual");

foreach (var item in clienteRepositorio.obtenerTdos())
{
    Console.WriteLine(item);
}

clienteRepositorio.Eliminar("Juan");

Console.WriteLine("Listadp despues de eliminar");

foreach (var item in clienteRepositorio.obtenerTdos())
{
    Console.WriteLine(item);
}

Console.WriteLine("Interfaces Genericas");

IRepositorio<string> repoFrutas = new Repositorio<string>();
repoFrutas.Agregar("Pera");
repoFrutas.Agregar("Piña");
repoFrutas.Agregar("Fresa");

foreach (var item in repoFrutas.ObtenerTodos())

    Console.WriteLine($"Fruta: {item}");

IRepositorio<Cliente> repoCliente = new Repositorio<Cliente>();
repoCliente.Agregar(new Cliente { id = 1, Nombre = "Juan Perez"});
repoCliente.Agregar(new Cliente { id = 2, Nombre = "Ana Perez" });

foreach (var item in repoCliente.ObtenerTodos())

    Console.WriteLine($"Cliente: {item.Nombre}");




Console.ReadLine();

class Cliente
{
    public int id { get; set; }
    public string Nombre { get; set; }
}

