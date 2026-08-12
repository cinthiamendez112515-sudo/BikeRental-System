using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using BikeRental.Domain.Entities;
using BikeRental.Domain.Interfaces;

namespace BikeRental.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BikesController : ControllerBase
    {
        private readonly IBikeRepository _bikeRepository;

        public BikesController(IBikeRepository bikeRepository)
        {
            _bikeRepository = bikeRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var bikes = await _bikeRepository.GetAllAsync();
            return Ok(bikes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var bike = await _bikeRepository.GetByIdAsync(id);
            if (bike == null) return NotFound(new { Message = "Bicicleta no encontrada" });
            return Ok(bike);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Bike bike)
        {
            if (bike == null) return BadRequest();
            await _bikeRepository.AddAsync(bike);
            return CreatedAtAction(nameof(GetById), new { id = bike.Id }, bike);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Bike bike)
        {
            if (id != bike.Id) return BadRequest(new { Message = "El ID no coincide" });

            var existingBike = await _bikeRepository.GetByIdAsync(id);
            if (existingBike == null) return NotFound(new { Message = "Bicicleta no encontrada" });

            await _bikeRepository.UpdateAsync(bike);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existingBike = await _bikeRepository.GetByIdAsync(id);
            if (existingBike == null) return NotFound(new { Message = "Bicicleta no encontrada" });

            await _bikeRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}