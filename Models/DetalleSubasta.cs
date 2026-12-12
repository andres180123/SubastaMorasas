using System;

namespace SubastaMorasas.Models;

public partial class DetalleSubasta
{
    public int IdDetalle { get; set; }

    public int IdSubasta { get; set; }

    public int IdProducto { get; set; }

    public int Cantidad { get; set; }

    public decimal? PrecioFinal { get; set; }

    public virtual Subasta IdSubastaNavigation { get; set; } = null!;

    public virtual Producto IdProductoNavigation { get; set; } = null!;
}