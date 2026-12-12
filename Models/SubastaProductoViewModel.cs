using System;
using System.Collections.Generic;

namespace SubastaMorasas.Models
{
    public class SubastaProductoViewModel
    {
        public int IdSubasta { get; set; }

        public int IdProducto { get; set; }

        public string NombreProducto { get; set; } = "";

        public string Marca { get; set; } = "";

        public string Categoria { get; set; } = "";

        public decimal PrecioBase { get; set; }

        public int Cantidad { get; set; }

        public decimal? PrecioFinal { get; set; }

        public decimal OfertaActual { get; set; }

        // =========================
        // INFORMACIÓN DE LA SUBASTA
        // =========================

        public string EstadoSubasta { get; set; } = "Activa";

        public DateTime? FechaFin { get; set; }

        // =========================
        // GANADOR
        // =========================

        public int? IdClienteGanador { get; set; }

        public string NombreGanador { get; set; } = "";

        public decimal? OfertaGanadora { get; set; }

        // =========================
        // OFERTAS
        // =========================

        public List<Oferta> Ofertas { get; set; } = new List<Oferta>();

        // Clientes disponibles para realizar ofertas
        public List<Cliente> Clientes { get; set; } = new List<Cliente>();
    }
}