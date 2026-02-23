// Models/Producto.cs
using System;

namespace ControlMedicina.Models;

public class Producto
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public TipoProducto Tipo { get; set; }
    public string ColorHex { get; set; } = "#000000";
    public int FrecuenciaDias { get; set; }
    public DateTime FechaInicio { get; set; }
}
