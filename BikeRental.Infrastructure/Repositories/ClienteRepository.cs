using BikeRental.Domain.Entities;
using BikeRental.Infrastructure.Context;
using BikeRental.Infrastructure.Core;
using BikeRental.Infrastructure.Interfaces;

namespace BikeRental.Infrastructure.Repositories
{
    public class ClienteRepository : BaseRepository<Cliente>, IClienteRepository
    {
        public ClienteRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Cliente>> GetClientesAsync()
        {
            return await GetAllAsync();
        }

        public async Task<Cliente?> GetClienteByIdAsync(int id)
        {
            return await GetByIdAsync(id);
        }

        public async Task AddClienteAsync(Cliente cliente)
        {
            await AddAsync(cliente);
        }

        public void UpdateCliente(Cliente cliente)
        {
            Update(cliente);
        }

        public void DeleteCliente(Cliente cliente)
        {
            Delete(cliente);
        }
    }
}