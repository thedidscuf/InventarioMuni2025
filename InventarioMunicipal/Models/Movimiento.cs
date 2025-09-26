using System;

namespace InventarioMunicipal.Models
{
    public class Movimiento
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public string TipoMovimiento { get; set; } = string.Empty; // "ENTRADA" o "SALIDA"
        public decimal Cantidad { get; set; }
        public DateTime FechaMovimiento { get; set; }
        public string Observaciones { get; set; } = string.Empty;
        public string ProductoNombre { get; set; } = string.Empty;
        public int? DepartamentoId { get; set; }
        public string DepartamentoNombre { get; set; } = string.Empty;
    }
}