namespace ExamenPOOAgosto2025Alt.Datos
{
    public interface IArchivo<T>
    {
        void Guardar(string rutaArchivo, List<T> datos);
        List<T> Leer(string rutaArchivo);
    }
}
