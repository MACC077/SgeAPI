using System.Numerics;
using SGEAPI.DTOs.Empleado;
using SGEAPI.Models;

namespace SGEAPI.Repositories.Interfaces
{
    public interface IEmpleadoRepository
    {
        public Task<EmpleadoDTO?>GetEmpleadoByIdAsync(int id);
        public Task<IEnumerable<EmpleadoDTO?>> GetAllEmpleadosAsync();
        public Task<EmpleadoDTO?> GetEmpleadoByNombreAsync(string nombre);
        public Task<EmpleadoDTO?> AddEmpleadoAsync(EmpleadoCreateDTO empleadodto);
        public Task<EmpleadoDTO?> UpdateEmpleadoAsync(int id, EmpleadoUpdateDTO empleadodto);
        public Task<bool> DeleteEmpleadoAsync(int id);
        public Task<bool> SaveChangesAsync();
    }
}
