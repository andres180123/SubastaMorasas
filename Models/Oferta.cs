using System;
using System.Collections.Generic;

namespace SubastaMorasas.Models;

public partial class Oferta
{
    public int IdOferta { get; set; }

    public int IdSubasta { get; set; }

    public int IdCliente { get; set; }

    public decimal Monto { get; set; }

    public DateTime FechaOferta { get; set; }

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual Subasta IdSubastaNavigation { get; set; } = null!;
}
