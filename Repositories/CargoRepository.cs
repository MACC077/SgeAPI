using Microsoft.EntityFrameworkCore;
using SGEAPI.Data;
using SGEAPI.DTOs.Cargo;
using SGEAPI.Repositories.Interfaces;

namespace SGEAPI.Repositories
{
    public class CargoRepository : ICargoRepository
    {
        private readonly AppDbContext _context;
        public CargoRepository(AppDbContext context) 
        { 
            _context = context;
        }
        public async Task<IEnumerable<CargoDTO?>> GetAllCargosAsync()
        {
           var query = _context.Cargos
                .AsNoTracking()
                .Where(c=> c.Activo)
                .Select(c => new CargoDTO { 
                    Id = c.Id,
                    Descripcion = c.Descripcion
                })
                .ToListAsync();

           return await query;
        }
    }
}
