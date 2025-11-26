using Microsoft.AspNetCore.Mvc;
using TrabajadoresPrueba.Core.DTOs;
using TrabajadoresPrueba.Core.Interfaces;

namespace TrabajadoresPrueba.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TrabajadoresController : ControllerBase
    {
        private readonly ITrabajadorService _trabajadorService;
        private readonly ILogger<TrabajadoresController> _logger;

        public TrabajadoresController(ITrabajadorService trabajadorService, ILogger<TrabajadoresController> logger)
        {
            _trabajadorService = trabajadorService;
            _logger = logger;
        }

        // GET: api/trabajadores
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TrabajadorDto>>> GetAll([FromQuery] char? sexo)
        {
            try
            {
                var trabajadores = await _trabajadorService.GetAllAsync(sexo);
                return Ok(trabajadores);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la lista de trabajadores");
                return StatusCode(500, new { message = "Error al obtener la lista de trabajadores", error = ex.Message });
            }
        }

        // GET: api/trabajadores/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<TrabajadorDto>> GetById(int id)
        {
            try
            {
                var trabajador = await _trabajadorService.GetByIdAsync(id);
                if (trabajador == null)
                {
                    return NotFound(new { message = $"Trabajador con ID {id} no encontrado" });
                }
                return Ok(trabajador);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener trabajador");
                return StatusCode(500, new { message = "Error al obtener trabajador", error = ex.Message });
            }
        }

        // POST: api/trabajadores
        [HttpPost]
        public async Task<ActionResult<TrabajadorDto>> Create([FromBody] TrabajadorDto trabajadorDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (await _trabajadorService.ExisteNumeroDocumentoAsync(trabajadorDto.NumeroDocumento))
                {
                    return BadRequest(new { message = "Ya existe un trabajador con ese número de documento" });
                }

                await _trabajadorService.CreateAsync(trabajadorDto);
                return CreatedAtAction(nameof(GetById), new { id = trabajadorDto.Id }, trabajadorDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear trabajador");
                return StatusCode(500, new { message = "Error al crear trabajador", error = ex.Message });
            }
        }

        // PUT: api/trabajadores/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] TrabajadorDto trabajadorDto)
        {
            try
            {
                if (id != trabajadorDto.Id)
                {
                    return BadRequest(new { message = "El ID de la URL no coincide con el ID del trabajador" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (await _trabajadorService.ExisteNumeroDocumentoAsync(trabajadorDto.NumeroDocumento, trabajadorDto.Id))
                {
                    return BadRequest(new { message = "Ya existe otro trabajador con ese número de documento" });
                }

                await _trabajadorService.UpdateAsync(trabajadorDto);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar trabajador");
                return StatusCode(500, new { message = "Error al actualizar trabajador", error = ex.Message });
            }
        }

        // DELETE: api/trabajadores/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var trabajador = await _trabajadorService.GetByIdAsync(id);
                if (trabajador == null)
                {
                    return NotFound(new { message = $"Trabajador con ID {id} no encontrado" });
                }

                await _trabajadorService.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar trabajador");
                return StatusCode(500, new { message = "Error al eliminar trabajador", error = ex.Message });
            }
        }
    }
}
