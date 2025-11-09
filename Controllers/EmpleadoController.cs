using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SGEAPI.DTOs.Empleado;
using SGEAPI.Models;
using SGEAPI.Repositories.Interfaces;

namespace SGEAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpleadoController : ControllerBase
    {
        private readonly IEmpleadoRepository _empleadoRepository;
        public EmpleadoController(IEmpleadoRepository empleadoRepository) 
        {
            _empleadoRepository = empleadoRepository;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmpleadoById(int id)
        {
            var empleado = await _empleadoRepository.GetEmpleadoByIdAsync(id);
            
            if (empleado == null) 
            {
                return NotFound(new { message = "empleado no encontrado"});   
            }

            return Ok(empleado);
        }

        [HttpGet("search")]
        public async Task<IActionResult> getEmpleadoByNombe([FromQuery] string nombre) 
        { 
            var empleado = await _empleadoRepository.GetEmpleadoByNombreAsync(nombre);
            
            if (empleado == null)
            {
                return NotFound(new { message = "empleado no encontrado" });
            }

            return Ok(empleado);
        }

        [HttpGet]
        public async Task<IActionResult> getAllEmpleados() 
        { 
            var empleados = await _empleadoRepository.GetAllEmpleadosAsync();

            if (empleados == null || !empleados.Any()) 
            { 
                return NotFound(new { message = "no hay empleados para mostrar" }); 
            }

            return Ok(empleados);
        }

        [HttpPost("create")]
        public async Task<IActionResult> createEmpleado([FromBody]EmpleadoCreateDTO empleadoDto) 
        {
            if (!ModelState.IsValid)
            {
                var errores = ModelState.Values.SelectMany(v => v.Errors)
                                  .Select(e => e.ErrorMessage);
                return BadRequest(errores);
            }

            var nuevoEmpleado = await _empleadoRepository.AddEmpleadoAsync(empleadoDto);

            return CreatedAtAction(nameof(GetEmpleadoById), new { id = nuevoEmpleado.Id }, nuevoEmpleado);
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateEmpleado(int id, [FromBody] EmpleadoUpdateDTO empleadoDto)
        {
            if (!ModelState.IsValid)
            {
                var errores = ModelState.Values.SelectMany(v => v.Errors)
                                  .Select(e => e.ErrorMessage);
                return BadRequest(errores);
            }

            var actualizado = await _empleadoRepository.UpdateEmpleadoAsync(id, empleadoDto);

            if (actualizado == null)
            {
                return NotFound(new { message = "empleado para actualizar no ha sido encontrado" });
            } 

            return Ok(actualizado);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteEmpleado(int id) 
        {
            var eliminado = await _empleadoRepository.DeleteEmpleadoAsync(id);

            if (!eliminado)
            { 
                return NotFound(new { message = "empleado para eliminar no ha sido encontrado" }); 
            }

            return NoContent();
        }
    }
}
