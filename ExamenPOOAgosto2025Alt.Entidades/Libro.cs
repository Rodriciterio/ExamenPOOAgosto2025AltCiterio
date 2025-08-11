namespace ExamenPOOAgosto2025Alt.Entidades
{
    public class Libro : Producto
    {
        public string Autor { get; private set; }
        public int CantPaginas { get; private set; }

        public Libro(int id, string descripcion, decimal precio, int stock, string autor, int cantPaginas)
            : base(id, descripcion, precio, stock)
        {
            Autor = autor;
            CantPaginas = cantPaginas;
        }

        public override decimal AplicarDescuento() => Precio * 0.85m;

        public override string MostrarDatos()
        {
            return base.MostrarDatos() + $"\nAutor: {Autor}\nPáginas: {CantPaginas}";
        }
    }
}
