namespace ExamenPOOAgosto2025Alt.Entidades
{
    public class Revista : Producto
    {
        public int NumeroEdicion { get; private set; }
        public string Periodicidad { get; private set; }

        public Revista(int id, string descripcion, decimal precio, int stock, int numeroEdicion, string periodicidad)
            : base(id, descripcion, precio, stock)
        {
            NumeroEdicion = numeroEdicion;
            Periodicidad = periodicidad;
        }

        public override decimal AplicarDescuento()
        {
            if (Stock > 20)
                return Precio * 0.90m;
            return Precio;
        }

        public override string MostrarDatos()
        {
            return base.MostrarDatos() + $"\nEdición: {NumeroEdicion}\nPeriodicidad: {Periodicidad}";
        }
    }
}
