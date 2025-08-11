using ExamenPOOAgosto2025Alt.Entidades;
using System.Xml.Serialization;

namespace ExamenPOOAgosto2025Alt.Datos
{
    public class ArchivoXml : IArchivo<Venta>
    {
        public void Guardar(string rutaArchivo, List<Venta> datos)
        {
            var serializer = new XmlSerializer(typeof(List<Venta>));
            using (var writer = new StreamWriter(rutaArchivo))
            {
                serializer.Serialize(writer, datos);
            }
        }

        public List<Venta> Leer(string rutaArchivo)
        {
            if (!File.Exists(rutaArchivo))
                return new List<Venta>();

            var serializer = new XmlSerializer(typeof(List<Venta>));
            using (var reader = new StreamReader(rutaArchivo))
            {
                return (List<Venta>)serializer.Deserialize(reader);
            }
        }
    }
}
