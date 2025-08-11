using ExamenPOOAgosto2025Alt.Datos;
using ExamenPOOAgosto2025Alt.Entidades;

namespace ExamenPOOAgosto2025Alt.Consola
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IArchivo<Producto> archivoProductos = new ArchivoSecuencialProducto();
            var repoProd = new RepositorioProductos(archivoProductos);

            IArchivo<Venta> archivoVentas = new ArchivoXml();
            var repoVentas = new RepositorioVentas(repoProd, archivoVentas);

            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("╔═════════════════════════╗");
                Console.WriteLine("║    MENÚ PRINCIPAL       ║");
                Console.WriteLine("╠═════════════════════════╣");
                Console.WriteLine("║ 1 - Listar Todos        ║");
                Console.WriteLine("║ 2 - Listar por Tipos    ║");
                Console.WriteLine("║ 3 - Agregar Producto    ║");
                Console.WriteLine("║ 4 - Borrar Producto     ║");
                Console.WriteLine("║ 5 - Editar Producto     ║");
                Console.WriteLine("║ 6 - Ventas              ║");
                Console.WriteLine("║ Q - Salir               ║");
                Console.WriteLine("╚═════════════════════════╝");
                Console.WriteLine("\nSeleccione una opción:");

                string? opcionSeleccionada = Console.ReadLine();

                switch (opcionSeleccionada)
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
                        AgregarProducto(repoProd);
                        
                        break;
                    case "4":
                        BorrarProducto(repoProd);
                        
                        break;

                    case "5":
                        EditarProducto(repoProd);
                        
                        break;
                    case "6": 
                        RealizarVenta(repoVentas);
                        
                        break;

                    case "Q":
                    case "q":
                        continuar = false;
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    default:
                        // Manejo de opciones inválidas
                        Console.WriteLine("Opción inválida. Por favor, seleccione una opción del 1 al 5.");
                        break;
                }

                if (continuar)
                {
                    Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
                    Console.ReadKey();
                }
            }
        }

        private static void RealizarVenta(RepositorioVentas repoVentas)
        {
            Console.Write("Ingrese ID del producto a vender: ");
            int idVenta = int.Parse(Console.ReadLine());
            Console.Write("Cantidad a vender: ");
            int cantVenta = int.Parse(Console.ReadLine());
            repoVentas.RealizarVenta(idVenta, cantVenta);
        }

        private static void EditarProducto(RepositorioProductos repoProd)
        {
            Console.Write("Ingrese ID del producto a editar: ");
            int idEditar = int.Parse(Console.ReadLine());
            var prodEditar = repoProd.ObtenerPorId(idEditar);
            if (prodEditar != null)
            {
                Console.WriteLine("Editando: " + prodEditar.MostrarDatos());
                Console.Write("Nueva descripción: ");
                string nuevaDesc = Console.ReadLine();
                Console.Write("Nuevo precio: ");
                decimal nuevoPrecio = decimal.Parse(Console.ReadLine());
                Console.Write("Nuevo stock: ");
                int nuevoStock = int.Parse(Console.ReadLine());

                repoProd.Editar(idEditar, nuevaDesc, nuevoPrecio, nuevoStock);
                Console.WriteLine("Producto editado correctamente.");
            }
            else
            {
                Console.WriteLine("Producto no encontrado.");
            }   
        }

        private static void BorrarProducto(RepositorioProductos repoProd)
        {
            Console.Write("Ingrese ID del producto a borrar: ");
            int idBorrar = int.Parse(Console.ReadLine());
            var prodBorrar = repoProd.ObtenerPorId(idBorrar);
            if (prodBorrar != null)
            {
                repoProd.Borrar(idBorrar);
                Console.WriteLine("Producto eliminado.");
            }
            else
            {
                Console.WriteLine("Producto no encontrado.");
            }
        }

        private static void AgregarProducto(RepositorioProductos repoProd)
        {
            Console.WriteLine("Seleccione tipo de producto:");
            Console.WriteLine("1 - Libro");
            Console.WriteLine("2 - Revista");
            Console.WriteLine("3 - Diario");
            string tipoNuevo = Console.ReadLine();

            Console.Write("Descripción: ");
            string descripcion = Console.ReadLine();

            Console.Write("Precio: ");
            decimal precio = decimal.Parse(Console.ReadLine());

            Console.Write("Stock: ");
            int stock = int.Parse(Console.ReadLine());

            Producto nuevoProd = null;

            switch (tipoNuevo)
            {
                case "1":
                    Console.Write("Autor: ");
                    string autor = Console.ReadLine();
                    Console.Write("Cantidad de páginas: ");
                    int paginas = int.Parse(Console.ReadLine());
                    nuevoProd = new Libro(0, descripcion, precio, stock, autor, paginas);
                    break;

                case "2":
                    Console.Write("Número de edición: ");
                    int edicion = int.Parse(Console.ReadLine());
                    Console.Write("Periodicidad: ");
                    string periodicidad = Console.ReadLine();
                    nuevoProd = new Revista(0, descripcion, precio, stock, edicion, periodicidad);
                    break;

                case "3":
                    Console.Write("Fecha de publicación (dd/mm/yyyy): ");
                    DateTime fecha = DateTime.Parse(Console.ReadLine());
                    nuevoProd = new Diario(0, descripcion, precio, stock, fecha);
                    break;

                default:
                    Console.WriteLine("Tipo no válido.");
                    break;
            }
            if (nuevoProd != null)
            {
                if (repoProd.Agregar(nuevoProd))
                    Console.WriteLine("Producto agregado con éxito.");
                else
                    Console.WriteLine("No se pudo agregar el producto (ya existe).");
            }
        }
    }
}
