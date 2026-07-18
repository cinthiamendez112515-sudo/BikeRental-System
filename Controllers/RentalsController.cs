using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using BikeRental.Domain.Entities;
using BikeRental.Domain.Interfaces;

namespace BikeRental.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RentalsController : ControllerBase
    {
        private readonly IRentalRepository _rentalRepository;

        public RentalsController(IRentalRepository rentalRepository)
        {
            _rentalRepository = rentalRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var rentals = await _rentalRepository.GetAllAsync();
            return Ok(rentals);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var rental = await _rentalRepository.GetByIdAsync(id);
            if (rental == null) return NotFound(new { Message = "Alquiler no encontrado" });
            return Ok(rental);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Rental rental)
        {
            if (rental == null) return BadRequest();
            await _rentalRepository.AddAsync(rental);
            return CreatedAtAction(nameof(GetById), new { id = rental.Id }, rental);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Rental rental)
        {
            if (id != rental.Id) return BadRequest(new { Message = "El ID no coincide" });

            var existingRental = await _rentalRepository.GetByIdAsync(id);
            if (existingRental == null) return NotFound(new { Message = "Alquiler no encontrado" });

            await _rentalRepository.UpdateAsync(rental);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existingRental = await _rentalRepository.GetByIdAsync(id);
            if (existingRental == null) return NotFound(new { Message = "Alquiler no encontrado" });

            await _rentalRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}