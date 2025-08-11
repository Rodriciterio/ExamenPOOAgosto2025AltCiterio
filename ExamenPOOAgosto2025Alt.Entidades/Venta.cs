using ExamenPOOAgosto2025Alt.Entidades;
using System.Xml.Serialization;

public class Venta
{
    public Venta() { }

    [XmlIgnore]
    public DateTime FechaVenta { get; private set; }

    [XmlElement("FechaVenta")]
    public string FechaVentaString
    {
        get => FechaVenta.ToString("o");
        set => FechaVenta = DateTime.Parse(value);
    }

    [XmlElement("Descripcion")]
    public string XmlDescripcion { get; set; } 

    [XmlIgnore]
    public string Descripcion
    {
        get => XmlDescripcion;
        private set => XmlDescripcion = value;
    }

    [XmlElement("Cantidad")]
    public int XmlCantidad { get; set; }

    [XmlIgnore]
    public int Cantidad
    {
        get => XmlCantidad;
        private set => XmlCantidad = value;
    }

    [XmlElement("PrecioUnitario")]
    public decimal XmlPrecioUnitario { get; set; }

    [XmlIgnore]
    public decimal PrecioUnitario
    {
        get => XmlPrecioUnitario;
        private set => XmlPrecioUnitario = value;
    }

    [XmlElement("ProductoId")]
    public int XmlProductoId { get; set; }

    [XmlIgnore]
    public int ProductoId
    {
        get => XmlProductoId;
        private set => XmlProductoId = value;
    }

    [XmlIgnore]
    public decimal Total => Cantidad * PrecioUnitario;

    public Venta(Producto producto, int cantidad)
    {
        FechaVenta = DateTime.Now;
        Descripcion = $"Venta de {producto.Descripcion}";
        Cantidad = cantidad;
        PrecioUnitario = producto.AplicarDescuento();
        ProductoId = producto.ProductoId;
    }

    public override string ToString()
    {
        return $"{FechaVenta:dd/MM/yyyy} - {Descripcion} x{Cantidad} - Total: {Total:C}";
    }
}
