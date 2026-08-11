namespace Productos;

// Molde para leer el archivo original
public class Producto
{
    public string? Nombre { get; set; }
    public double Precio { get; set; }
    public int Stock { get; set; }
}

// Molde exclusivo para el reporte (Solo lo que pide el Punto 4)
public class ReporteProducto
{
    public string? Nombre { get; set; }
    public double ValorTotalStock { get; set; }
    public bool NecesitaRepo { get; set; }
}