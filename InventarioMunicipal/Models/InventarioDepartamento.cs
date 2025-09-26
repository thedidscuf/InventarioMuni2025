namespace InventarioMunicipal.Models
{
    public class InventarioDepartamento
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public int DepartamentoId { get; set; }
        public decimal CantidadAsignada { get; set; }
        public string ProductoNombre { get; set; } = string.Empty;
        public string DepartamentoNombre { get; set; } = string.Empty;
    }
}