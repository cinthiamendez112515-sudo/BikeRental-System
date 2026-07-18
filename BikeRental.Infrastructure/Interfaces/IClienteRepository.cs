using BikeRental.Domain.Entities;

namespace BikeRental.Infrastructure.Interfaces
{
    public interface IClienteRepository
    {
        Task<IEnumerable<Cliente>> GetClientesAsync();
        Task<Cliente?> GetClienteByIdAsync(int id);
        Task AddClienteAsync(Cliente cliente);
        void UpdateCliente(Cliente cliente);
        void DeleteCliente(Cliente cliente);
        Task<bool> SaveChangesAsync();
    }
}