using BikeRental.Domain.Entities;
using BikeRental.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BikeRental.API.Controllers;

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
        if (rental == null) return NotFound("El alquiler no fue encontrado.");
        return Ok(rental);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Rental rental)
    {
        await _rentalRepository.AddAsync(rental);
        return CreatedAtAction(nameof(GetById), new { id = rental.Id }, rental);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var rental = await _rentalRepository.GetByIdAsync(id);
        if (rental == null)
        {
            return NotFound("El alquiler no fue encontrado.");
        }

        await _rentalRepository.DeleteAsync(id);
        return NoContent();
    }

    [HttpPut("{id}/return")]
    public async Task<IActionResult> ReturnBike(int id)
    {
        var rental = await _rentalRepository.GetByIdAsync(id);
        if (rental == null)
        {
            return NotFound("El alquiler no fue encontrado.");
        }

        if (rental.Bike != null)
        {
            rental.Bike.IsAvailable = true;
        }

        rental.ReturnDate = DateTime.Now;

        await _rentalRepository.UpdateAsync(rental);
        return NoContent();
    }
}