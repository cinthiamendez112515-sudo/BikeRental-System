using BikeRental.API.Context;
using BikeRental.API.DTOs;
using BikeRental.API.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BikeRental.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BicicletasController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BicicletasController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Bicicleta>>> GetBicicletas()
        {
            return await _context.Bicicletas.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Bicicleta>> GetBicicleta(int id)
        {
            var bicicleta = await _context.Bicicletas.FindAsync(id);
            if (bicicleta == null) return NotFound();
            return bicicleta;
        }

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

            _context.Bicicletas.Add(bicicleta);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetBicicleta), new { id = bicicleta.Id }, bicicleta);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutBicicleta(int id, BicicletaDto bicicletaDto)
        {
            var bicicleta = await _context.Bicicletas.FindAsync(id);
            if (bicicleta == null) return NotFound();

            bicicleta.Codigo = bicicletaDto.Codigo;
            bicicleta.Tipo = bicicletaDto.Tipo;
            bicicleta.TarifaPorHora = bicicletaDto.TarifaPorHora;
            bicicleta.Estado = bicicletaDto.Estado;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBicicleta(int id)
        {
            var bicicleta = await _context.Bicicletas.FindAsync(id);
            if (bicicleta == null) return NotFound();

            _context.Bicicletas.Remove(bicicleta);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}