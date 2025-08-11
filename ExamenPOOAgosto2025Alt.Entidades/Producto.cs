namespace ExamenPOOAgosto2025Alt.Entidades
{
    public abstract class Producto
    {
        public int ProductoId { get; private set; }
        public string Descripcion { get; private set; }
        public decimal Precio { get; private set; }
        public int Stock { get; set; }

        protected Producto(int id, string descripcion, decimal precio, int stock)
        {
            ProductoId = id;
            Descripcion = descripcion;
            Precio = precio;
            Stock = stock;
        }

        public abstract decimal AplicarDescuento();

        public virtual string MostrarDatos()
        {
            return $"ID: {ProductoId}\nDescripción: {Descripcion}\nPrecio: {Precio:C}\nStock: {Stock}";
        }

        public override bool Equals(object obj)
        {
            if (obj is Producto otro)
            {
                return GetType() == otro.GetType() &&
                       ProductoId == otro.ProductoId &&
                       Descripcion == otro.Descripcion;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(GetType(), ProductoId, Descripcion);
        }

        public void CambiarDescripcion(string descripcion)
        {
            Descripcion = descripcion;
        }

        public void CambiarPrecio(decimal precio)
        {
            Precio = precio;
        }

        public void CambiarStock(int stock)
        {
            Stock = stock;
        }

        public void CambiarId(int id)
        {
            ProductoId = id;
        }
    }
}
