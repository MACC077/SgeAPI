using System.ComponentModel.DataAnnotations;

namespace SGEAPI.DTOs.Empleado
{
    public class EmpleadoCreateDTO
    {
        [Required] public string NombreCompleto { get; set; } = null!;
        [Required] public DateTime FechaContrato { get; set; }
        [Required] public double Salario { get; set; }
        [Required] public int CargoId { get; set; }
        [Required] public int DepartamentoId { get; set; }
    }
}
