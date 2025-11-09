using SGEAPI.DTOs.Cargo;

namespace SGEAPI.Repositories.Interfaces
{
    public interface ICargoRepository
    {
        public Task<IEnumerable<CargoDTO?>> GetAllCargosAsync();
    }
}
