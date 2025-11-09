using Microsoft.EntityFrameworkCore;
using SGEAPI.Data;
using SGEAPI.DTOs.Departamento;
using SGEAPI.Repositories.Interfaces;

namespace SGEAPI.Repositories
{
    public class DepartamentoRepository : IDepartamentoRepository
    {
        private readonly AppDbContext _context;
        public DepartamentoRepository(AppDbContext context) 
        { 
            _context = context;
        }

        public async Task<IEnumerable<DepartamentoDTO?>> GetAllDepartamentosAsync()
        {
            var query = _context.Departamentos
                .AsNoTracking()
                .Where(d => d.Activo)
                .Select(d => new DepartamentoDTO { 
                    Id = d.Id,
                    Descripcion = d.Descripcion,
                })
                .ToListAsync();

            return await query;
        }
    }
}
