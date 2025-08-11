using ExamenPOOAgosto2025Alt.Datos;
using ExamenPOOAgosto2025Alt.Entidades;

namespace ExamenPOOAgosto2025.Consola
{
     class Program
    {
        static void Main(string[] args)
        {
            var repoProd = new RepositorioProductos();
            var repoVentas = new RepositorioVentas(repoProd);

            while (true)
            {
                Console.WriteLine("\n=== QUIOSCO DIGITAL ===");
                Console.WriteLine("1. Listar productos");
                Console.WriteLine("2. Filtrar por tipo");
                Console.WriteLine("3. Realizar venta");
                Console.WriteLine("0. Salir");
                Console.Write("Opción: ");
                var opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        foreach (var p in repoProd.ObtenerTodos())
                            Console.WriteLine(p.MostrarDatos() + "\n---");
                        break;

                    case "2":
                        Console.WriteLine("1. Libros | 2. Revistas | 3. Diarios");
                        var tipo = Console.ReadLine();
                        if (tipo == "1")
                            foreach (var p in repoProd.ObtenerPorTipo<Libro>())
                                Console.WriteLine(p.MostrarDatos() + "\n---");
                        else if (tipo == "2")
                            foreach (var p in repoProd.ObtenerPorTipo<Revista>())
                                Console.WriteLine(p.MostrarDatos() + "\n---");
                        else if (tipo == "3")
                            foreach (var p in repoProd.ObtenerPorTipo<Diario>())
                                Console.WriteLine(p.MostrarDatos() + "\n---");
                        break;

                    case "3":
                        Console.Write("Ingrese ID del producto: ");
                        int id = int.Parse(Console.ReadLine());
                        Console.Write("Cantidad: ");
                        int cant = int.Parse(Console.ReadLine());
                        repoVentas.RealizarVenta(id, cant);
                        break;

                    case "0":
                        return;
                }
            }
        }
    }
}
    }
}
