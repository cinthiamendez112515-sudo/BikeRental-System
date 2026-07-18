using BikeRental.Domain.Entities;
using BikeRental.Infrastructure.Context;
using BikeRental.Infrastructure.Core;
using BikeRental.Infrastructure.Interfaces;

namespace BikeRental.Infrastructure.Repositories
{
    public class BicicletaRepository : BaseRepository<Bicicleta>, IBicicletaRepository
    {
        public BicicletaRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Bicicleta>> GetBicicletasAsync()
        {
            return await GetAllAsync();
        }

        public async Task<Bicicleta?> GetBicicletaByIdAsync(int id)
        {
            return await GetByIdAsync(id);
        }

        public async Task AddBicicletaAsync(Bicicleta bicicleta)
        {
            await AddAsync(bicicleta);
        }

        public void UpdateBicicleta(Bicicleta bicicleta)
        {
            Update(bicicleta);
        }

        public void DeleteBicicleta(Bicicleta bicicleta)
        {
            Delete(bicicleta);
        }
    }
}