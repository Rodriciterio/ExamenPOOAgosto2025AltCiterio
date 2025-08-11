using ExamenPOOAgosto2025Alt.Entidades;

namespace ExamenPOOAgosto2025Alt.Datos
{
    public interface IRepositorio<T>
    {
        IEnumerable<T> ObtenerTodos();
        T ObtenerPorId(int id);
        int ObtenerCantidad();
        bool Agregar(T entidad);
    }

    public interface IRepositorioProductos : IRepositorio<Producto>
    {
        IEnumerable<Producto> ObtenerPorTipo<Tipo>() where Tipo : Producto;

        bool Editar(int id, string descripcion, decimal precio, int stock);
    }

    public interface IRepositorioVentas
    {
        void Agregar(Venta venta);
        void RealizarVenta(int productoId, int cantidad);
    }
}
