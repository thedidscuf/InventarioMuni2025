using System;

namespace InventarioMunicipal.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string CodigoInterno { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public decimal CantidadDisponible { get; set; }
        public string UnidadMedida { get; set; } = string.Empty;
        public decimal PrecioUnitario { get; set; }
        public DateTime FechaIngreso { get; set; }
        public string Observaciones { get; set; } = string.Empty;
        public decimal ValorTotal { get; internal set; }
    }
}