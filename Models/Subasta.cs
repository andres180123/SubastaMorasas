using System;
using System.Collections.Generic;

namespace SubastaMorasas.Models;

public partial class Subasta
{
    public int IdSubasta { get; set; }

    public DateOnly Fecha { get; set; }

    public int IdCliente { get; set; }

    public int IdEmpleado { get; set; }

    public decimal? Total { get; set; }
    
    public int? IdClienteGanador { get; set; }

    public DateTime? FechaFin { get; set; }

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;

    public virtual ICollection<Oferta> Oferta { get; set; } = new List<Oferta>();
}
