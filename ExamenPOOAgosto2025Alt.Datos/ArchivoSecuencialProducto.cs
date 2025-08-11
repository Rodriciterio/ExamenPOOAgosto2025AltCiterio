using ExamenPOOAgosto2025Alt.Entidades;
using System.Globalization;

namespace ExamenPOOAgosto2025Alt.Datos
{
    public class ArchivoSecuencialProducto : IArchivo<Producto>
    {
        public void Guardar(string rutaArchivo, List<Producto> datos)
        {
            using (var writer = new StreamWriter(rutaArchivo, false))
            {
                foreach (var p in datos)
                {
                    string linea = p switch
                    {
                        Libro l => $"LIBRO|{l.ProductoId}|{l.Descripcion}|{l.Precio.ToString(CultureInfo.InvariantCulture)}|{l.Stock}|{l.Autor}|{l.CantPaginas}",
                        Revista r => $"REVISTA|{r.ProductoId}|{r.Descripcion}|{r.Precio.ToString(CultureInfo.InvariantCulture)}|{r.Stock}|{r.NumeroEdicion}|{r.Periodicidad}",
                        Diario d => $"DIARIO|{d.ProductoId}|{d.Descripcion}|{d.Precio.ToString(CultureInfo.InvariantCulture)}|{d.Stock}|{d.FechaPublicacion:dd/MM/yyyy}",
                        _ => throw new InvalidOperationException("Tipo de producto desconocido")
                    };

                    writer.WriteLine(linea);
                }
            }
        }

        public List<Producto> Leer(string rutaArchivo)
        {
            var lista = new List<Producto>();

            if (!File.Exists(rutaArchivo))
                return lista;

            foreach (var linea in File.ReadAllLines(rutaArchivo))
            {
                var campos = linea.Split('|');

                string tipo = campos[0];
                int id = int.Parse(campos[1]);
                string descripcion = campos[2];
                decimal precio = decimal.Parse(campos[3], CultureInfo.InvariantCulture);
                int stock = int.Parse(campos[4]);

                Producto? p = tipo switch
                {
                    "LIBRO" => new Libro(id, descripcion, precio, stock, campos[5], int.Parse(campos[6])),
                    "REVISTA" => new Revista(id, descripcion, precio, stock, int.Parse(campos[5]), campos[6]),
                    "DIARIO" => new Diario(id, descripcion, precio, stock, DateTime.ParseExact(campos[5], "dd/MM/yyyy", CultureInfo.InvariantCulture)),
                    _ => null
                };

                if (p != null) lista.Add(p);
            }

            return lista;
        }
    }
}
