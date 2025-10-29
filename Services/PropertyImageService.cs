using MillionRealEstate.Models;
using MongoDB.Driver;

namespace MillionRealEstate.Services
{
    public class PropertyImageService
    {
        private readonly IMongoCollection<PropertyImage> _propertyImagesCollection;

        public PropertyImageService(MongoDbService mongoService)
        {
            // ✅ Usa tu método GetCollection<T>() del MongoDbService
            _propertyImagesCollection = mongoService.GetCollection<PropertyImage>("PropertyImages");
        }

        // 🔹 Obtener todas las imágenes
        public async Task<List<PropertyImage>> GetAllAsync() =>
            await _propertyImagesCollection.Find(_ => true).ToListAsync();

        // 🔹 Obtener una imagen por ID
        public async Task<PropertyImage?> GetByIdAsync(string id) =>
            await _propertyImagesCollection.Find(img => img.IdPropertyImage == id).FirstOrDefaultAsync();

        // 🔹 Crear una nueva imagen
        public async Task CreateAsync(PropertyImage image) =>
            await _propertyImagesCollection.InsertOneAsync(image);

        // 🔹 Actualizar una imagen existente
        public async Task UpdateAsync(string id, PropertyImage updatedImage) =>
            await _propertyImagesCollection.ReplaceOneAsync(img => img.IdPropertyImage == id, updatedImage);

        // 🔹 Eliminar una imagen
        public async Task DeleteAsync(string id) =>
            await _propertyImagesCollection.DeleteOneAsync(img => img.IdPropertyImage == id);
    }
}
