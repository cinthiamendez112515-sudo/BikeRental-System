using Microsoft.AspNetCore.Mvc;
using BikeRental.Domain.Entities;
using BikeRental.API.DTOs;
using BikeRental.Infrastructure.Interfaces;

namespace BikeRental.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BicicletasController : ControllerBase
    {
        private readonly IBicicletaRepository _bicicletaRepository;

        public BicicletasController(IBicicletaRepository bicicletaRepository)
        {
            _bicicletaRepository = bicicletaRepository;
        }

        // GET: api/Bicicletas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Bicicleta>>> GetBicicletas()
        {
            var bicicletas = await _bicicletaRepository.GetBicicletasAsync();
            return Ok(bicicletas);
        }

        // GET: api/Bicicletas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Bicicleta>> GetBicicleta(int id)
        {
            var bicicleta = await _bicicletaRepository.GetBicicletaByIdAsync(id);
            if (bicicleta == null)
                return NotFound();

            return Ok(bicicleta);
        }

        // POST: api/Bicicletas
        [HttpPost]
        public async Task<ActionResult<Bicicleta>> PostBicicleta(BicicletaDto bicicletaDto)
        {
            var bicicleta = new Bicicleta
            {
                Codigo = bicicletaDto.Codigo,
                Tipo = bicicletaDto.Tipo,
                TarifaPorHora = bicicletaDto.TarifaPorHora,
                Estado = bicicletaDto.Estado
            };

            await _bicicletaRepository.AddBicicletaAsync(bicicleta);

            // Nota: Aquí se usa BicicletaID en lugar de Id para evitar errores
            return CreatedAtAction(nameof(GetBicicleta), new { id = bicicleta.BicicletaID }, bicicleta);
        }

        // PUT: api/Bicicletas/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBicicleta(int id, BicicletaDto bicicletaDto)
        {
            var bicicleta = await _bicicletaRepository.GetBicicletaByIdAsync(id);
            if (bicicleta == null)
                return NotFound();

            bicicleta.Codigo = bicicletaDto.Codigo;
            bicicleta.Tipo = bicicletaDto.Tipo;
            bicicleta.TarifaPorHora = bicicletaDto.TarifaPorHora;
            bicicleta.Estado = bicicletaDto.Estado;

            _bicicletaRepository.UpdateBicicleta(bicicleta);
            return NoContent();
        }

        // DELETE: api/Bicicletas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBicicleta(int id)
        {
            var bicicleta = await _bicicletaRepository.GetBicicletaByIdAsync(id);
            if (bicicleta == null)
                return NotFound();

            _bicicletaRepository.DeleteBicicleta(bicicleta);
            return NoContent();
        }
    }
}