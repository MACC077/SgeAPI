using System.ComponentModel.DataAnnotations;

namespace SGEAPI.Models
{
    public class Empleado
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre completo es obligatorio.")]
        public string? NombreCompleto { get; set; }
        public DateTime FechaContrato { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un cargo.")]
        public int CargoId { get; set; }
        public Cargo Cargo { get; set; } = null!;

        [Required(ErrorMessage = "El salario es obligatorio.")]
        public double Salario { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un Departamento.")]
        public int DepartamentoId { get; set; }
        public Departamento Departamento { get; set; } = null!;
    }
}
