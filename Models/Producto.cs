using System;
using System.Collections.Generic;

namespace SubastaMorasas.Models;

public partial class Producto
{
    public int IdProducto { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string? Categoria { get; set; }

    public decimal PrecioBase { get; set; }

    public int? Stock { get; set; }

    public string? Marca { get; set; }
    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
public string? Imagen { get; set; }
}
