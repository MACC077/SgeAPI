using Microsoft.EntityFrameworkCore;
using SGEAPI.Data;
using SGEAPI.DTOs.Empleado;
using SGEAPI.Models;
using SGEAPI.Repositories.Interfaces;

namespace SGEAPI.Repositories
{
    public class EmpleadoRepository : IEmpleadoRepository
    {
        private readonly AppDbContext _context;
        public EmpleadoRepository(AppDbContext context) 
        { 
            _context = context;
        }

        public async Task<EmpleadoDTO?> GetEmpleadoByIdAsync(int id)
        {

            var query = _context.Empleados
                        .AsNoTracking()
                        .Include(c => c.Cargo)
                        .Include(d => d.Departamento)
                        .Where(e => e.Id == id)
                        .Select(emp => new EmpleadoDTO {
                            Id = emp.Id,
                            NombreCompleto = emp.NombreCompleto,
                            FechaContrato = emp.FechaContrato,
                            Salario = emp.Salario,
                            CargoId = emp.CargoId,
                            CargoDescripcion = emp.Cargo != null ? emp.Cargo.Descripcion : "Sin cargo",
                            DepartamentoId = emp.DepartamentoId,
                            DepartamentoDescripcion = emp.Departamento != null ? emp.Departamento.Descripcion : "Sin departamento"

                        }).FirstOrDefaultAsync();

            return await query;
        }

        public async Task<IEnumerable<EmpleadoDTO?>> GetAllEmpleadosAsync()
        {
            var query = _context.Empleados
               .AsNoTracking()
               .Include(c => c.Cargo)
               .Include(d => d.Departamento)
               .Select(emp => new EmpleadoDTO
               {
                   Id = emp.Id,
                   NombreCompleto = emp.NombreCompleto,
                   FechaContrato = emp.FechaContrato,
                   Salario = emp.Salario,
                   CargoId = emp.CargoId,
                   CargoDescripcion = emp.Cargo != null ? emp.Cargo.Descripcion : "Sin cargo",
                   DepartamentoId = emp.DepartamentoId,
                   DepartamentoDescripcion = emp.Departamento != null ? emp.Departamento.Descripcion : "Sin departamento"

               }).ToListAsync();

            return await query;
        }

        public async Task<EmpleadoDTO?> GetEmpleadoByNombreAsync(string nombre)
        {
            var query = _context.Empleados
                .AsNoTracking()
                .Include(c => c.Cargo)
                .Include(d => d.Departamento)
                .Where(e => e.NombreCompleto.Contains(nombre))
                .Select(emp => new EmpleadoDTO 
                {
                    Id = emp.Id,
                    NombreCompleto = emp.NombreCompleto,
                    FechaContrato = emp.FechaContrato,
                    Salario = emp.Salario,
                    CargoId = emp.CargoId,
                    CargoDescripcion = emp.Cargo != null ? emp.Cargo.Descripcion : "Sin cargo",
                    DepartamentoId = emp.DepartamentoId,
                    DepartamentoDescripcion = emp.Departamento != null ? emp.Departamento.Descripcion : "Sin departamento"

                })
                .FirstOrDefaultAsync();

            return await query;
        }

        public async Task<EmpleadoDTO?> AddEmpleadoAsync(EmpleadoCreateDTO empleadoDto)
        {
            //Mapeo del DTO a la entidad original
            var empleado = new Empleado
            {
                NombreCompleto = empleadoDto.NombreCompleto,
                FechaContrato = empleadoDto.FechaContrato,
                Salario = empleadoDto.Salario,
                CargoId = empleadoDto.CargoId,
                DepartamentoId = empleadoDto.DepartamentoId
            };

            await _context.Empleados.AddAsync(empleado);

            await SaveChangesAsync();

            var EmpleadoDTO = GetEmpleadoByIdAsync(empleado.Id);

            return await EmpleadoDTO;
        }

        public async Task<EmpleadoDTO?> UpdateEmpleadoAsync(int id, EmpleadoUpdateDTO empleadoDto)
        {
            var empleado = await _context.Empleados
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);

            if (empleado == null) 
            {
                return null; // No se encontró el empleado
            }

            //Mapeo del DTO a la entidad original
            empleado.NombreCompleto = empleadoDto.NombreCompleto;
            empleado.FechaContrato = empleadoDto.FechaContrato;
            empleado.Salario = empleadoDto.Salario;
            empleado.CargoId = empleadoDto.CargoId;
            empleado.DepartamentoId = empleadoDto.DepartamentoId;

            _context.Empleados.Update(empleado);

            await SaveChangesAsync();

            var EmpleadoDTO = GetEmpleadoByIdAsync(empleado.Id);

            return await EmpleadoDTO;
        }

        public async Task<bool> DeleteEmpleadoAsync(int id)
        {
            var empleadoexist = await _context.Empleados
                .FirstOrDefaultAsync(e => e.Id == id); 

            if (empleadoexist == null) 
            { 
                return false;
            }
            
            _context.Empleados.Remove(empleadoexist);
            await SaveChangesAsync();
            return true;
        }

        public async Task<bool> SaveChangesAsync()
        {
            return (await _context.SaveChangesAsync()) > 0;
        }
    }
}
