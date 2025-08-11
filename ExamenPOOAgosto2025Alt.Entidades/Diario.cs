namespace ExamenPOOAgosto2025Alt.Entidades
{
    public class Diario : Producto
    {
        public DateTime FechaPublicacion { get; private set; }

        public Diario(int id, string descripcion, decimal precio, int stock, DateTime fecha)
            : base(id, descripcion, precio, stock)
        {
            FechaPublicacion = fecha;
        }

        public override decimal AplicarDescuento() => Precio;

        public override string MostrarDatos()
        {
            return base.MostrarDatos() + $"\nFecha: {FechaPublicacion:dd/MM/yyyy}";
        }
    }
}
