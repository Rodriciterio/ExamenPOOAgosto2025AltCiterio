using ExamenPOOAgosto2025Alt.Entidades;

namespace ExamenPOOAgosto2025Alt.Datos
{
    public class RepositorioProductos : IRepositorioProductos
    {
        private Dictionary<int, Producto> productos;
        private int ultimoId;
        private readonly IArchivo<Producto> archivo;
        private readonly string rutaArchivo = "productos.txt";

        public RepositorioProductos(IArchivo<Producto> archivo)
        {
            this.archivo = archivo;
            var lista = archivo.Leer(rutaArchivo);
            if (lista.Any())
            {
                productos = lista.ToDictionary(p => p.ProductoId);
                ultimoId = productos.Keys.Max();
            }
            else
            {
                productos = new Dictionary<int, Producto>
                {
                    { 1, new Libro(1, "El Principito", 15.50m, 50, "Antoine de Saint-Exupéry", 96) },
                    { 2, new Revista(2, "National Geographic", 8.75m, 25, 452, "Mensual") },
                    { 3, new Diario(3, "La Nación", 1.50m, 100, new DateTime(2025, 8, 9)) }

                };
                ultimoId = productos.Keys.Max();
                GuardarCambios();
            }
        }

        private void GuardarCambios()
        {
            archivo.Guardar(rutaArchivo, productos.Values.ToList());
        }

        public IEnumerable<Producto> ObtenerTodos() => productos.Values;

        public Producto ObtenerPorId(int id) => productos.ContainsKey(id) ? productos[id] : null;

        public int ObtenerCantidad() => productos.Count;

        public bool Agregar(Producto producto)
        {
            if (productos.Values.Any(p => p.ProductoId == producto.ProductoId))
                return false;

            ultimoId++;
            producto.CambiarId(ultimoId);
            productos[ultimoId] = producto;
            GuardarCambios();
            return true;
        }

        public IEnumerable<Producto> ObtenerPorTipo<Tipo>() where Tipo : Producto
        {
            return productos.Values.OfType<Tipo>();
        }

        public bool Borrar(int id)
        {
            bool eliminado = productos.Remove(id);
            if (eliminado) GuardarCambios();
            return eliminado;
        }

        public bool Editar(int id, string descripcion, decimal precio, int stock)
        {
            if (productos.ContainsKey(id))
            {
                var p = productos[id];
                p.CambiarDescripcion(descripcion); 
                p.CambiarPrecio(precio);
                p.CambiarStock(stock);
                GuardarCambios();
                return true;
            }
            return false;
        }
    }
}
