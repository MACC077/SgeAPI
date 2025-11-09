using SGEAPI.DTOs.Departamento;

namespace SGEAPI.Repositories.Interfaces
{
    public interface IDepartamentoRepository
    {
        public Task<IEnumerable<DepartamentoDTO?>> GetAllDepartamentosAsync();
    }
}
