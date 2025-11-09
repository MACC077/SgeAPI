using System.ComponentModel.DataAnnotations;

namespace SGEAPI.DTOs.Empleado
{
    public class EmpleadoDTO
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public DateTime FechaContrato { get; set; }
        public double Salario { get; set; }
        public int CargoId { get; set; }
        public string? CargoDescripcion { get; set; } = string.Empty;
        public int DepartamentoId { get; set; }
        public string? DepartamentoDescripcion { get; set; } = string.Empty;
    }
}
