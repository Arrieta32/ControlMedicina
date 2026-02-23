// Models/RegistroToma.cs
using System;

namespace ControlMedicina.Models;

public class RegistroToma
{
    public Guid Id { get; set; }
    public Guid ProductoId { get; set; }
    public DateTime Fecha { get; set; }
}
