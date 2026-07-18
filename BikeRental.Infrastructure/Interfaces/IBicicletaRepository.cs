using BikeRental.Domain.Entities;

namespace BikeRental.Infrastructure.Interfaces
{
    public interface IBicicletaRepository
    {
        Task<IEnumerable<Bicicleta>> GetBicicletasAsync();
        Task<Bicicleta?> GetBicicletaByIdAsync(int id);
        Task AddBicicletaAsync(Bicicleta bicicleta);
        void UpdateBicicleta(Bicicleta bicicleta);
        void DeleteBicicleta(Bicicleta bicicleta);
        Task<bool> SaveChangesAsync();
    }
}