using ExamenPOOAgosto2025Alt.Entidades;

namespace ExamenPOOAgosto2025Alt.Datos
{
    public class RepositorioVentas : IRepositorioVentas
    {
        private List<Venta> ventas;
        private readonly IRepositorioProductos repoProductos;
        private readonly IArchivo<Venta> archivo;
        private readonly string rutaArchivo = "ventas.xml";

        public RepositorioVentas(IRepositorioProductos repoProd, IArchivo<Venta> archivo)
        {
            repoProductos = repoProd;
            this.archivo = archivo;

            ventas = archivo.Leer(rutaArchivo);
        }

        private void GuardarCambios()
        {
            archivo.Guardar(rutaArchivo, ventas);
        }

        public void Agregar(Venta venta)
        {
            ventas.Add(venta);
            GuardarCambios();
        }

        public void RealizarVenta(int productoId, int cantidad)
        {
            var producto = repoProductos.ObtenerPorId(productoId);
            if (producto != null && producto.Stock >= cantidad)
            {
                producto.Stock -= cantidad;

                repoProductos.Editar(producto.ProductoId, producto.Descripcion, producto.Precio, producto.Stock);

                var venta = new Venta(producto, cantidad);
                Agregar(venta);
                Console.WriteLine("Venta realizada: " + venta);
            }
            else
            {
                Console.WriteLine("Stock insuficiente o producto inexistente.");
            }
        }

    }
}
