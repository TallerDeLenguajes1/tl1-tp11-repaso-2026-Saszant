using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Productos;

string jsonOriginal = File.ReadAllText("productos1.json");
List<Producto> listaOriginal = JsonSerializer.Deserialize<List<Producto>>(jsonOriginal) ?? new List<Producto>();
List<ReporteProducto> listaReporte = new List<ReporteProducto>();

foreach (var P in listaOriginal)
{
    ReporteProducto itemReporte = new ReporteProducto();
    
    itemReporte.Nombre = P.Nombre;
    itemReporte.ValorTotalStock = P.Precio * P.Stock;
    itemReporte.NecesitaRepo = P.Stock < 3; 
    listaReporte.Add(itemReporte);

}

// Usamos WriteIndented para que el archivo JSON quede ordenado y legible
var opciones = new JsonSerializerOptions { WriteIndented = true };
string nuevoJsonParaGuardar = JsonSerializer.Serialize(listaReporte); 
File.WriteAllText("Reporte.json", nuevoJsonParaGuardar);
Console.WriteLine("¡Reporte generado con éxito!");