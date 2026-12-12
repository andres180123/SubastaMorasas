using System;
using System.Collections.Generic;

namespace SubastaMorasas.Models;

public partial class Empleado
{
    public int IdEmpleado { get; set; }

    public string Nombre { get; set; } = null!;

    public string Cargo { get; set; } = null!;

    public string? Telefono { get; set; }

    public string? Correo { get; set; }

    public virtual ICollection<Subasta> Subasta { get; set; } = new List<Subasta>();
}
