using MillionRealEstate.Models;
using MongoDB.Driver;

namespace MillionRealEstate.Services
{
    public class PropertyTraceService
    {
        private readonly IMongoCollection<PropertyTrace> _propertyTraceCollection;

        public PropertyTraceService(MongoDbService mongoService)
        {
            // 🔹 Usamos directamente la colección de Mongo
            _propertyTraceCollection = mongoService.GetCollection<PropertyTrace>("PropertyTraces");
        }
        public async Task<List<PropertyTrace>> GetAllAsync() =>
            await _propertyTraceCollection.Find(_ => true).ToListAsync();

        public async Task<PropertyTrace?> GetByIdAsync(string id) =>
            await _propertyTraceCollection.Find(pt => pt.IdPropertyTrace == id).FirstOrDefaultAsync();

        public async Task<List<PropertyTrace>> GetByPropertyIdAsync(string idProperty) =>
            await _propertyTraceCollection.Find(pt => pt.IdProperty == idProperty).ToListAsync();

        public async Task<List<PropertyTrace>> GetSalesHistoryAsync(string idProperty) =>
            await _propertyTraceCollection
                        .Find(pt => pt.IdProperty == idProperty)
                        .SortByDescending(pt => pt.DateSale)
                        .ToListAsync();

        // ===========================
        // 🔹 CÁLCULOS
        // ===========================

        public async Task<decimal> GetTotalTaxByPropertyAsync(string idProperty)
        {
            var traces = await GetByPropertyIdAsync(idProperty);
            return traces.Sum(pt => pt.Tax);
        }

        public async Task<decimal> GetTotalValueByPropertyAsync(string idProperty)
        {
            var traces = await GetByPropertyIdAsync(idProperty);
            return traces.Sum(pt => pt.Value);
        }

        // ===========================
        // 🔹 CRUD
        // ===========================

        public async Task<PropertyTrace> CreateAsync(PropertyTrace propertyTrace)
        {
            await _propertyTraceCollection.InsertOneAsync(propertyTrace);
            return propertyTrace;
        }

        public async Task UpdateAsync(string id, PropertyTrace updatedPropertyTrace) =>
            await _propertyTraceCollection.ReplaceOneAsync(pt => pt.IdPropertyTrace == id, updatedPropertyTrace);

        public async Task DeleteAsync(string id) =>
            await _propertyTraceCollection.DeleteOneAsync(pt => pt.IdPropertyTrace == id);
    }
}
