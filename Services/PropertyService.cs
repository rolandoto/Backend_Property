using Microsoft.Extensions.Options;
using MillionRealEstate.Models;
using MongoDB.Driver;
using MongoDB.Bson; // 👈 Importante

namespace MillionRealEstate.Services
{
    public class PropertyService
    {
        private readonly IMongoCollection<Property> _propertyCollection;
        private readonly IMongoCollection<Owner> _ownerCollection;
        private readonly IMongoCollection<PropertyImage> _imageCollection;
        private readonly IMongoCollection<PropertyTrace> _traceCollection;

        public PropertyService(MongoDbService mongoDbService, IOptions<MongoSettings> settings)
        {
            var mongoSettings = settings.Value;
            _propertyCollection = mongoDbService.GetCollection<Property>(mongoSettings.PropertyCollection);
            _ownerCollection = mongoDbService.GetCollection<Owner>(mongoSettings.OwnerCollection);
            _imageCollection = mongoDbService.GetCollection<PropertyImage>(mongoSettings.PropertyImageCollection);
            _traceCollection = mongoDbService.GetCollection<PropertyTrace>(mongoSettings.PropertyTraceCollection);
        }
        // ===============================================================
        // ✅ OBTENER TODAS LAS PROPIEDADES (con dueño, imágenes y trazas)
        // ===============================================================
        public async Task<List<object>> GetAllFullAsync()
        {
            var properties = await _propertyCollection.Find(_ => true).ToListAsync();
            var result = new List<object>();

            foreach (var property in properties)
            {
                // Buscar el dueño
                var owner = await _ownerCollection.Find(o => o.IdOwner == property.IdOwner).FirstOrDefaultAsync();

                // Buscar imágenes habilitadas
                var images = await _imageCollection
                    .Find(i => i.IdProperty == property.IdProperty && i.Enabled)
                    .ToListAsync();

                // Buscar trazas asociadas
                var traces = await _traceCollection
                    .Find(t => t.IdProperty == property.IdProperty)
                    .ToListAsync();

                // Si no hay imágenes, usar placeholder
                var imageUrls = images.Any()
                    ? images.Select(i => i.File).ToList()
                    : new List<string> { "https://via.placeholder.com/400x300?text=Sin+imagen" };

                result.Add(new
                {
                    property.IdProperty,
                    property.Name,
                    property.Address,
                    property.Price,
                    property.CodeInternal,
                    property.Year,

                    Owner = owner == null ? null : new
                    {
                        owner.IdOwner,
                        owner.Name,
                        owner.Address,
                        owner.Photo,
                        owner.Birthday
                    },

                    Images = images.Select(img => new
                    {
                        img.IdPropertyImage,
                        img.File,
                        img.Enabled
                    }),

                    Traces = traces.Select(t => new
                    {
                        t.IdPropertyTrace,
                        t.DateSale,
                        t.Name,
                        t.Value,
                        t.Tax
                    })
                });
            }

            return result;
        }

        // ===============================================================
        // ✅ OBTENER UNA PROPIEDAD POR ID (con dueño, imágenes y trazas)
        // ===============================================================
  
public async Task<object?> GetFullPropertyByIdAsync(string id)
{
    // 1️⃣ Validar formato del ID antes de consultar Mongo
    if (!ObjectId.TryParse(id, out _))
        return null;

    // 2️⃣ Buscar propiedad
    var property = await _propertyCollection.Find(p => p.IdProperty == id).FirstOrDefaultAsync();
    if (property == null)
        return null;

    // 3️⃣ Obtener datos relacionados
    var owner = await _ownerCollection.Find(o => o.IdOwner == property.IdOwner).FirstOrDefaultAsync();
    var images = await _imageCollection.Find(i => i.IdProperty == property.IdProperty).ToListAsync();
    var traces = await _traceCollection.Find(t => t.IdProperty == property.IdProperty).ToListAsync();

    // 4️⃣ Construir objeto plano (idéntico al JSON que quieres)
    var result = new
    {
        idProperty = property.IdProperty,
        name = property.Name,
        address = property.Address,
        price = property.Price,
        codeInternal = property.CodeInternal,
        year = property.Year,

        owner = owner == null ? null : new
        {
            idOwner = owner.IdOwner,
            name = owner.Name,
            address = owner.Address,
            photo = owner.Photo,
            birthday = owner.Birthday
        },

        images = images.Select(img => new
        {
            idPropertyImage = img.IdPropertyImage,
            file = img.File,
            enabled = img.Enabled
        }),

        traces = traces.Select(trace => new
        {
            idPropertyTrace = trace.IdPropertyTrace,
            dateSale = trace.DateSale,
            name = trace.Name,
            value = trace.Value,
            tax = trace.Tax
        })
    };

    return result;
}

        // ===============================================================
        // ✅ CREAR NUEVA PROPIEDAD
        // ===============================================================
        public async Task CreateAsync(Property property) =>
            await _propertyCollection.InsertOneAsync(property);

        // ===============================================================
        // ✅ OBTENER SOLO POR ID (sin relaciones)
        // ===============================================================
        public async Task<object?> GetByIdAsync(string id)
        {
            // Reutilizamos GetFullPropertyByIdAsync
            return await GetFullPropertyByIdAsync(id);
        }

      public async Task<List<object>> SearchPropertiesAsync(
    string? search,
    decimal? minPrice = null,
    decimal? maxPrice = null)
{
    var filterBuilder = Builders<Property>.Filter;
    var filters = new List<FilterDefinition<Property>>();

    // --- 1️⃣ Filtro de búsqueda general ---
    if (!string.IsNullOrEmpty(search))
    {
        // Filtro de texto (nombre, dirección, código interno)
        var textFilter = filterBuilder.Or(
            filterBuilder.Regex(p => p.Name, new MongoDB.Bson.BsonRegularExpression(search, "i")),
            filterBuilder.Regex(p => p.Address, new MongoDB.Bson.BsonRegularExpression(search, "i")),
            filterBuilder.Regex(p => p.CodeInternal, new MongoDB.Bson.BsonRegularExpression(search, "i"))
        );

        filters.Add(textFilter);

        // Si es numérico y NO hay rango, permitir búsqueda exacta por precio
        if (decimal.TryParse(search, out var searchPrice) && !minPrice.HasValue && !maxPrice.HasValue)
        {
            filters.Add(filterBuilder.Eq(p => p.Price, searchPrice));
        }
    }

    // --- 2️⃣ Filtro por precio mínimo ---
    if (minPrice.HasValue)
    {
        filters.Add(filterBuilder.Gte(p => p.Price, minPrice.Value));
    }

    // --- 3️⃣ Filtro por precio máximo ---
    if (maxPrice.HasValue)
    {
        filters.Add(filterBuilder.Lte(p => p.Price, maxPrice.Value));
    }

    // --- 4️⃣ Combinar filtros ---
    var finalFilter = filters.Count > 0
        ? filterBuilder.And(filters)
        : filterBuilder.Empty;

    // --- 5️⃣ Consultar propiedades ---
    var properties = await _propertyCollection.Find(finalFilter).ToListAsync();

    // --- 6️⃣ Traer dueños e imágenes ---
    var result = new List<object>();
    foreach (var property in properties)
    {
        var owner = await _ownerCollection.Find(o => o.IdOwner == property.IdOwner).FirstOrDefaultAsync();
        var images = await _imageCollection.Find(i => i.IdProperty == property.IdProperty && i.Enabled).ToListAsync();

        result.Add(new
        {
            property.IdProperty,
            property.Name,
            property.Address,
            property.Price,
            property.CodeInternal,
            property.Year,
            Owner = owner == null ? null : new
            {
                owner.IdOwner,
                owner.Name,
                owner.Address,
                owner.Photo,
                owner.Birthday
            },
            Images = images.Select(img => new
            {
                img.IdPropertyImage,
                img.File,
                img.Enabled
            })
        });
    }
    return result;
    }

    }
}
