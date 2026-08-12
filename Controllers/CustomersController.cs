using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using BikeRental.Domain.Entities;
using BikeRental.Domain.Interfaces;

namespace BikeRental.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomersController(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var customers = await _customerRepository.GetAllAsync();
            return Ok(customers);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null) return NotFound(new { Message = "Cliente no encontrado" });
            return Ok(customer);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Customer customer)
        {
            if (customer == null) return BadRequest();
            await _customerRepository.AddAsync(customer);
            return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Customer customer)
        {
            if (id != customer.Id) return BadRequest(new { Message = "El ID no coincide" });

            var existingCustomer = await _customerRepository.GetByIdAsync(id);
            if (existingCustomer == null) return NotFound(new { Message = "Cliente no encontrado" });

            await _customerRepository.UpdateAsync(customer);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existingCustomer = await _customerRepository.GetByIdAsync(id);
            if (existingCustomer == null) return NotFound(new { Message = "Cliente no encontrado" });

            await _customerRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}