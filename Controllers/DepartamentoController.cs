using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SGEAPI.Models;
using SGEAPI.Repositories.Interfaces;

namespace SGEAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartamentoController : ControllerBase
    {
        private readonly IDepartamentoRepository _departamentoRepository;
        public DepartamentoController(IDepartamentoRepository departamentoRepository)
        { 
            _departamentoRepository = departamentoRepository;
        }

        [HttpGet]
        public async Task<IActionResult> getAllDepartamentos() 
        { 
            var departamentos = await _departamentoRepository.GetAllDepartamentosAsync();

            if (departamentos == null || !departamentos.Any()) 
            { 
                return NotFound(new { message = "no hay departamentos para mostrar" });
            }

            return Ok(departamentos);
        }
    }
}
