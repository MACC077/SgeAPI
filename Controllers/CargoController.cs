using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SGEAPI.Repositories;
using SGEAPI.Repositories.Interfaces;

namespace SGEAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CargoController : ControllerBase
    {
        private readonly ICargoRepository _cargoRepository;
        public CargoController(ICargoRepository cargoRepository) 
        {
            _cargoRepository = cargoRepository;
        }

        [HttpGet]
        public async Task<IActionResult> getAllCargos()
        {
            var cargos = await _cargoRepository.GetAllCargosAsync();

            if (cargos == null || !cargos.Any())
            {
                return NotFound(new { message = "no hay cargos para mostrar" });
            }

            return Ok(cargos);
        }
    }
}
