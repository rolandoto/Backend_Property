using Microsoft.Extensions.Options;
using MillionRealEstate.Models;
using MongoDB.Driver;

namespace MillionRealEstate.Services
{
    public class OwnerService
    {
        private readonly IMongoCollection<Owner> _ownerCollection;

        public OwnerService(MongoDbService mongoDbService, IOptions<MongoSettings> settings)
        {
            var mongoSettings = settings.Value;
            _ownerCollection = mongoDbService.GetCollection<Owner>(mongoSettings.OwnerCollection);
        }

        public async Task<List<Owner>> GetAllAsync() =>
            await _ownerCollection.Find(_ => true).ToListAsync();

        public async Task<Owner?> GetByIdAsync(string id) =>
            await _ownerCollection.Find(o => o.IdOwner == id).FirstOrDefaultAsync();

        public async Task CreateAsync(Owner owner) =>
            await _ownerCollection.InsertOneAsync(owner);
    }
}
